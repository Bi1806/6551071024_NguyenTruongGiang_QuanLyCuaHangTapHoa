using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTapHoa.Data;
using QuanLyCuaHangTapHoa.Models;

namespace QuanLyCuaHangTapHoa.Services;

public static class StoreDatabaseInitializer
{
    public static void Initialize(DbContextOptions<StoreDbContext> options, JsonDataStore legacyDataStore)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(legacyDataStore);

        using StoreDbContext db = new(options);
        db.Database.EnsureCreated();

        if (db.Products.Any() || db.Documents.Any())
            return;

        StoreData legacyData = legacyDataStore.FileExists ? legacyDataStore.Load() : new StoreData();
        if (legacyData.Products.Count > 0 || legacyData.Documents.Count > 0)
        {
            ImportLegacyData(db, legacyData);
            return;
        }

        db.Products.AddRange(CreateStarterProducts());
        db.SaveChanges();
    }

    private static void ImportLegacyData(StoreDbContext db, StoreData legacyData)
    {
        using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = db.Database.BeginTransaction();

        foreach (InventoryDocument document in legacyData.Documents)
        {
            for (int i = 0; i < document.Lines.Count; i++)
            {
                document.Lines[i].InventoryDocumentId = document.Id;
                document.Lines[i].LineNumber = i + 1;
            }
        }

        db.Products.AddRange(legacyData.Products);
        db.Documents.AddRange(legacyData.Documents);
        db.SaveChanges();
        transaction.Commit();
    }

    private static Product[] CreateStarterProducts()
    {
        return
        [
            new() { Code = "HH001", Name = "Gạo ST25", Category = "Thực phẩm", Unit = "Kg", CostPrice = 22000, SellingPrice = 28000, StockQuantity = 45, ReorderLevel = 10 },
            new() { Code = "HH002", Name = "Mì gói Hảo Hảo", Category = "Thực phẩm", Unit = "Gói", CostPrice = 3500, SellingPrice = 5000, StockQuantity = 120, ReorderLevel = 24 },
            new() { Code = "HH003", Name = "Dầu ăn Tường An", Category = "Thực phẩm", Unit = "Chai", CostPrice = 36000, SellingPrice = 42000, StockQuantity = 18, ReorderLevel = 5 },
            new() { Code = "HH004", Name = "Đường tinh luyện", Category = "Thực phẩm", Unit = "Kg", CostPrice = 18000, SellingPrice = 22000, StockQuantity = 20, ReorderLevel = 5 },
            new() { Code = "HH005", Name = "Nước mắm Nam Ngư", Category = "Gia vị", Unit = "Chai", CostPrice = 26000, SellingPrice = 32000, StockQuantity = 15, ReorderLevel = 5 },
            new() { Code = "HH006", Name = "Sữa tươi Vinamilk", Category = "Đồ uống", Unit = "Hộp", CostPrice = 7500, SellingPrice = 10000, StockQuantity = 30, ReorderLevel = 8 },
            new() { Code = "HH007", Name = "Nước suối Aquafina", Category = "Đồ uống", Unit = "Chai", CostPrice = 4500, SellingPrice = 7000, StockQuantity = 36, ReorderLevel = 10 },
            new() { Code = "HH008", Name = "Bột giặt OMO", Category = "Gia dụng", Unit = "Túi", CostPrice = 58000, SellingPrice = 68000, StockQuantity = 8, ReorderLevel = 4 },
            new() { Code = "HH009", Name = "Trứng gà", Category = "Thực phẩm", Unit = "Vỉ", CostPrice = 26000, SellingPrice = 33000, StockQuantity = 12, ReorderLevel = 4 },
            new() { Code = "HH010", Name = "Bánh quy", Category = "Bánh kẹo", Unit = "Hộp", CostPrice = 18000, SellingPrice = 25000, StockQuantity = 10, ReorderLevel = 3 }
        ];
    }
}
