using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTapHoa.Data;
using QuanLyCuaHangTapHoa.Models;

namespace QuanLyCuaHangTapHoa.Services;

public sealed class StoreService(DbContextOptions<StoreDbContext> options)
{
    private readonly DbContextOptions<StoreDbContext> options = options ?? throw new ArgumentNullException(nameof(options));

    public IReadOnlyList<Product> GetProducts(string? search = null)
    {
        using StoreDbContext db = new(options);
        IEnumerable<Product> products = db.Products.AsNoTracking().ToList();
        if (!string.IsNullOrWhiteSpace(search))
        {
            string query = search.Trim();
            products = products.Where(product =>
                product.Code.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                product.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                product.Category.Contains(query, StringComparison.CurrentCultureIgnoreCase));
        }

        return products.OrderBy(product => product.Name).Select(Clone).ToArray();
    }

    public IReadOnlyList<InventoryDocument> GetDocuments(InventoryDocumentType? type = null)
    {
        using StoreDbContext db = new(options);
        IQueryable<InventoryDocument> documents = db.Documents
            .AsNoTracking()
            .Include(document => document.Lines);
        if (type.HasValue)
            documents = documents.Where(document => document.Type == type.Value);

        return documents.OrderByDescending(document => document.CreatedAt).Select(Clone).ToArray();
    }

    public RevenueStatistics GetRevenueStatistics(DateTime fromDate, DateTime toDate)
    {
        DateTime start = fromDate.Date;
        DateTime end = toDate.Date;
        if (end < start)
            throw new ArgumentException("Ngày kết thúc phải bằng hoặc sau ngày bắt đầu.", nameof(toDate));
        if (end == DateTime.MaxValue.Date)
            throw new ArgumentOutOfRangeException(nameof(toDate), "Ngày kết thúc không hợp lệ.");

        using StoreDbContext db = new(options);
        var sales = db.Documents
            .AsNoTracking()
            .Where(document => document.Type == InventoryDocumentType.Sale &&
                document.CreatedAt >= start && document.CreatedAt < end.AddDays(1))
            .Select(document => new { document.CreatedAt, document.TotalAmount })
            .ToList();

        decimal totalRevenue = sales.Sum(sale => sale.TotalAmount);
        return new RevenueStatistics
        {
            FromDate = start,
            ToDate = end,
            TotalRevenue = totalRevenue,
            SaleCount = sales.Count,
            AverageSale = sales.Count == 0 ? 0 : totalRevenue / sales.Count,
            DailyTotals = sales
                .GroupBy(sale => sale.CreatedAt.Date)
                .OrderBy(group => group.Key)
                .Select(group => new DailyRevenue
                {
                    Date = group.Key,
                    TotalRevenue = group.Sum(sale => sale.TotalAmount),
                    SaleCount = group.Count()
                })
                .ToArray()
        };
    }

    public Product SaveProduct(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        Product saved = Clone(product);
        saved.Code = saved.Code.Trim();
        saved.Name = saved.Name.Trim();
        saved.Category = string.IsNullOrWhiteSpace(saved.Category) ? "Chung" : saved.Category.Trim();
        saved.Unit = string.IsNullOrWhiteSpace(saved.Unit) ? "Cái" : saved.Unit.Trim();
        ValidateProduct(saved);

        using StoreDbContext db = new(options);
        EnsureUniqueCode(db, saved.Code, saved.Id);
        Product? existing = db.Products.SingleOrDefault(item => item.Id == saved.Id);
        if (existing is null)
        {
            saved.Id = Guid.NewGuid();
            saved.UpdatedAt = DateTime.Now;
            db.Products.Add(saved);
        }
        else
        {
            existing.Code = saved.Code;
            existing.Name = saved.Name;
            existing.Category = saved.Category;
            existing.Unit = saved.Unit;
            existing.CostPrice = saved.CostPrice;
            existing.SellingPrice = saved.SellingPrice;
            existing.ReorderLevel = saved.ReorderLevel;
            existing.UpdatedAt = DateTime.Now;
            saved.StockQuantity = existing.StockQuantity;
            saved.UpdatedAt = existing.UpdatedAt;
            saved.Id = existing.Id;
        }

        db.SaveChanges();
        return Clone(saved);
    }

