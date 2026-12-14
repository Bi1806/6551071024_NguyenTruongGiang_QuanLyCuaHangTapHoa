
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyCuaHangTapHoa.Models;
using QuanLyCuaHangTapHoa.Services;

namespace QuanLyCuaHangTapHoa
{
    public partial class FrmMain : Form
    {
        private readonly Color navy = Color.FromArgb(53, 33, 66);
        private readonly Color primary = Color.FromArgb(143, 79, 174);
        private readonly Color background = Color.FromArgb(249, 246, 250);
        private TableLayoutPanel rootLayout = null!;
        private Panel sidebar = null!;
        private TableLayoutPanel workspace = null!;
        private Panel content = null!;
        private Label lblPageTitle = null!;
        private readonly Button[] navigationButtons = new Button[7];
        private readonly StoreService store;
        private string pendingProductSearch = string.Empty;

        public FrmMain(StoreService store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            InitializeComponent();
            BuildInterface();
        }

        private static Font FontOf(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);

        private void BuildInterface()
        {
            Text = "Tạp Hóa Pro | Quản lý cửa hàng";
            ClientSize = new Size(1280, 800);
            MinimumSize = new Size(1080, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = FontOf(10);

            rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = background
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245));
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(rootLayout);

            BuildSidebar();
            rootLayout.Controls.Add(sidebar, 0, 0);

            workspace = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = background
            };
            workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rootLayout.Controls.Add(workspace, 1, 0);

