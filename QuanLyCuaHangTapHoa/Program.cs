using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTapHoa.Data;
using QuanLyCuaHangTapHoa.Services;

namespace QuanLyCuaHangTapHoa
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            const string connectionString = "Server=LAPTOP-BHA07K98;Database=QuanLyCuaHangTapHoa;Trusted_Connection=True;TrustServerCertificate=True;";
            DbContextOptions<StoreDbContext> options = new DbContextOptionsBuilder<StoreDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            try
            {
                StoreDatabaseInitializer.Initialize(options, new JsonDataStore());
                Application.Run(new FrmMain(new StoreService(options)));
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"Không thể khởi tạo hoặc kết nối cơ sở dữ liệu SQL Server LocalDB.\n\n{exception.Message}",
                    "Lỗi cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}