    public void DeleteProduct(Guid productId)
    {
        using StoreDbContext db = new(options);
        Product product = FindProduct(db, productId);
        if (product.StockQuantity != 0)
            throw new InvalidOperationException("Chỉ có thể xóa hàng hóa khi số lượng tồn bằng 0.");

        db.Products.Remove(product);
        db.SaveChanges();
    }

    public InventoryDocument ReceiveStock(IEnumerable<InventoryDocumentLine> lines, string? note = null)
    {
        return CreateStockDocument(InventoryDocumentType.Receipt, lines, note);
    }

    public InventoryDocument Sell(IEnumerable<InventoryDocumentLine> lines, string? note = null)
    {
        return CreateStockDocument(InventoryDocumentType.Sale, lines, note);
    }

    public InventoryDocument AdjustStock(Guid productId, decimal quantityChange, string? note = null)
    {
        if (quantityChange == 0)
            throw new ArgumentException("Số lượng điều chỉnh phải khác 0.", nameof(quantityChange));

        using StoreDbContext db = new(options);
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        Product product = FindProduct(db, productId);
        if (product.StockQuantity + quantityChange < 0)
            throw new InvalidOperationException("Số lượng tồn sau điều chỉnh không được nhỏ hơn 0.");

        InventoryDocument document = new()
        {
            Code = NextDocumentCode(db, InventoryDocumentType.Adjustment),
            Type = InventoryDocumentType.Adjustment,
            Note = string.IsNullOrWhiteSpace(note) ? "Điều chỉnh tồn kho" : note.Trim(),
            Lines =
            [
                new InventoryDocumentLine
                {
                    ProductId = product.Id,
                    ProductCode = product.Code,
                    ProductName = product.Name,
                    Unit = product.Unit,
                    Quantity = Math.Abs(quantityChange),
                    UnitPrice = product.CostPrice
                }
            ]
        };
        SetDocumentLineKeys(document);
        product.StockQuantity += quantityChange;
        product.UpdatedAt = DateTime.Now;
        db.Documents.Add(document);
        db.SaveChanges();
        transaction.Commit();
        return Clone(document);
    }

    public int GetLowStockCount()
    {
        using StoreDbContext db = new(options);
        return db.Products.Count(product => product.StockQuantity <= product.ReorderLevel);
    }

    public decimal GetInventoryValue()
    {
        using StoreDbContext db = new(options);
        return db.Products.Select(product => (decimal?)(product.StockQuantity * product.CostPrice)).Sum() ?? 0;
    }

    private InventoryDocument CreateStockDocument(InventoryDocumentType type, IEnumerable<InventoryDocumentLine> lines, string? note)
    {
        ArgumentNullException.ThrowIfNull(lines);
        List<InventoryDocumentLine> requestedLines = lines
            .GroupBy(line => line.ProductId)
            .Select(group => new InventoryDocumentLine
            {
                ProductId = group.Key,
                Quantity = group.Sum(line => line.Quantity),
                UnitPrice = group.Last().UnitPrice
            })
            .ToList();
        if (requestedLines.Count == 0)
            throw new ArgumentException("Phiếu phải có ít nhất một mặt hàng.", nameof(lines));

        using StoreDbContext db = new(options);
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        List<InventoryDocumentLine> documentLines = [];
        foreach (InventoryDocumentLine requested in requestedLines)
        {
            if (requested.Quantity <= 0)
                throw new ArgumentException("Số lượng phải lớn hơn 0.", nameof(lines));
            if (requested.UnitPrice < 0 || (type == InventoryDocumentType.Sale && requested.UnitPrice == 0))
                throw new ArgumentException("Đơn giá không hợp lệ.", nameof(lines));

            Product product = FindProduct(db, requested.ProductId);
            if (type == InventoryDocumentType.Sale && product.StockQuantity < requested.Quantity)
                throw new InvalidOperationException($"Không đủ tồn kho cho {product.Name}. Hiện còn {product.StockQuantity} {product.Unit}.");

            documentLines.Add(new InventoryDocumentLine
            {
                ProductId = product.Id,
                ProductCode = product.Code,
                ProductName = product.Name,
                Unit = product.Unit,
                Quantity = requested.Quantity,
                UnitPrice = requested.UnitPrice
            });
        }

        InventoryDocument document = new()
        {
            Code = NextDocumentCode(db, type),
            Type = type,
            Note = note?.Trim() ?? string.Empty,
            Lines = documentLines,
            TotalAmount = documentLines.Sum(line => line.LineTotal)
        };
        SetDocumentLineKeys(document);

        foreach (InventoryDocumentLine line in documentLines)
        {
            Product product = FindProduct(db, line.ProductId);
            if (type == InventoryDocumentType.Receipt)
            {
                decimal oldValue = product.StockQuantity * product.CostPrice;
                product.StockQuantity += line.Quantity;
                product.CostPrice = product.StockQuantity == 0
                    ? line.UnitPrice
                    : (oldValue + line.LineTotal) / product.StockQuantity;
            }
            else
            {
                product.StockQuantity -= line.Quantity;
            }
            product.UpdatedAt = DateTime.Now;
        }

        db.Documents.Add(document);
        db.SaveChanges();
        transaction.Commit();
        return Clone(document);
    }

