using System.Text.Json.Serialization;

namespace QuanLyCuaHangTapHoa.Models;

public sealed class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "Chung";
    public string Unit { get; set; } = "Cái";
    public decimal CostPrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal StockQuantity { get; set; }
    public decimal ReorderLevel { get; set; } = 5;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

public sealed class InventoryDocument
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public InventoryDocumentType Type { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }
    public string Note { get; set; } = string.Empty;
    public List<InventoryDocumentLine> Lines { get; set; } = [];
}

public sealed class InventoryDocumentLine
{
    public Guid InventoryDocumentId { get; set; }
    public int LineNumber { get; set; }
    public Guid ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}

public sealed class RevenueStatistics
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public decimal TotalRevenue { get; set; }
    public int SaleCount { get; set; }
    public decimal AverageSale { get; set; }
    public IReadOnlyList<DailyRevenue> DailyTotals { get; set; } = [];
}

public sealed class DailyRevenue
{
    public DateTime Date { get; set; }
    public decimal TotalRevenue { get; set; }
    public int SaleCount { get; set; }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum InventoryDocumentType
{
    Receipt,
    Sale,
    Adjustment
}

public sealed class StoreData
{
    public List<Product> Products { get; set; } = [];
    public List<InventoryDocument> Documents { get; set; } = [];
}
