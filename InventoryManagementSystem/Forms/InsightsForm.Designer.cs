using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

partial class InsightsForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlHeader = null!;
    internal TabControl tabInsights = null!;

    // Tab 1: Low Stock (Student 1)
    private TabPage tabLowStock = null!;
    internal CheckBox chkUseCustomThreshold = null!;
    internal NumericUpDown nudLowStockThreshold = null!;
    internal Button btnLowStockApply = null!;
    internal Label lblLowStockSummary = null!;
    internal DataGridView dgvLowStock = null!;

    // Tab 2: Analytics (Student 1)
    private TabPage tabAnalytics = null!;
    internal Label lblAnaProducts = null!;
    internal Label lblAnaUnits = null!;
    internal Label lblAnaCategories = null!;
    internal Label lblAnaCost = null!;
    internal Label lblAnaSell = null!;
    internal Label lblAnaProfit = null!;
    internal DataGridView dgvCategories = null!;
    internal SimpleBarChart barChartCategories = null!;

    // Tab 3: Reorder Suggestions (Student 2)
    private TabPage tabReorder = null!;
    internal NumericUpDown nudSafetyFactor = null!;
    internal CheckBox chkReorderLowOnly = null!;
    internal Button btnReorderApply = null!;
    internal Label lblReorderSummary = null!;
    internal DataGridView dgvReorder = null!;

    // Tab 4: Expiration Alerts (Student 2)
    private TabPage tabExpiry = null!;
    internal NumericUpDown nudWarningDays = null!;
    internal CheckBox chkShowExpired = null!;
    internal CheckBox chkShowSoon = null!;
    internal Button btnExpiryApply = null!;
    internal Label lblExpirySummary = null!;
    internal DataGridView dgvExpiry = null!;

    // Footer
    private Panel pnlFooter = null!;
    private Label lblNote = null!;
    internal Button btnRefreshAll = null!;
    internal Button btnClose = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.SuspendLayout();

        this.pnlHeader = ThemeHelper.CreateHeaderBanner(
            "التحليلات والتنبيهات الذكية – إضافات المشروع الثنائي",
            "الطالب الأول: محمد مجدي الديراوي (المخزون المنخفض والتحليلات)  |  الطالب الثاني: عماد عماد السيد (إعادة الطلب والصلاحية)",
            height: 76);

        this.tabInsights = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = ThemeHelper.BodyBoldFont,
            RightToLeft = RightToLeft.Yes,
            RightToLeftLayout = true,
            Padding = new Point(14, 7)
        };

        BuildLowStockTab();
        BuildAnalyticsTab();
        BuildReorderTab();
        BuildExpiryTab();

        this.tabInsights.TabPages.AddRange(new[]
        {
            this.tabLowStock,
            this.tabAnalytics,
            this.tabReorder,
            this.tabExpiry
        });

        var tabHost = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 10, 12, 6),
            BackColor = ThemeHelper.BgCanvas
        };
        tabHost.Controls.Add(this.tabInsights);

        // الشريط السفلي
        this.pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 10),
            RightToLeft = RightToLeft.Yes
        };
        this.pnlFooter.Paint += (s, e) =>
        {
            using var pen = new Pen(ThemeHelper.BorderLight, 1);
            e.Graphics.DrawLine(pen, 0, 0, this.pnlFooter.ClientSize.Width, 0);
        };

        var tlpFooter = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            RightToLeft = RightToLeft.Yes
        };
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140f));
        tlpFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110f));

        this.lblNote = new Label
        {
            Text = "تقنية التنفيذ: قواعد برمجية وحسابية واستعلامات Access عبر DatabaseHelper (لا يستخدم التطبيق API ذكاء اصطناعي خارجياً).",
            Font = ThemeHelper.SmallFont,
            ForeColor = ThemeHelper.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };
        this.btnRefreshAll = new Button
        {
            Text = "تحديث الكل",
            Dock = DockStyle.Fill,
            Margin = new Padding(6, 0, 6, 0),
            TabIndex = 1
        };
        this.btnClose = new Button
        {
            Text = "إغلاق",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 6, 0),
            TabIndex = 2
        };

        tlpFooter.Controls.Add(this.lblNote, 0, 0);
        tlpFooter.Controls.Add(this.btnRefreshAll, 1, 0);
        tlpFooter.Controls.Add(this.btnClose, 2, 0);
        this.pnlFooter.Controls.Add(tlpFooter);

        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1160, 720);
        this.MinimumSize = new Size(980, 600);
        this.Controls.Add(tabHost);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlFooter);
        this.Name = "InsightsForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.ResumeLayout(false);
    }

    private void BuildLowStockTab()
    {
        this.tabLowStock = new TabPage("1. المخزون المنخفض (محمد الديراوي)")
        {
            BackColor = ThemeHelper.BgCanvas,
            Padding = new Padding(10),
            RightToLeft = RightToLeft.Yes
        };

        var tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            RightToLeft = RightToLeft.Yes
        };
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var pnlControls = ThemeHelper.CreateCardPanel(new Padding(12, 8, 12, 8));
        pnlControls.Dock = DockStyle.Fill;
        pnlControls.Margin = new Padding(0, 0, 0, 6);

        var flp = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            RightToLeft = RightToLeft.Yes
        };
        var lblOwner = new Label
        {
            Text = "الإضافة (1) – المسؤول: الطالب الأول (محمد مجدي الديراوي)   |",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.PrimaryDark,
            AutoSize = true,
            Margin = new Padding(0, 7, 14, 0)
        };
        this.chkUseCustomThreshold = new CheckBox
        {
            Text = "استخدام حد أدنى موحّد:",
            AutoSize = true,
            Font = ThemeHelper.BodyFont,
            Margin = new Padding(0, 6, 6, 0)
        };
        this.nudLowStockThreshold = new NumericUpDown
        {
            Width = 72,
            Minimum = 0,
            Maximum = 10000,
            Value = 10,
            Enabled = false,
            Margin = new Padding(0, 4, 10, 0)
        };
        this.btnLowStockApply = new Button
        {
            Text = "تطبيق الفحص",
            Size = new Size(118, 32),
            Margin = new Padding(0, 0, 0, 0)
        };
        flp.Controls.AddRange(new Control[] { lblOwner, this.chkUseCustomThreshold, this.nudLowStockThreshold, this.btnLowStockApply });
        pnlControls.Controls.Add(flp);

        this.lblLowStockSummary = new Label
        {
            Text = "جارٍ التحليل...",
            Font = ThemeHelper.BodyBoldFont,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(4, 0, 4, 0)
        };

        var pnlGrid = ThemeHelper.CreateCardPanel(new Padding(10));
        pnlGrid.Dock = DockStyle.Fill;
        this.dgvLowStock = new DataGridView { Dock = DockStyle.Fill };
        pnlGrid.Controls.Add(this.dgvLowStock);

        tlp.Controls.Add(pnlControls, 0, 0);
        tlp.Controls.Add(this.lblLowStockSummary, 0, 1);
        tlp.Controls.Add(pnlGrid, 0, 2);
        this.tabLowStock.Controls.Add(tlp);
    }

    private void BuildAnalyticsTab()
    {
        this.tabAnalytics = new TabPage("2. تحليلات المخزون (محمد الديراوي)")
        {
            BackColor = ThemeHelper.BgCanvas,
            Padding = new Padding(10),
            RightToLeft = RightToLeft.Yes
        };

        var tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            RightToLeft = RightToLeft.Yes
        };
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 100f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var tlpKpis = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 6,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10),
            RightToLeft = RightToLeft.Yes
        };
        for (int i = 0; i < 6; i++)
        {
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666f));
        }

        tlpKpis.Controls.Add(ThemeHelper.CreateKpiCard("عدد الأصناف", "0", ThemeHelper.PrimaryDark, out this.lblAnaProducts), 0, 0);
        tlpKpis.Controls.Add(ThemeHelper.CreateKpiCard("إجمالي الوحدات", "0", ThemeHelper.AccentGreen, out this.lblAnaUnits), 1, 0);
        tlpKpis.Controls.Add(ThemeHelper.CreateKpiCard("عدد التصنيفات", "0", ThemeHelper.InfoBlue, out this.lblAnaCategories), 2, 0);
        tlpKpis.Controls.Add(ThemeHelper.CreateKpiCard("قيمة الشراء", "0.00", ThemeHelper.PrimaryDark, out this.lblAnaCost), 3, 0);
        tlpKpis.Controls.Add(ThemeHelper.CreateKpiCard("قيمة البيع", "0.00", ThemeHelper.AccentGreen, out this.lblAnaSell), 4, 0);
        tlpKpis.Controls.Add(ThemeHelper.CreateKpiCard("الربح المتوقع", "0.00", ThemeHelper.WarningAmber, out this.lblAnaProfit), 5, 0);

        var tlpBody = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            RightToLeft = RightToLeft.Yes
        };
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53f));
        tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47f));

        var pnlTableCard = ThemeHelper.CreateCardPanel(new Padding(10));
        pnlTableCard.Dock = DockStyle.Fill;
        pnlTableCard.Margin = new Padding(6, 0, 4, 0);
        var lblCatTitle = new Label
        {
            Text = "تحليل المخزون حسب التصنيف (محمد مجدي الديراوي)",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.PrimaryDark,
            Dock = DockStyle.Top,
            Height = 28,
            TextAlign = ContentAlignment.MiddleRight
        };
        this.dgvCategories = new DataGridView { Dock = DockStyle.Fill };
        pnlTableCard.Controls.Add(this.dgvCategories);
        pnlTableCard.Controls.Add(lblCatTitle);

        var pnlChartCard = ThemeHelper.CreateCardPanel(new Padding(10));
        pnlChartCard.Dock = DockStyle.Fill;
        pnlChartCard.Margin = new Padding(4, 0, 6, 0);
        this.barChartCategories = new SimpleBarChart { Dock = DockStyle.Fill };
        pnlChartCard.Controls.Add(this.barChartCategories);

        tlpBody.Controls.Add(pnlTableCard, 0, 0);
        tlpBody.Controls.Add(pnlChartCard, 1, 0);

        tlp.Controls.Add(tlpKpis, 0, 0);
        tlp.Controls.Add(tlpBody, 0, 1);
        this.tabAnalytics.Controls.Add(tlp);
    }

    private void BuildReorderTab()
    {
        this.tabReorder = new TabPage("3. اقتراحات إعادة الطلب (عماد السيد)")
        {
            BackColor = ThemeHelper.BgCanvas,
            Padding = new Padding(10),
            RightToLeft = RightToLeft.Yes
        };

        var tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            RightToLeft = RightToLeft.Yes
        };
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var pnlControls = ThemeHelper.CreateCardPanel(new Padding(12, 8, 12, 8));
        pnlControls.Dock = DockStyle.Fill;
        pnlControls.Margin = new Padding(0, 0, 0, 6);

        var flp = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            RightToLeft = RightToLeft.Yes
        };
        var lblOwner = new Label
        {
            Text = "الإضافة (3) – المسؤول: الطالب الثاني (عماد عماد السيد)   |",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.PrimaryDark,
            AutoSize = true,
            Margin = new Padding(0, 7, 14, 0)
        };
        var lblFactor = new Label
        {
            Text = "معامل الأمان (× الحد الأدنى):",
            Font = ThemeHelper.BodyFont,
            AutoSize = true,
            Margin = new Padding(0, 7, 6, 0)
        };
        this.nudSafetyFactor = new NumericUpDown
        {
            Width = 68,
            DecimalPlaces = 1,
            Increment = 0.5m,
            Minimum = 1.0m,
            Maximum = 5.0m,
            Value = 2.0m,
            Margin = new Padding(0, 4, 12, 0)
        };
        this.chkReorderLowOnly = new CheckBox
        {
            Text = "الأصناف المنخفضة فقط",
            AutoSize = true,
            Checked = true,
            Font = ThemeHelper.BodyFont,
            Margin = new Padding(0, 6, 12, 0)
        };
        this.btnReorderApply = new Button
        {
            Text = "إعادة الحساب",
            Size = new Size(122, 32),
            Margin = new Padding(0, 0, 0, 0)
        };
        flp.Controls.AddRange(new Control[] { lblOwner, lblFactor, this.nudSafetyFactor, this.chkReorderLowOnly, this.btnReorderApply });
        pnlControls.Controls.Add(flp);

        this.lblReorderSummary = new Label
        {
            Text = "جارٍ الحساب...",
            Font = ThemeHelper.BodyBoldFont,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(4, 0, 4, 0)
        };

        var pnlGrid = ThemeHelper.CreateCardPanel(new Padding(10));
        pnlGrid.Dock = DockStyle.Fill;
        this.dgvReorder = new DataGridView { Dock = DockStyle.Fill };
        pnlGrid.Controls.Add(this.dgvReorder);

        tlp.Controls.Add(pnlControls, 0, 0);
        tlp.Controls.Add(this.lblReorderSummary, 0, 1);
        tlp.Controls.Add(pnlGrid, 0, 2);
        this.tabReorder.Controls.Add(tlp);
    }

    private void BuildExpiryTab()
    {
        this.tabExpiry = new TabPage("4. تنبيهات الصلاحية (عماد السيد)")
        {
            BackColor = ThemeHelper.BgCanvas,
            Padding = new Padding(10),
            RightToLeft = RightToLeft.Yes
        };

        var tlp = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            RightToLeft = RightToLeft.Yes
        };
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
        tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var pnlControls = ThemeHelper.CreateCardPanel(new Padding(12, 8, 12, 8));
        pnlControls.Dock = DockStyle.Fill;
        pnlControls.Margin = new Padding(0, 0, 0, 6);

        var flp = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            RightToLeft = RightToLeft.Yes
        };
        var lblOwner = new Label
        {
            Text = "الإضافة (4) – المسؤول: الطالب الثاني (عماد عماد السيد)   |",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.PrimaryDark,
            AutoSize = true,
            Margin = new Padding(0, 7, 14, 0)
        };
        var lblDays = new Label
        {
            Text = "التنبيه قبل (أيام):",
            Font = ThemeHelper.BodyFont,
            AutoSize = true,
            Margin = new Padding(0, 7, 6, 0)
        };
        this.nudWarningDays = new NumericUpDown
        {
            Width = 68,
            Minimum = 1,
            Maximum = 365,
            Value = 30,
            Margin = new Padding(0, 4, 12, 0)
        };
        this.chkShowExpired = new CheckBox
        {
            Text = "المنتهية",
            AutoSize = true,
            Checked = true,
            Font = ThemeHelper.BodyFont,
            Margin = new Padding(0, 6, 10, 0)
        };
        this.chkShowSoon = new CheckBox
        {
            Text = "القريبة من الانتهاء",
            AutoSize = true,
            Checked = true,
            Font = ThemeHelper.BodyFont,
            Margin = new Padding(0, 6, 12, 0)
        };
        this.btnExpiryApply = new Button
        {
            Text = "تحديث التنبيهات",
            Size = new Size(126, 32),
            Margin = new Padding(0, 0, 0, 0)
        };
        flp.Controls.AddRange(new Control[] { lblOwner, lblDays, this.nudWarningDays, this.chkShowExpired, this.chkShowSoon, this.btnExpiryApply });
        pnlControls.Controls.Add(flp);

        this.lblExpirySummary = new Label
        {
            Text = "جارٍ الفحص...",
            Font = ThemeHelper.BodyBoldFont,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(4, 0, 4, 0)
        };

        var pnlGrid = ThemeHelper.CreateCardPanel(new Padding(10));
        pnlGrid.Dock = DockStyle.Fill;
        this.dgvExpiry = new DataGridView { Dock = DockStyle.Fill };
        pnlGrid.Controls.Add(this.dgvExpiry);

        tlp.Controls.Add(pnlControls, 0, 0);
        tlp.Controls.Add(this.lblExpirySummary, 0, 1);
        tlp.Controls.Add(pnlGrid, 0, 2);
        this.tabExpiry.Controls.Add(tlp);
    }

    #endregion
}