    private static void SetDocumentLineKeys(InventoryDocument document)
    {
        for (int i = 0; i < document.Lines.Count; i++)
        {
            document.Lines[i].InventoryDocumentId = document.Id;
            document.Lines[i].LineNumber = i + 1;
        }
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Code))
            throw new ArgumentException("Mã hàng không được để trống.", nameof(product));
        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Tên hàng không được để trống.", nameof(product));
        if (product.CostPrice < 0 || product.SellingPrice < 0 || product.ReorderLevel < 0)
            throw new ArgumentException("Giá và ngưỡng cảnh báo không được âm.", nameof(product));
    }

    private static void EnsureUniqueCode(StoreDbContext db, string code, Guid productId)
    {
        if (db.Products.AsNoTracking().ToList().Any(product =>
            product.Id != productId && string.Equals(product.Code, code, StringComparison.CurrentCultureIgnoreCase)))
            throw new InvalidOperationException("Mã hàng đã tồn tại.");
    }

    private static Product FindProduct(StoreDbContext db, Guid productId)
    {
        return db.Products.SingleOrDefault(product => product.Id == productId)
            ?? throw new InvalidOperationException("Không tìm thấy hàng hóa đã chọn.");
    }

    private static string NextDocumentCode(StoreDbContext db, InventoryDocumentType type)
    {
        string prefix = type switch
        {
            InventoryDocumentType.Receipt => "PN",
            InventoryDocumentType.Sale => "BH",
            _ => "DC"
        };
        string datePart = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        int nextNumber = db.Documents.AsNoTracking()
            .Where(document => document.Type == type)
            .Select(document => document.Code)
            .ToList()
            .Where(code => code.StartsWith(prefix + datePart + "-", StringComparison.OrdinalIgnoreCase))
            .Select(code => int.TryParse(code.AsSpan(code.LastIndexOf('-') + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int number) ? number : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;
        return $"{prefix}{datePart}-{nextNumber:0000}";
    }

    private static Product Clone(Product product) => new()
    {
        Id = product.Id,
        Code = product.Code,
        Name = product.Name,
        Category = product.Category,
        Unit = product.Unit,
        CostPrice = product.CostPrice,
        SellingPrice = product.SellingPrice,
        StockQuantity = product.StockQuantity,
        ReorderLevel = product.ReorderLevel,
        UpdatedAt = product.UpdatedAt
    };

    private static InventoryDocument Clone(InventoryDocument document) => new()
    {
        Id = document.Id,
        Code = document.Code,
        Type = document.Type,
        CreatedAt = document.CreatedAt,
        TotalAmount = document.TotalAmount,
        Note = document.Note,
        Lines = document.Lines.Select(line => new InventoryDocumentLine
        {
            InventoryDocumentId = line.InventoryDocumentId,
            LineNumber = line.LineNumber,
            ProductId = line.ProductId,
            ProductCode = line.ProductCode,
            ProductName = line.ProductName,
            Unit = line.Unit,
            Quantity = line.Quantity,
            UnitPrice = line.UnitPrice
        }).ToList()
    };
}