            content = new Panel { Dock = DockStyle.Fill, BackColor = background, Padding = new Padding(26, 30, 26, 22), Margin = Padding.Empty };
            workspace.Controls.Add(content, 0, 1);
            BuildHeader();
            ShowPage("Trang chủ");
        }

        private void BuildSidebar()
        {
            sidebar = new Panel { Dock = DockStyle.Fill, BackColor = navy, Margin = Padding.Empty };

            Label brandIcon = new Label
            {
                Text = "🛒",
                Font = new Font("Segoe UI Emoji", 20, FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = primary,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(18, 22),
                Size = new Size(42, 42)
            };
            Label brand = new Label
            {
                Text = "TẠP HÓA",
                Font = FontOf(14, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(72, 19),
                Size = new Size(155, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label brandSubtitle = new Label
            {
                Text = "QUẢN LÝ CỬA HÀNG",
                Font = FontOf(8, FontStyle.Bold),
                ForeColor = Color.FromArgb(207, 183, 217),
                Location = new Point(73, 45),
                Size = new Size(155, 18),
                TextAlign = ContentAlignment.MiddleLeft
            };
            Panel brandDivider = new Panel
            {
                BackColor = Color.FromArgb(82, 65, 92),
                Location = new Point(18, 84),
                Size = new Size(209, 1)
            };
            sidebar.Controls.Add(brandIcon);
            sidebar.Controls.Add(brand);
            sidebar.Controls.Add(brandSubtitle);
            sidebar.Controls.Add(brandDivider);
            sidebar.Controls.Add(new Label { Text = "ĐIỀU HƯỚNG", Font = FontOf(8, FontStyle.Bold), ForeColor = Color.FromArgb(184, 155, 198), Location = new Point(20, 108), AutoSize = true });

            string[] menus = { "⌂   Trang chủ", "▦   Hàng hóa", "⇩   Nhập hàng", "▣   Bán lẻ", "₫   Doanh thu", "▤   Tồn kho", "⚠   Cảnh báo" };
            for (int i = 0; i < menus.Length; i++)
            {
                string page = menus[i].Substring(4);
                Button button = new Button
                {
                    Text = menus[i], Tag = page, Location = new Point(14, 137 + i * 50), Size = new Size(217, 44),
                    FlatStyle = FlatStyle.Flat, BackColor = navy, ForeColor = Color.FromArgb(238, 226, 242),
                    Font = FontOf(10.5f), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Cursor = Cursors.Hand
                };
                button.FlatAppearance.BorderSize = 0;
                button.Click += (_, _) => ShowPage(page);
                button.MouseEnter += (_, _) => { if (button.BackColor != primary) button.BackColor = Color.FromArgb(78, 49, 92); };
                button.MouseLeave += (_, _) => { if (button.BackColor != primary) button.BackColor = navy; };
                navigationButtons[i] = button;
                sidebar.Controls.Add(button);
            }

            Panel account = new Panel { Dock = DockStyle.Bottom, Height = 74, BackColor = Color.FromArgb(65, 42, 78), Padding = new Padding(20, 13, 10, 10) };
            account.Controls.Add(new Label { Text = "NV", Font = FontOf(10, FontStyle.Bold), ForeColor = Color.White, BackColor = primary, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(39, 39), Location = new Point(20, 17) });
            account.Controls.Add(new Label { Text = "Nhân viên quản lý", Font = FontOf(9, FontStyle.Bold), ForeColor = Color.White, Location = new Point(72, 17), AutoSize = true });
            account.Controls.Add(new Label { Text = "Đang hoạt động  ●", Font = FontOf(8), ForeColor = Color.FromArgb(125, 211, 172), Location = new Point(72, 39), AutoSize = true });
            sidebar.Controls.Add(account);
        }

        private void BuildHeader()
        {
            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(28, 12, 24, 10), Margin = Padding.Empty };
            workspace.Controls.Add(header, 0, 0);
            lblPageTitle = new Label { Text = "TRANG CHỦ", Font = FontOf(16, FontStyle.Bold), ForeColor = navy, Location = new Point(30, 17), AutoSize = true };
            header.Controls.Add(lblPageTitle);
            TextBox search = new TextBox { PlaceholderText = "⌕  Tìm kiếm nhanh...", Font = FontOf(10), BorderStyle = BorderStyle.FixedSingle, Size = new Size(250, 32), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(header.Width - 550, 20) };
            search.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                pendingProductSearch = search.Text;
                ShowPage("Hàng hóa");
            };
            search.Left = header.Width - 550;
            header.Resize += (_, _) => search.Left = header.ClientSize.Width - 550;
            header.Controls.Add(search);
            Button notification = new Button { Text = "♧", Font = FontOf(16), FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(97, 112, 137), Size = new Size(38, 35), Location = new Point(header.Width - 285, 17), Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
            notification.FlatAppearance.BorderSize = 0;
            notification.Click += (_, _) => ShowPage("Cảnh báo");
            header.Controls.Add(notification);
            header.Controls.Add(new Label { Text = DateTime.Now.ToString("dddd, dd/MM/yyyy"), Font = FontOf(9), ForeColor = Color.FromArgb(117, 130, 151), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(header.Width - 235, 48), AutoSize = true });
            header.Controls.Add(new Label { Text = "Nhân viên quản lý", Font = FontOf(9, FontStyle.Bold), ForeColor = navy, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(header.Width - 225, 22), AutoSize = true });
        }

        private void ShowPage(string page)
        {
            content.Controls.Clear();
            lblPageTitle.Text = page.ToUpper();
            for (int i = 0; i < navigationButtons.Length; i++)
            {
                bool active = (string)navigationButtons[i].Tag! == page;
                navigationButtons[i].BackColor = active ? primary : navy;
                navigationButtons[i].ForeColor = active ? Color.White : Color.FromArgb(238, 226, 242);
            }
            switch (page)
            {
                case "Trang chủ": ShowDashboard(); break;
                case "Hàng hóa": ShowProductsPage(); break;
                case "Nhập hàng": ShowReceiptPage(); break;
                case "Bán lẻ": ShowSalesPage(); break;
                case "Doanh thu": ShowRevenuePage(); break;
                case "Tồn kho": ShowInventoryPage(); break;
                case "Cảnh báo": ShowAlertsPage(); break;
            }
        }

        private void ShowProductsPage()
        {
            TableLayoutPanel page = CreateManagementLayout("Quản lý danh mục và giá hàng hóa.", 3);
            content.Controls.Add(page);

            Panel toolbar = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 8) };
            TextBox search = new() { PlaceholderText = "Tìm theo mã, tên hoặc nhóm...", Text = pendingProductSearch, Width = 260, Height = 32, Location = new Point(0, 5), Anchor = AnchorStyles.Left | AnchorStyles.Top };
            pendingProductSearch = string.Empty;
            toolbar.Controls.Add(search);
            FlowLayoutPanel actions = new() { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            Button add = CreateActionButton("＋  Thêm hàng");
            Button edit = CreateActionButton("Sửa");
            Button delete = CreateActionButton("Xóa", true);
            actions.Controls.AddRange([add, edit, delete]);
            toolbar.Controls.Add(actions);
            page.Controls.Add(toolbar, 0, 1);

            DataGridView grid = CreateGrid(Array.Empty<string>());
            AddBoundColumn(grid, "MÃ HÀNG", nameof(Product.Code));
            AddBoundColumn(grid, "TÊN HÀNG", nameof(Product.Name), 2);
            AddBoundColumn(grid, "NHÓM", nameof(Product.Category));
            AddBoundColumn(grid, "ĐVT", nameof(Product.Unit));
            AddBoundColumn(grid, "GIÁ VỐN", nameof(Product.CostPrice), format: "N0");
            AddBoundColumn(grid, "GIÁ BÁN", nameof(Product.SellingPrice), format: "N0");
            AddBoundColumn(grid, "TỒN", nameof(Product.StockQuantity), format: "N2");
            AddBoundColumn(grid, "NGƯỠNG", nameof(Product.ReorderLevel), format: "N2");
            page.Controls.Add(grid, 0, 2);

            void RefreshProducts()
            {
                grid.DataSource = store.GetProducts(search.Text).ToList();
            }

            Product? SelectedProduct() => grid.CurrentRow?.DataBoundItem as Product;
            search.TextChanged += (_, _) => RefreshProducts();
            add.Click += (_, _) =>
            {
                Product? product = ShowProductEditor(null);
                if (product is null) return;
                try { store.SaveProduct(product); RefreshProducts(); }
                catch (Exception exception) { ShowOperationError(exception); }
            };
            edit.Click += (_, _) =>
            {
                Product? selected = SelectedProduct();
                if (selected is null) { MessageBox.Show(this, "Hãy chọn hàng hóa cần sửa.", "Hàng hóa", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                Product? product = ShowProductEditor(selected);
                if (product is null) return;
                try { store.SaveProduct(product); RefreshProducts(); }
                catch (Exception exception) { ShowOperationError(exception); }
            };
            delete.Click += (_, _) =>
            {
                Product? selected = SelectedProduct();
                if (selected is null) { MessageBox.Show(this, "Hãy chọn hàng hóa cần xóa.", "Hàng hóa", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (MessageBox.Show(this, $"Xóa hàng hóa ‘{selected.Name}’?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                try { store.DeleteProduct(selected.Id); RefreshProducts(); }
                catch (Exception exception) { ShowOperationError(exception); }
            };
            RefreshProducts();
        }

        private void ShowReceiptPage()
        {
            ShowTransactionPage(InventoryDocumentType.Receipt);
        }

        private void ShowSalesPage()
        {
            ShowTransactionPage(InventoryDocumentType.Sale);
        }

        private void ShowRevenuePage()
        {
            TableLayoutPanel page = CreateManagementLayout("Thống kê doanh thu từ các phiếu bán hàng theo khoảng thời gian.", 4);
            page.RowStyles[2] = new RowStyle(SizeType.Absolute, 128);
            page.RowStyles[3] = new RowStyle(SizeType.Percent, 100);
            content.Controls.Add(page);

            Panel toolbar = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 8) };
            FlowLayoutPanel filters = new()
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 3, 0, 0)
            };
            DateTime today = DateTime.Today;
            DateTimePicker fromDate = new()
            {
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(today.Year, today.Month, 1),
                MaxDate = today,
                Width = 120,
                Margin = new Padding(4, 2, 12, 2)
            };
            DateTimePicker toDate = new()
            {
                Format = DateTimePickerFormat.Short,
                Value = today,
                MaxDate = today,
                Width = 120,
                Margin = new Padding(4, 2, 12, 2)
            };
            Button apply = CreateActionButton("Thống kê");
            filters.Controls.Add(new Label { Text = "Từ ngày", AutoSize = true, Padding = new Padding(0, 8, 0, 0), Margin = new Padding(0, 2, 0, 2) });
            filters.Controls.Add(fromDate);
            filters.Controls.Add(new Label { Text = "Đến ngày", AutoSize = true, Padding = new Padding(0, 8, 0, 0), Margin = new Padding(0, 2, 0, 2) });
            filters.Controls.Add(toDate);
            filters.Controls.Add(apply);
            toolbar.Controls.Add(filters);
            page.Controls.Add(toolbar, 0, 1);

            TableLayoutPanel summaryCards = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 3, 0, 8),
                Margin = Padding.Empty
            };
            for (int i = 0; i < 3; i++)
                summaryCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            summaryCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            page.Controls.Add(summaryCards, 0, 2);

            Panel tableArea = new() { Dock = DockStyle.Fill, BackColor = Color.White };
            DataGridView grid = CreateGrid(Array.Empty<string>());
            AddBoundColumn(grid, "NGÀY", nameof(DailyRevenue.Date), format: "dd/MM/yyyy");
            AddBoundColumn(grid, "SỐ ĐƠN", nameof(DailyRevenue.SaleCount), format: "N0");
            AddBoundColumn(grid, "DOANH THU", nameof(DailyRevenue.TotalRevenue), format: "N0");
            Label emptyState = CreateGridEmptyState("Chưa có đơn bán", "Không có doanh thu trong khoảng thời gian đã chọn.");
            tableArea.Controls.Add(grid);
            tableArea.Controls.Add(emptyState);
            page.Controls.Add(tableArea, 0, 3);

            void RefreshReport()
            {
                try
                {
                    RevenueStatistics report = store.GetRevenueStatistics(fromDate.Value, toDate.Value);
                    string period = $"{report.FromDate:dd/MM/yyyy} - {report.ToDate:dd/MM/yyyy}";
                    summaryCards.Controls.Clear();
                    summaryCards.Controls.Add(CreateCard("TỔNG DOANH THU", $"{report.TotalRevenue:N0} ₫", period, Color.FromArgb(67, 151, 105), "₫", Color.FromArgb(240, 248, 242)), 0, 0);
                    summaryCards.Controls.Add(CreateCard("SỐ ĐƠN BÁN", report.SaleCount.ToString("N0"), "Trong khoảng thời gian", primary, "▣", Color.FromArgb(245, 240, 250)), 1, 0);
                    summaryCards.Controls.Add(CreateCard("TRUNG BÌNH / ĐƠN", $"{report.AverageSale:N0} ₫", "Giá trị mỗi phiếu bán", Color.FromArgb(218, 145, 52), "∑", Color.FromArgb(253, 247, 237)), 2, 0);
                    grid.DataSource = report.DailyTotals.ToList();
                    grid.Visible = report.DailyTotals.Count > 0;
                    emptyState.Visible = report.DailyTotals.Count == 0;
                    if (emptyState.Visible)
                        emptyState.BringToFront();
                }
                catch (Exception exception)
                {
                    ShowOperationError(exception);
                }
            }

            apply.Click += (_, _) => RefreshReport();
            RefreshReport();
        }

        private void ShowInventoryPage()
        {
            TableLayoutPanel page = CreateManagementLayout("Theo dõi số lượng, giá trị và ngưỡng tồn tối thiểu.", 3);
            content.Controls.Add(page);
            Panel toolbar = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 8) };
            TextBox search = new() { PlaceholderText = "Tìm theo mã, tên hoặc nhóm...", Width = 260, Location = new Point(0, 5), Anchor = AnchorStyles.Left | AnchorStyles.Top };
            toolbar.Controls.Add(search);
            FlowLayoutPanel actions = new() { Dock = DockStyle.Right, AutoSize = true, FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            Button receive = CreateActionButton("＋  Nhập hàng");
            Button adjust = CreateActionButton("Điều chỉnh tồn", true);
            actions.Controls.AddRange([receive, adjust]);
            toolbar.Controls.Add(actions);
            page.Controls.Add(toolbar, 0, 1);

            DataGridView grid = CreateGrid(Array.Empty<string>());
            AddBoundColumn(grid, "MÃ HÀNG", nameof(Product.Code));
            AddBoundColumn(grid, "TÊN HÀNG", nameof(Product.Name), 2);
            AddBoundColumn(grid, "NHÓM", nameof(Product.Category));
            AddBoundColumn(grid, "ĐVT", nameof(Product.Unit));
            AddBoundColumn(grid, "SỐ LƯỢNG TỒN", nameof(Product.StockQuantity), format: "N2");
            AddBoundColumn(grid, "GIÁ VỐN", nameof(Product.CostPrice), format: "N0");
            AddBoundColumn(grid, "GIÁ TRỊ TỒN", nameof(Product.StockQuantity), format: "N0", columnName: "StockValue");
            AddBoundColumn(grid, "NGƯỠNG", nameof(Product.ReorderLevel), format: "N2");
            grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || grid.Rows[e.RowIndex].DataBoundItem is not Product product) return;
                if (grid.Columns[e.ColumnIndex].Name == "StockValue")
                {
                    e.Value = (product.StockQuantity * product.CostPrice).ToString("N0");
                    e.FormattingApplied = true;
                }
            };
            page.Controls.Add(grid, 0, 2);

            void RefreshInventory() => grid.DataSource = store.GetProducts(search.Text).ToList();
            search.TextChanged += (_, _) => RefreshInventory();
            receive.Click += (_, _) => ShowPage("Nhập hàng");
            adjust.Click += (_, _) =>
            {
                if (grid.CurrentRow?.DataBoundItem is not Product selected)
                {
                    MessageBox.Show(this, "Hãy chọn hàng hóa cần điều chỉnh.", "Tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                (decimal quantityChange, string note)? adjustment = ShowStockAdjustmentEditor(selected);
                if (adjustment is null) return;
                try
                {
                    store.AdjustStock(selected.Id, adjustment.Value.quantityChange, adjustment.Value.note);
                    RefreshInventory();
                }
                catch (Exception exception) { ShowOperationError(exception); }
            };
            RefreshInventory();
        }

        private (decimal quantityChange, string note)? ShowStockAdjustmentEditor(Product product)
        {
            using Form dialog = new()
            {
                Text = $"Điều chỉnh tồn - {product.Name}",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(420, 230),
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                Font = FontOf(9)
            };
            TableLayoutPanel fields = new() { Dock = DockStyle.Top, Height = 165, Padding = new Padding(18, 12, 18, 4), ColumnCount = 2, RowCount = 3 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 3; i++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333f));
            ComboBox direction = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            direction.Items.AddRange(["Tăng tồn", "Giảm tồn"]);
            direction.SelectedIndex = 0;
            NumericUpDown amount = CreateQuantityInput(1);
            TextBox note = new() { Dock = DockStyle.Fill, Text = "Kiểm kê" };
            string[] labels = ["Thao tác", "Số lượng", "Ghi chú"];
            Control[] inputs = [direction, amount, note];
            for (int i = 0; i < inputs.Length; i++)
            {
                fields.Controls.Add(new Label { Text = labels[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, i);
                fields.Controls.Add(inputs[i], 1, i);
            }
            dialog.Controls.Add(fields);
            FlowLayoutPanel buttons = new() { Dock = DockStyle.Bottom, Height = 56, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(12) };
            Button save = CreateActionButton("Lưu điều chỉnh"); save.DialogResult = DialogResult.OK;
            Button cancel = CreateActionButton("Hủy", true); cancel.DialogResult = DialogResult.Cancel;
            buttons.Controls.Add(save); buttons.Controls.Add(cancel);
            dialog.Controls.Add(buttons);
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            if (dialog.ShowDialog(this) != DialogResult.OK) return null;
            decimal change = direction.SelectedIndex == 0 ? amount.Value : -amount.Value;
            return (change, note.Text);
        }

        private void ShowAlertsPage()
        {
            TableLayoutPanel page = CreateManagementLayout("Các mặt hàng cần nhập thêm hoặc kiểm tra ngay.", 3);
            content.Controls.Add(page);
            Panel toolbar = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 8) };
            Label summary = new() { Dock = DockStyle.Left, AutoSize = true, Font = FontOf(10, FontStyle.Bold), ForeColor = navy, TextAlign = ContentAlignment.MiddleLeft };
            Button receive = CreateActionButton("＋  Lập phiếu nhập");
            receive.Dock = DockStyle.Right;
            toolbar.Controls.Add(summary);
            toolbar.Controls.Add(receive);
            page.Controls.Add(toolbar, 0, 1);

            DataGridView grid = CreateGrid(Array.Empty<string>());
            AddBoundColumn(grid, "TRẠNG THÁI", "Status");
            AddBoundColumn(grid, "MÃ HÀNG", nameof(Product.Code));
            AddBoundColumn(grid, "TÊN HÀNG", nameof(Product.Name), 2);
            AddBoundColumn(grid, "NHÓM", nameof(Product.Category));
            AddBoundColumn(grid, "ĐVT", nameof(Product.Unit));
            AddBoundColumn(grid, "TỒN HIỆN TẠI", nameof(Product.StockQuantity), format: "N2");
            AddBoundColumn(grid, "NGƯỠNG CẢNH BÁO", nameof(Product.ReorderLevel), format: "N2");
            AddBoundColumn(grid, "GIÁ TRỊ TỒN", "StockValue", format: "N0");
            page.Controls.Add(grid, 0, 2);

            List<Product> lowStock = store.GetProducts().Where(product => product.StockQuantity <= product.ReorderLevel).ToList();
            summary.Text = $"{lowStock.Count} mặt hàng cần theo dõi   •   {lowStock.Count(product => product.StockQuantity == 0)} đã hết hàng";
            grid.DataSource = lowStock.Select(product => new
            {
                Status = product.StockQuantity == 0 ? "HẾT HÀNG" : "SẮP HẾT",
                product.Code,
                product.Name,
                product.Category,
                product.Unit,
                product.StockQuantity,
                product.ReorderLevel,
                StockValue = product.StockQuantity * product.CostPrice
            }).ToList();
            receive.Click += (_, _) => ShowPage("Nhập hàng");
            grid.CellFormatting += (_, e) =>
            {
                if (e.RowIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Status")
                {
                    e.CellStyle.ForeColor = Equals(e.Value, "HẾT HÀNG") ? Color.FromArgb(190, 65, 70) : Color.FromArgb(198, 129, 35);
                    e.CellStyle.Font = FontOf(8, FontStyle.Bold);
                }
            };
        }

        private void ShowTransactionPage(InventoryDocumentType type)
        {
            bool isReceipt = type == InventoryDocumentType.Receipt;
            string title = isReceipt ? "Lập phiếu nhập hàng và cập nhật tồn kho." : "Tạo đơn bán lẻ và tự động trừ tồn kho.";
            TableLayoutPanel page = CreateManagementLayout(title, 5);
            page.RowStyles[2] = new RowStyle(SizeType.Percent, 48);
            page.RowStyles[3] = new RowStyle(SizeType.Absolute, 48);
            page.RowStyles[4] = new RowStyle(SizeType.Percent, 52);
            content.Controls.Add(page);

            List<InventoryDocumentLine> cart = [];
            Panel itemToolbar = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 5) };
            FlowLayoutPanel itemControls = new() { Dock = DockStyle.Fill, WrapContents = false, FlowDirection = FlowDirection.LeftToRight, AutoScroll = true, Padding = new Padding(0, 4, 0, 0) };
            ComboBox products = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList, Font = FontOf(9), Margin = new Padding(0, 2, 8, 2), DisplayMember = nameof(Product.Name), FormattingEnabled = true };
            products.Format += (_, e) =>
            {
                if (e.ListItem is Product product)
                    e.Value = $"{product.Code} - {product.Name}";
            };
            NumericUpDown quantity = CreateQuantityInput(1);
            quantity.Width = 105;
            quantity.Margin = new Padding(0, 2, 8, 2);
            NumericUpDown unitPrice = CreateMoneyInput(0);
            unitPrice.Width = 135;
            unitPrice.Margin = new Padding(0, 2, 8, 2);
            Button addLine = CreateActionButton("＋  Thêm vào phiếu");
            Button removeLine = CreateActionButton("Bỏ dòng", true);
            itemControls.Controls.AddRange([products, quantity, unitPrice, addLine, removeLine]);
            itemToolbar.Controls.Add(itemControls);
            page.Controls.Add(itemToolbar, 0, 1);

            DataGridView cartGrid = CreateGrid(Array.Empty<string>());
            AddBoundColumn(cartGrid, "MÃ HÀNG", nameof(InventoryDocumentLine.ProductCode));
            AddBoundColumn(cartGrid, "TÊN HÀNG", nameof(InventoryDocumentLine.ProductName), 2);
            AddBoundColumn(cartGrid, "ĐVT", nameof(InventoryDocumentLine.Unit));
            AddBoundColumn(cartGrid, "SỐ LƯỢNG", nameof(InventoryDocumentLine.Quantity), format: "N2");
            AddBoundColumn(cartGrid, isReceipt ? "GIÁ NHẬP" : "ĐƠN GIÁ", nameof(InventoryDocumentLine.UnitPrice), format: "N0");
            AddBoundColumn(cartGrid, "THÀNH TIỀN", nameof(InventoryDocumentLine.LineTotal), format: "N0");
            page.Controls.Add(cartGrid, 0, 2);

            Panel completeBar = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 4) };
            TextBox note = new() { PlaceholderText = "Ghi chú (không bắt buộc)", Width = 280, Location = new Point(0, 8), Anchor = AnchorStyles.Left | AnchorStyles.Top };
            Label total = new() { Text = "Tổng: 0", Font = FontOf(11, FontStyle.Bold), ForeColor = navy, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            Button complete = CreateActionButton(isReceipt ? "Lưu phiếu nhập" : "Hoàn tất bán hàng");
            complete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            completeBar.Controls.Add(note);
            completeBar.Controls.Add(total);
            completeBar.Controls.Add(complete);
            void LayoutCompleteBar()
            {
                complete.Left = completeBar.ClientSize.Width - complete.Width;
                total.Left = complete.Left - total.Width - 18;
            }
            completeBar.Resize += (_, _) => LayoutCompleteBar();
            complete.SizeChanged += (_, _) => LayoutCompleteBar();
            page.Controls.Add(completeBar, 0, 3);

            DataGridView history = CreateGrid(Array.Empty<string>());
            AddBoundColumn(history, "MÃ PHIẾU", "Code");
            AddBoundColumn(history, "THỜI GIAN", "CreatedAt", format: "dd/MM/yyyy HH:mm");
            AddBoundColumn(history, "SỐ MẶT HÀNG", "ItemCount");
            AddBoundColumn(history, "TỔNG TIỀN", "TotalAmount", format: "N0");
            AddBoundColumn(history, "GHI CHÚ", "Note", 2);
            page.Controls.Add(history, 0, 4);

            void RefreshProducts()
            {
                Guid? selectedId = (products.SelectedItem as Product)?.Id;
                List<Product> available = store.GetProducts().Where(product => isReceipt || product.StockQuantity > 0).ToList();
                products.DataSource = null;
                products.DataSource = available;
                if (selectedId.HasValue)
                    products.SelectedItem = available.FirstOrDefault(product => product.Id == selectedId.Value);
                UpdateUnitPrice();
            }

            void RefreshDocuments()
            {
                history.DataSource = store.GetDocuments(type).Select(document => new
                {
                    document.Code,
                    document.CreatedAt,
                    ItemCount = document.Lines.Count,
                    document.TotalAmount,
                    document.Note
                }).ToList();
            }

            void RefreshCart()
            {
                cartGrid.DataSource = null;
                cartGrid.DataSource = cart.ToList();
                total.Text = $"Tổng: {cart.Sum(line => line.LineTotal):N0}";
                LayoutCompleteBar();
            }

            void UpdateUnitPrice()
            {
                if (products.SelectedItem is Product selected)
                    unitPrice.Value = Math.Clamp(isReceipt ? selected.CostPrice : selected.SellingPrice, 0, 1_000_000_000);
            }

            products.SelectedIndexChanged += (_, _) => UpdateUnitPrice();
            addLine.Click += (_, _) =>
            {
                if (products.SelectedItem is not Product selected) { MessageBox.Show(this, "Hãy tạo hàng hóa trước khi lập phiếu.", "Thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                cart.Add(new InventoryDocumentLine
                {
                    ProductId = selected.Id,
                    ProductCode = selected.Code,
                    ProductName = selected.Name,
                    Unit = selected.Unit,
                    Quantity = quantity.Value,
                    UnitPrice = unitPrice.Value
                });
                RefreshCart();
            };
            removeLine.Click += (_, _) =>
            {
                if (cartGrid.CurrentRow?.DataBoundItem is not InventoryDocumentLine selected) return;
                cart.Remove(selected);
                RefreshCart();
            };
            complete.Click += (_, _) =>
            {
                try
                {
                    InventoryDocument document = isReceipt ? store.ReceiveStock(cart, note.Text) : store.Sell(cart, note.Text);
                    cart.Clear();
                    note.Clear();
                    RefreshCart();
                    RefreshProducts();
                    RefreshDocuments();
                    MessageBox.Show(this, $"Đã lưu phiếu {document.Code}.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception exception) { ShowOperationError(exception); }
            };

            RefreshProducts();
            RefreshCart();
            RefreshDocuments();
        }

        private TableLayoutPanel CreateManagementLayout(string subtitle, int rows)
        {
            TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = rows, Margin = Padding.Empty, Padding = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            for (int i = 2; i < rows; i++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(new Label { Text = subtitle, Font = FontOf(9), ForeColor = Color.FromArgb(119, 133, 157), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            return layout;
        }

        private Button CreateActionButton(string text, bool destructive = false)
        {
            Button button = new()
            {
                Text = text,
                AutoSize = true,
                Height = 34,
                Margin = new Padding(5, 2, 0, 2),
                Padding = new Padding(10, 0, 10, 0),
                BackColor = destructive ? Color.FromArgb(252, 242, 242) : primary,
                ForeColor = destructive ? Color.FromArgb(190, 65, 70) : Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = FontOf(9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private static void AddBoundColumn(DataGridView grid, string header, string property, float fillWeight = 1, string? format = null, string? columnName = null)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                Name = columnName ?? property,
                DataPropertyName = property,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = fillWeight,
                DefaultCellStyle = { Format = format ?? string.Empty }
            });
        }

        private Product? ShowProductEditor(Product? product)
        {
            using Form dialog = new()
            {
                Text = product is null ? "Thêm hàng hóa" : "Sửa hàng hóa",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(440, 390),
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                Font = FontOf(9)
            };
            TableLayoutPanel fields = new() { Dock = DockStyle.Top, Height = 320, Padding = new Padding(18, 12, 18, 4), ColumnCount = 2, RowCount = 7 };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int row = 0; row < 7; row++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 7));
            TextBox code = new() { Text = product?.Code ?? string.Empty, Dock = DockStyle.Fill };
            TextBox name = new() { Text = product?.Name ?? string.Empty, Dock = DockStyle.Fill };
            TextBox category = new() { Text = product?.Category ?? "Chung", Dock = DockStyle.Fill };
            TextBox unit = new() { Text = product?.Unit ?? "Cái", Dock = DockStyle.Fill };
            NumericUpDown cost = CreateMoneyInput(product?.CostPrice ?? 0);
            NumericUpDown selling = CreateMoneyInput(product?.SellingPrice ?? 0);
            NumericUpDown reorder = CreateQuantityInput(product?.ReorderLevel ?? 5);
            Control[] inputs = [code, name, category, unit, cost, selling, reorder];
            string[] labels = ["Mã hàng", "Tên hàng", "Nhóm hàng", "Đơn vị tính", "Giá vốn", "Giá bán", "Ngưỡng cảnh báo"];
            for (int i = 0; i < inputs.Length; i++)
            {
                fields.Controls.Add(new Label { Text = labels[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, i);
                fields.Controls.Add(inputs[i], 1, i);
            }
            dialog.Controls.Add(fields);
            FlowLayoutPanel buttons = new() { Dock = DockStyle.Bottom, Height = 56, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(12) };
            Button save = CreateActionButton("Lưu"); save.DialogResult = DialogResult.OK;
            Button cancel = CreateActionButton("Hủy", true); cancel.DialogResult = DialogResult.Cancel;
            buttons.Controls.Add(save); buttons.Controls.Add(cancel);
            dialog.Controls.Add(buttons);
            dialog.AcceptButton = save;
            dialog.CancelButton = cancel;
            if (dialog.ShowDialog(this) != DialogResult.OK) return null;

            return new Product
            {
                Id = product?.Id ?? Guid.NewGuid(),
                Code = code.Text,
                Name = name.Text,
                Category = category.Text,
                Unit = unit.Text,
                CostPrice = cost.Value,
                SellingPrice = selling.Value,
                ReorderLevel = reorder.Value,
                StockQuantity = product?.StockQuantity ?? 0
            };
        }

        private static NumericUpDown CreateMoneyInput(decimal value)
        {
            return new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1_000_000_000, DecimalPlaces = 0, ThousandsSeparator = true, Value = Math.Clamp(value, 0, 1_000_000_000) };
        }

        private static NumericUpDown CreateQuantityInput(decimal value)
        {
            return new NumericUpDown { Dock = DockStyle.Fill, Minimum = 0, Maximum = 1_000_000, DecimalPlaces = 2, ThousandsSeparator = true, Value = Math.Clamp(value, 0, 1_000_000) };
        }

        private void ShowOperationError(Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể hoàn tất thao tác", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowDashboard()
        {
            IReadOnlyList<Product> products = store.GetProducts();
            IReadOnlyList<InventoryDocument> documents = store.GetDocuments();
            int outOfStock = products.Count(product => product.StockQuantity == 0);
            int lowStock = products.Count(product => product.StockQuantity > 0 && product.StockQuantity <= product.ReorderLevel);

            TableLayoutPanel dashboard = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty, Padding = Padding.Empty };
            dashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 128));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.Controls.Add(dashboard);

            TableLayoutPanel intro = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty };
            intro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            intro.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            intro.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            intro.Controls.Add(new Label { Text = "TỔNG QUAN HOẠT ĐỘNG", Font = FontOf(19, FontStyle.Bold), ForeColor = navy, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
            intro.Controls.Add(new Label { Text = "Tình hình kinh doanh và vận hành cửa hàng hôm nay.", Font = FontOf(9.5f), ForeColor = Color.FromArgb(119, 133, 157), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            dashboard.Controls.Add(intro, 0, 0);

            TableLayoutPanel cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Padding = new Padding(0, 3, 0, 8), Margin = Padding.Empty };
            for (int i = 0; i < 4; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            cards.Controls.Add(CreateCard("TỔNG SẢN PHẨM", products.Count.ToString("N0"), "Mặt hàng đang quản lý", primary, "▣", Color.FromArgb(245, 240, 250)), 0, 0);
            cards.Controls.Add(CreateCard("GIÁ TRỊ TỒN KHO", $"{store.GetInventoryValue():N0} ₫", "Tính theo giá vốn", Color.FromArgb(67, 151, 105), "▤", Color.FromArgb(240, 248, 242)), 1, 0);
            cards.Controls.Add(CreateCard("SẮP HẾT HÀNG", lowStock.ToString("N0"), "Cần kiểm tra nhập hàng", Color.FromArgb(218, 145, 52), "▲", Color.FromArgb(253, 247, 237)), 2, 0);
            cards.Controls.Add(CreateCard("HẾT HÀNG", outOfStock.ToString("N0"), "Sản phẩm tồn bằng 0", Color.FromArgb(207, 87, 91), "⊘", Color.FromArgb(252, 242, 242)), 3, 0);
            dashboard.Controls.Add(cards, 0, 1);

            TableLayoutPanel middle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 4, 0, 8), Margin = Padding.Empty };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            middle.Controls.Add(CreateQuickActionsPanel(), 0, 0);
            middle.Controls.Add(CreateAlertsPanel(), 1, 0);
            dashboard.Controls.Add(middle, 0, 2);

            TableLayoutPanel bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(0, 4, 0, 0), Margin = Padding.Empty };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
            string[][] bestSellers = documents
                .Where(document => document.Type == InventoryDocumentType.Sale)
                .SelectMany(document => document.Lines)
                .GroupBy(line => new { line.ProductName, line.ProductCode })
                .OrderByDescending(group => group.Sum(line => line.Quantity))
                .Take(5)
                .Select(group => new[] { group.Key.ProductName, group.Key.ProductCode, group.Sum(line => line.Quantity).ToString("N2") })
                .ToArray();
            string[][] recentActivity = documents.Take(5)
                .Select(document => new[]
                {
                    document.Code,
                    document.CreatedAt.ToString("HH:mm dd/MM"),
                    document.Type switch
                    {
                        InventoryDocumentType.Receipt => "Đã nhập",
                        InventoryDocumentType.Sale => "Đã bán",
                        _ => "Điều chỉnh"
                    }
                })
                .ToArray();
            bottom.Controls.Add(CreateDataSection("HÀNG HÓA BÁN CHẠY", "Xem danh sách", new[] { "SẢN PHẨM", "MÃ", "ĐÃ BÁN" }, "Chưa có dữ liệu bán hàng", "Sản phẩm bán chạy sẽ hiển thị tại đây.", bestSellers, "Hàng hóa"), 0, 0);
            bottom.Controls.Add(CreateDataSection("HOẠT ĐỘNG GẦN ĐÂY", "Xem tất cả", new[] { "GIAO DỊCH", "THỜI GIAN", "TRẠNG THÁI" }, "Chưa có giao dịch", "Phiếu nhập và đơn bán gần nhất sẽ hiển thị tại đây.", recentActivity, "Bán lẻ"), 1, 0);
            bottom.Controls.Add(CreateStockHealthPanel(), 2, 0);
            dashboard.Controls.Add(bottom, 0, 3);
        }

        private RoundedPanel CreateCard(string name, string value, string note, Color accent, string icon, Color tint)
        {
            RoundedPanel card = new RoundedPanel { Dock = DockStyle.Fill, BackColor = tint, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(13, 7, 10, 7), Radius = 10 };
            TableLayoutPanel cardLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = tint
            };
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 78));
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label nameLabel = new Label
            {
                Text = name,
                Font = FontOf(8, FontStyle.Bold),
                ForeColor = Color.FromArgb(102, 99, 108),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            Label iconLabel = new Label
            {
                Text = icon,
                Font = FontOf(15, FontStyle.Bold),
                ForeColor = accent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(2),
                Padding = new Padding(1)
            };
            Label valueLabel = new Label
            {
                Text = value,
                Font = FontOf(21, FontStyle.Bold),
                ForeColor = navy,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            Label noteLabel = new Label
            {
                Text = note,
                Font = FontOf(8),
                ForeColor = Color.FromArgb(129, 128, 135),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            cardLayout.Controls.Add(nameLabel, 0, 0);
            cardLayout.Controls.Add(iconLabel, 1, 0);
            cardLayout.Controls.Add(valueLabel, 0, 1);
            cardLayout.SetColumnSpan(valueLabel, 2);
            cardLayout.Controls.Add(noteLabel, 0, 2);
            cardLayout.SetColumnSpan(noteLabel, 2);
            card.Controls.Add(cardLayout);
            card.Paint += (_, e) => { using Pen pen = new(accent, 3); e.Graphics.DrawLine(pen, 0, 12, 0, card.Height - 12); };
            return card;
        }

        private RoundedPanel CreateQuickActionsPanel()
        {
            RoundedPanel panel = CreateDashboardPanel();
            TableLayoutPanel layout = CreatePanelLayout(3);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            layout.Controls.Add(CreatePanelHeading("THAO TÁC NHANH", "Lối tắt đến các chức năng thường dùng", "⚡"), 0, 0);

            TableLayoutPanel actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty };
            for (int i = 0; i < 3; i++) actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            actions.Controls.Add(CreateQuickAction("Tra cứu hàng hóa", "⌕", "Hàng hóa"), 0, 0);
            actions.Controls.Add(CreateQuickAction("Điều chỉnh tồn", "↔", "Tồn kho"), 1, 0);
            actions.Controls.Add(CreateQuickAction("Nhập hàng", "＋", "Nhập hàng"), 2, 0);
            actions.Controls.Add(CreateQuickAction("Bán lẻ", "▣", "Bán lẻ"), 0, 1);
            actions.Controls.Add(CreateQuickAction("Kiểm tra kho", "▤", "Tồn kho"), 1, 1);
            actions.Controls.Add(CreateQuickAction("Cảnh báo", "⚠", "Cảnh báo"), 2, 1);
            layout.Controls.Add(actions, 0, 1);
            layout.Controls.Add(new Label { Text = "Chọn thao tác để mở phân hệ tương ứng.", Font = FontOf(8), ForeColor = Color.FromArgb(143, 143, 151), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
            panel.Controls.Add(layout);
            return panel;
        }

        private RoundedPanel CreateAlertsPanel()
        {
            IReadOnlyList<Product> products = store.GetProducts();
            int lowStock = products.Count(product => product.StockQuantity > 0 && product.StockQuantity <= product.ReorderLevel);
            int outOfStock = products.Count(product => product.StockQuantity == 0);
            int todayDocuments = store.GetDocuments().Count(document => document.CreatedAt.Date == DateTime.Today);
            RoundedPanel panel = CreateDashboardPanel();
            TableLayoutPanel layout = CreatePanelLayout(4);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            for (int i = 0; i < 3; i++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333f));
            layout.Controls.Add(CreatePanelHeading("CẢNH BÁO & CÔNG VIỆC", "Các mục cần theo dõi", "♧"), 0, 0);
            layout.Controls.Add(CreateAlertRow("Hàng sắp hết", $"{lowStock} mặt hàng dưới ngưỡng cảnh báo", "!", Color.FromArgb(253, 247, 237), Color.FromArgb(211, 139, 43), "Cảnh báo"), 0, 1);
            layout.Controls.Add(CreateAlertRow("Hàng đã hết", $"{outOfStock} mặt hàng cần nhập thêm", "●", Color.FromArgb(252, 242, 242), Color.FromArgb(202, 83, 87), "Cảnh báo"), 0, 2);
            layout.Controls.Add(CreateAlertRow("Giao dịch hôm nay", $"{todayDocuments} phiếu nhập, bán hoặc điều chỉnh", "◷", Color.FromArgb(242, 246, 252), Color.FromArgb(89, 125, 177), "Nhập hàng"), 0, 3);
            panel.Controls.Add(layout);
            return panel;
        }

        private RoundedPanel CreateStockHealthPanel()
        {
            IReadOnlyList<Product> products = store.GetProducts();
            int outOfStock = products.Count(product => product.StockQuantity == 0);
            int lowStock = products.Count(product => product.StockQuantity > 0 && product.StockQuantity <= product.ReorderLevel);
            int healthy = products.Count - lowStock - outOfStock;
            RoundedPanel panel = CreateDashboardPanel();
            TableLayoutPanel layout = CreatePanelLayout(5);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            for (int i = 0; i < 3; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(CreatePanelHeading("TÌNH TRẠNG KHO", "Tổng quan phân loại", "▥"), 0, 0);
            layout.Controls.Add(CreateHealthRow("Tồn kho ổn định", Color.FromArgb(74, 166, 105), healthy, products.Count), 0, 1);
            layout.Controls.Add(CreateHealthRow("Sắp hết hàng", Color.FromArgb(231, 153, 55), lowStock, products.Count), 0, 2);
            layout.Controls.Add(CreateHealthRow("Đã hết hàng", Color.FromArgb(210, 87, 91), outOfStock, products.Count), 0, 3);
            layout.Controls.Add(new Label { Text = products.Count == 0 ? "Thêm hàng hóa để theo dõi tình trạng tồn kho." : $"Tổng cộng {products.Count} mặt hàng trong danh mục.", Font = FontOf(8), ForeColor = Color.FromArgb(143, 143, 151), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft }, 0, 4);
            panel.Controls.Add(layout);
            return panel;
        }

        private RoundedPanel CreateDashboardPanel()
        {
            return new RoundedPanel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 10, 0), Padding = new Padding(14, 11, 14, 10), Radius = 10 };
        }

        private TableLayoutPanel CreatePanelLayout(int rows)
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = rows,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return layout;
        }

        private Panel CreatePanelHeading(string title, string subtitle, string icon)
        {
            Panel heading = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            heading.Controls.Add(new Label { Text = title, Font = FontOf(9, FontStyle.Bold), ForeColor = navy, Location = new Point(0, 0), AutoSize = true });
            heading.Controls.Add(new Label { Text = subtitle, Font = FontOf(7.5f), ForeColor = Color.FromArgb(131, 131, 140), Location = new Point(0, 19), AutoSize = true });
            heading.Controls.Add(new Label { Text = icon, Font = FontOf(13, FontStyle.Bold), ForeColor = Color.FromArgb(115, 111, 121), Location = new Point(0, 2), AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right });
            heading.Resize += (_, _) => heading.Controls[2].Left = heading.ClientSize.Width - heading.Controls[2].Width - 2;
            return heading;
        }

        private Button CreateQuickAction(string text, string icon, string page)
        {
            Button button = new Button
            {
                Text = $"{icon}   {text}",
                Dock = DockStyle.Fill,
                Margin = new Padding(3),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(53, 49, 59),
                Font = FontOf(8.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(9, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(230, 226, 233);
            button.FlatAppearance.BorderSize = 1;
            button.MouseEnter += (_, _) => button.BackColor = Color.FromArgb(248, 243, 251);
            button.MouseLeave += (_, _) => button.BackColor = Color.White;
            button.Click += (_, _) => ShowPage(page);
            return button;
        }

        private Panel CreateAlertRow(string title, string description, string icon, Color tint, Color accent, string page)
        {
            Panel row = new Panel { Dock = DockStyle.Fill, BackColor = tint, Margin = new Padding(0, 1, 0, 2), Padding = new Padding(8, 1, 6, 1) };
            TableLayoutPanel rowLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty, BackColor = tint };
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
            rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rowLayout.Controls.Add(new Label { Text = icon, Font = FontOf(12, FontStyle.Bold), ForeColor = accent, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 0);
            TableLayoutPanel descriptionLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty, BackColor = tint };
            descriptionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            descriptionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            descriptionLayout.Controls.Add(new Label { Text = title, Font = FontOf(8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(55, 51, 60), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, AutoEllipsis = true }, 0, 0);
            descriptionLayout.Controls.Add(new Label { Text = description, Font = FontOf(7.5f), ForeColor = Color.FromArgb(111, 109, 116), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true }, 0, 1);
            rowLayout.Controls.Add(descriptionLayout, 1, 0);
            Button open = new Button { Text = "Mở", Font = FontOf(8, FontStyle.Bold), ForeColor = navy, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Cursor = Cursors.Hand, Margin = new Padding(2) };
            open.FlatAppearance.BorderSize = 0;
            open.Click += (_, _) => ShowPage(page);
            rowLayout.Controls.Add(open, 2, 0);
            row.Controls.Add(rowLayout);
            return row;
        }

        private Panel CreateHealthRow(string title, Color accent, int count, int total)
        {
            Panel row = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 1) };
            row.Controls.Add(new Label { Text = "●  " + title, Font = FontOf(8), ForeColor = Color.FromArgb(70, 67, 75), Location = new Point(0, 3), AutoSize = true });
            int percentage = total == 0 ? 0 : (int)Math.Round(count * 100d / total);
            Label value = new Label { Text = $"{count} ({percentage}%)", Font = FontOf(8, FontStyle.Bold), ForeColor = accent, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(row.Width - 24, 3) };
            row.Controls.Add(value);
            Panel track = new Panel { BackColor = Color.FromArgb(235, 234, 237), Location = new Point(0, 25), Size = new Size(100, 6), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
            Panel fill = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = percentage };
            track.Controls.Add(fill);
            row.Controls.Add(track);
            row.Resize += (_, _) =>
            {
                track.Width = Math.Max(0, row.ClientSize.Width);
                fill.Width = (int)(track.Width * percentage / 100d);
            };
            row.Resize += (_, _) => value.Left = Math.Max(0, row.ClientSize.Width - value.Width);
            return row;
        }

        private RoundedPanel CreateDataSection(string title, string link, string[] columns, string emptyTitle, string emptyDescription, IEnumerable<string[]>? rows = null, string? targetPage = null)
        {
            RoundedPanel panel = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(16, 12, 16, 14),
                Radius = 10
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.White
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel sectionHeader = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            sectionHeader.Controls.Add(new Label
            {
                Text = title,
                Font = FontOf(9.5f, FontStyle.Bold),
                ForeColor = navy,
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            });
            Label openLink = new()
            {
                Text = link,
                Font = FontOf(8.5f, FontStyle.Bold),
                ForeColor = primary,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = targetPage is null ? Cursors.Default : Cursors.Hand
            };
            if (targetPage is not null)
                openLink.Click += (_, _) => ShowPage(targetPage);
            sectionHeader.Controls.Add(openLink);
            layout.Controls.Add(sectionHeader, 0, 0);

            TableLayoutPanel tableArea = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.White
            };
            tableArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tableArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            DataGridView grid = CreateGrid(columns);
            grid.Dock = DockStyle.Fill;
            string[][] dataRows = rows?.ToArray() ?? [];
            foreach (string[] row in dataRows)
                grid.Rows.Add(row.Cast<object>().ToArray());
            grid.ColumnHeadersVisible = dataRows.Length > 0;
            Label emptyState = CreateGridEmptyState(emptyTitle, emptyDescription);
            tableArea.Controls.Add(grid, 0, 0);
            tableArea.Controls.Add(emptyState);
            emptyState.Visible = dataRows.Length == 0;
            if (dataRows.Length == 0)
                emptyState.BringToFront();
            layout.Controls.Add(tableArea, 0, 1);
            panel.Controls.Add(layout);
            return panel;
        }

        private DataGridView CreateGrid(string[] columns)
        {
            DataGridView grid = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true, AutoGenerateColumns = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, EnableHeadersVisualStyles = false, ColumnHeadersHeight = 34, RowTemplate = { Height = 36 } };
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(247, 249, 253), ForeColor = Color.FromArgb(105, 121, 145), Font = FontOf(8, FontStyle.Bold), SelectionBackColor = Color.FromArgb(247, 249, 253), Alignment = DataGridViewContentAlignment.MiddleLeft };
            grid.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, ForeColor = navy, Font = FontOf(9), SelectionBackColor = Color.FromArgb(235, 243, 255), SelectionForeColor = navy, Padding = new Padding(6, 0, 6, 0) };
            foreach (string column in columns) grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = column, Name = column, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            return grid;
        }

        private Label CreateGridEmptyState(string title, string description)
        {
            return new Label
            {
                Text = "◌\r\n" + title + "\r\n" + description,
                Font = FontOf(9.5f),
                ForeColor = Color.FromArgb(143, 153, 170),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(251, 249, 252),
                Margin = new Padding(0, 4, 0, 0)
            };
        }

        private void ShowEmptyPage(string page)
        {
            TableLayoutPanel empty = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, BackColor = background, Padding = new Padding(12) };
            empty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            empty.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            empty.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            empty.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            empty.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            empty.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            empty.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            empty.Controls.Add(new Label { Text = page == "Cảnh báo" ? "⚠" : "✦", Font = FontOf(38, FontStyle.Bold), ForeColor = primary, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomCenter }, 0, 1);
            empty.Controls.Add(new Label { Text = "KHU VỰC " + page.ToUpper(), Font = FontOf(17, FontStyle.Bold), ForeColor = navy, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 2);
            empty.Controls.Add(new Label { Text = "Tính năng đang sẵn sàng để bạn bắt đầu quản lý dữ liệu.", Font = FontOf(10), ForeColor = Color.FromArgb(119, 133, 157), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 3);
            Button action = new Button { Text = page == "Cảnh báo" ? "Xem hướng dẫn" : "＋  Bắt đầu ngay", Font = FontOf(10, FontStyle.Bold), BackColor = primary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Size = new Size(150, 42), Anchor = AnchorStyles.None, Cursor = Cursors.Hand };
            action.FlatAppearance.BorderSize = 0;
            empty.Controls.Add(action, 0, 4);
            content.Controls.Add(empty);
        }
    }

    internal sealed class RoundedPanel : Panel
    {
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 10;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using GraphicsPath path = CreatePath(ClientRectangle, Radius);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using SolidBrush brush = new(BackColor);
            e.Graphics.FillPath(brush, path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = CreatePath(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
            using Pen pen = new(Color.FromArgb(232, 236, 243));
            e.Graphics.DrawPath(pen, path);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            using GraphicsPath path = CreatePath(ClientRectangle, Radius);
            Region = new Region(path);
        }

        private static GraphicsPath CreatePath(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            GraphicsPath path = new GraphicsPath();
            if (diameter <= 0) return path;
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
    }
}
}
