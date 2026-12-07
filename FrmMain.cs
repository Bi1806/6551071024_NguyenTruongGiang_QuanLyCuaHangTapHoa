
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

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
        private readonly Button[] navigationButtons = new Button[6];

        public FrmMain()
        {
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

            string[] menus = { "⌂   Trang chủ", "▦   Hàng hóa", "⇩   Nhập hàng", "▣   Bán lẻ", "▤   Tồn kho", "⚠   Cảnh báo" };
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
            search.Left = header.Width - 550;
            header.Resize += (_, _) => search.Left = header.ClientSize.Width - 550;
            header.Controls.Add(search);
            Button notification = new Button { Text = "♧", Font = FontOf(16), FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(97, 112, 137), Size = new Size(38, 35), Location = new Point(header.Width - 285, 17), Anchor = AnchorStyles.Top | AnchorStyles.Right, Cursor = Cursors.Hand };
            notification.FlatAppearance.BorderSize = 0;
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
            if (page == "Trang chủ") ShowDashboard();
            else ShowEmptyPage(page);
        }

        private void ShowDashboard()
        {
            TableLayoutPanel dashboard = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty, Padding = Padding.Empty };
            dashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 128));
            dashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 218));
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
            cards.Controls.Add(CreateCard("TỔNG SẢN PHẨM", "—", "Chưa có dữ liệu kho", primary, "▣", Color.FromArgb(245, 240, 250)), 0, 0);
            cards.Controls.Add(CreateCard("GIÁ TRỊ TỒN KHO", "—", "Tính theo giá vốn", Color.FromArgb(67, 151, 105), "▤", Color.FromArgb(240, 248, 242)), 1, 0);
            cards.Controls.Add(CreateCard("SẮP HẾT HÀNG", "—", "Cần kiểm tra nhập hàng", Color.FromArgb(218, 145, 52), "▲", Color.FromArgb(253, 247, 237)), 2, 0);
            cards.Controls.Add(CreateCard("HẾT HÀNG", "—", "Sản phẩm tồn bằng 0", Color.FromArgb(207, 87, 91), "⊘", Color.FromArgb(252, 242, 242)), 3, 0);
            dashboard.Controls.Add(cards, 0, 1);

            TableLayoutPanel middle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 4, 0, 8), Margin = Padding.Empty };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            middle.Controls.Add(CreateQuickActionsPanel(), 0, 0);
            middle.Controls.Add(CreateAlertsPanel(), 1, 0);
            dashboard.Controls.Add(middle, 0, 2);

            TableLayoutPanel bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Padding = new Padding(0, 4, 0, 0), Margin = Padding.Empty };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            bottom.Controls.Add(CreateDataSection("HÀNG HÓA BÁN CHẠY", "Xem danh sách", new[] { "SẢN PHẨM", "MÃ", "ĐÃ BÁN" }, "Chưa có dữ liệu bán hàng", "Sản phẩm bán chạy sẽ hiển thị tại đây."), 0, 0);
            bottom.Controls.Add(CreateDataSection("HOẠT ĐỘNG GẦN ĐÂY", "Xem tất cả", new[] { "GIAO DỊCH", "THỜI GIAN", "TRẠNG THÁI" }, "Chưa có giao dịch", "Phiếu nhập và đơn bán gần nhất sẽ hiển thị tại đây."), 1, 0);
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
            RoundedPanel panel = CreateDashboardPanel();
            TableLayoutPanel layout = CreatePanelLayout(4);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            for (int i = 0; i < 3; i++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333f));
            layout.Controls.Add(CreatePanelHeading("CẢNH BÁO & CÔNG VIỆC", "Các mục cần theo dõi", "♧"), 0, 0);
            layout.Controls.Add(CreateAlertRow("Hàng sắp hết", "Chưa có dữ liệu tồn kho", "!", Color.FromArgb(253, 247, 237), Color.FromArgb(211, 139, 43), "Tồn kho"), 0, 1);
            layout.Controls.Add(CreateAlertRow("Hàng đã hết", "Chưa có dữ liệu tồn kho", "●", Color.FromArgb(252, 242, 242), Color.FromArgb(202, 83, 87), "Cảnh báo"), 0, 2);
            layout.Controls.Add(CreateAlertRow("Phiếu chờ xử lý", "Chưa có dữ liệu phiếu nhập", "◷", Color.FromArgb(242, 246, 252), Color.FromArgb(89, 125, 177), "Nhập hàng"), 0, 3);
            panel.Controls.Add(layout);
            return panel;
        }

        private RoundedPanel CreateStockHealthPanel()
        {
            RoundedPanel panel = CreateDashboardPanel();
            TableLayoutPanel layout = CreatePanelLayout(5);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            for (int i = 0; i < 3; i++) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(CreatePanelHeading("TÌNH TRẠNG KHO", "Tổng quan phân loại", "▥"), 0, 0);
            layout.Controls.Add(CreateHealthRow("Tồn kho ổn định", Color.FromArgb(74, 166, 105)), 0, 1);
            layout.Controls.Add(CreateHealthRow("Sắp hết hàng", Color.FromArgb(231, 153, 55)), 0, 2);
            layout.Controls.Add(CreateHealthRow("Đã hết hàng", Color.FromArgb(210, 87, 91)), 0, 3);
            layout.Controls.Add(new Label { Text = "Tỷ lệ sẽ hiển thị khi có dữ liệu kho.", Font = FontOf(8), ForeColor = Color.FromArgb(143, 143, 151), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft }, 0, 4);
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
            Panel row = new Panel { Dock = DockStyle.Fill, BackColor = tint, Margin = new Padding(0, 2, 0, 4), Padding = new Padding(8, 4, 6, 4) };
            TableLayoutPanel rowLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty, BackColor = tint };
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
            rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            rowLayout.Controls.Add(new Label { Text = icon, Font = FontOf(12, FontStyle.Bold), ForeColor = accent, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 0);
            TableLayoutPanel descriptionLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty, Padding = Padding.Empty, BackColor = tint };
            descriptionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            descriptionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            descriptionLayout.Controls.Add(new Label { Text = title, Font = FontOf(8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(55, 51, 60), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft, AutoEllipsis = true }, 0, 0);
            descriptionLayout.Controls.Add(new Label { Text = description, Font = FontOf(7.5f), ForeColor = Color.FromArgb(111, 109, 116), Dock = DockStyle.Fill, TextAlign = ContentAlignment.TopLeft, AutoEllipsis = true }, 0, 1);
            rowLayout.Controls.Add(descriptionLayout, 1, 0);
            Button open = new Button { Text = "Mở", Font = FontOf(8, FontStyle.Bold), ForeColor = navy, FlatStyle = FlatStyle.Flat, Dock = DockStyle.Fill, Cursor = Cursors.Hand, Margin = new Padding(2) };
            open.FlatAppearance.BorderSize = 0;
            open.Click += (_, _) => ShowPage(page);
            rowLayout.Controls.Add(open, 2, 0);
            row.Controls.Add(rowLayout);
            return row;
        }

        private Panel CreateHealthRow(string title, Color accent)
        {
            Panel row = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 0, 1) };
            row.Controls.Add(new Label { Text = "●  " + title, Font = FontOf(8), ForeColor = Color.FromArgb(70, 67, 75), Location = new Point(0, 3), AutoSize = true });
            Label value = new Label { Text = "—", Font = FontOf(8, FontStyle.Bold), ForeColor = accent, AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(row.Width - 24, 3) };
            row.Controls.Add(value);
            Panel track = new Panel { BackColor = Color.FromArgb(235, 234, 237), Location = new Point(0, 25), Size = new Size(100, 6), Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top };
            row.Controls.Add(track);
            row.Resize += (_, _) => track.Width = Math.Max(0, row.ClientSize.Width);
            row.Resize += (_, _) => value.Left = Math.Max(0, row.ClientSize.Width - value.Width);
            return row;
        }

        private RoundedPanel CreateDataSection(string title, string link, string[] columns, string emptyTitle, string emptyDescription)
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
            sectionHeader.Controls.Add(new Label
            {
                Text = link,
                Font = FontOf(8.5f, FontStyle.Bold),
                ForeColor = primary,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            });
            layout.Controls.Add(sectionHeader, 0, 0);

            TableLayoutPanel tableArea = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.White
            };
            tableArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tableArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            tableArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            DataGridView grid = CreateGrid(columns);
            grid.Dock = DockStyle.Fill;
            tableArea.Controls.Add(grid, 0, 0);
            tableArea.Controls.Add(CreateGridEmptyState(emptyTitle, emptyDescription), 0, 1);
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
