using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlHeader = null!;
    private Label lblCurrentUser = null!;
    internal Button btnLogout = null!;
    private TableLayoutPanel tlpRoot = null!;
    private TableLayoutPanel tlpKpis = null!;
    internal Label lblKpiTotalProducts = null!;
    internal Label lblKpiTotalUnits = null!;
    internal Label lblKpiLowStock = null!;
    internal Label lblKpiExpiring = null!;
    private Panel pnlToolbarCard = null!;
    private TableLayoutPanel tlpToolbar = null!;
    private Label lblSearch = null!;
    internal TextBox txtSearch = null!;
    private Label lblSearchBy = null!;
    internal ComboBox cmbSearchColumn = null!;
    internal Button btnRefresh = null!;
    internal Button btnAddProduct = null!;
    internal Button btnEditProduct = null!;
    internal Button btnInsights = null!;
    private Panel pnlGridCard = null!;
    private Label lblGridHeader = null!;
    internal DataGridView dgvProducts = null!;
    private StatusStrip statusStrip = null!;
    internal ToolStripStatusLabel lblStatus = null!;
    internal ToolStripStatusLabel lblRecordCount = null!;
    private ToolStripStatusLabel lblCredits = null!;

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

        // عناصر المستخدم وزر تسجيل الخروج داخل الترويسة (ضمن حاوية مخصصة دون تداخل)
        var tlpHeaderSide = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            RightToLeft = RightToLeft.Yes
        };
        tlpHeaderSide.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
        tlpHeaderSide.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));

        this.lblCurrentUser = new Label
        {
            Text = "المستخدم: مدير النظام",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = Color.FromArgb(226, 232, 240),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 0, 8, 0),
            RightToLeft = RightToLeft.Yes
        };
        this.btnLogout = new Button
        {
            Text = "تسجيل الخروج",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 8, 4, 8),
            TabIndex = 7
        };
        tlpHeaderSide.Controls.Add(this.lblCurrentUser, 0, 0);
        tlpHeaderSide.Controls.Add(this.btnLogout, 1, 0);

        // الترويسة العلوية
        this.pnlHeader = ThemeHelper.CreateHeaderBanner(
            "نظام إدارة المخزن – جامعة الأقصى",
            "قسم نظم المعلومات الإدارية | البرمجة المرئية – مشروع ثنائي",
            height: 78,
            sideContent: tlpHeaderSide,
            sideWidth: 350);

        // الشبكة الرئيسية لتنظيم البطاقات بدون تداخل
        this.tlpRoot = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(14, 12, 14, 10),
            RightToLeft = RightToLeft.Yes
        };
        this.tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));  // KPI strip
        this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 80f));  // Toolbar
        this.tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));  // DataGridView

        // شريط المؤشرات الرقمية (4 بطاقات)
        this.tlpKpis = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 10),
            RightToLeft = RightToLeft.Yes
        };
        this.tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        this.tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        this.tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        this.tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        var cardTotalProducts = ThemeHelper.CreateKpiCard("إجمالي الأصناف", "0", ThemeHelper.PrimaryDark, out this.lblKpiTotalProducts);
        var cardTotalUnits = ThemeHelper.CreateKpiCard("إجمالي الوحدات بالمخزن", "0", ThemeHelper.AccentGreen, out this.lblKpiTotalUnits);
        var cardLowStock = ThemeHelper.CreateKpiCard("أصناف منخفضة المخزون", "0", ThemeHelper.WarningAmber, out this.lblKpiLowStock);
        var cardExpiring = ThemeHelper.CreateKpiCard("منتهية / قريبة الانتهاء", "0", ThemeHelper.DangerRed, out this.lblKpiExpiring);

        this.tlpKpis.Controls.Add(cardTotalProducts, 0, 0);
        this.tlpKpis.Controls.Add(cardTotalUnits, 1, 0);
        this.tlpKpis.Controls.Add(cardLowStock, 2, 0);
        this.tlpKpis.Controls.Add(cardExpiring, 3, 0);

        // شريط البحث والإجراءات
        this.pnlToolbarCard = ThemeHelper.CreateCardPanel(new Padding(12, 10, 12, 10));
        this.pnlToolbarCard.Dock = DockStyle.Fill;
        this.pnlToolbarCard.Margin = new Padding(6, 0, 6, 10);

        this.tlpToolbar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 8,
            RowCount = 1,
            RightToLeft = RightToLeft.Yes
        };
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48f));   // Search label
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));    // Search box
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86f));   // Filter label
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));    // ComboBox
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94f));   // Refresh
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168f));  // Add (Ctrl+N)
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126f));  // Edit
        this.tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 164f));  // Smart Insights

        this.lblSearch = new Label
        {
            Text = "بحث:",
            Font = ThemeHelper.BodyBoldFont,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };
        this.txtSearch = new TextBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8, 10, 4, 10),
            PlaceholderText = "اكتب للبحث الفوري في الأصناف...",
            TabIndex = 0
        };
        this.lblSearchBy = new Label
        {
            Text = "البحث حسب:",
            Font = ThemeHelper.BodyBoldFont,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };
        this.cmbSearchColumn = new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(10, 10, 4, 10),
            TabIndex = 1
        };
        this.btnRefresh = new Button
        {
            Text = "تحديث",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 5, 4, 5),
            TabIndex = 2
        };
        this.btnAddProduct = new Button
        {
            Text = "إضافة صنف (Ctrl+N)",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 5, 4, 5),
            TabIndex = 3
        };
        this.btnEditProduct = new Button
        {
            Text = "تعديل المحدد",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 5, 4, 5),
            TabIndex = 4
        };
        this.btnInsights = new Button
        {
            Text = "التحليلات والتنبيهات",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 5, 4, 5),
            TabIndex = 5
        };

        this.tlpToolbar.Controls.Add(this.lblSearch, 0, 0);
        this.tlpToolbar.Controls.Add(this.txtSearch, 1, 0);
        this.tlpToolbar.Controls.Add(this.lblSearchBy, 2, 0);
        this.tlpToolbar.Controls.Add(this.cmbSearchColumn, 3, 0);
        this.tlpToolbar.Controls.Add(this.btnRefresh, 4, 0);
        this.tlpToolbar.Controls.Add(this.btnAddProduct, 5, 0);
        this.tlpToolbar.Controls.Add(this.btnEditProduct, 6, 0);
        this.tlpToolbar.Controls.Add(this.btnInsights, 7, 0);
        this.pnlToolbarCard.Controls.Add(this.tlpToolbar);

        // بطاقة جدول الأصناف
        this.pnlGridCard = ThemeHelper.CreateCardPanel(new Padding(12, 10, 12, 12));
        this.pnlGridCard.Dock = DockStyle.Fill;
        this.pnlGridCard.Margin = new Padding(6, 0, 6, 0);

        this.lblGridHeader = new Label
        {
            Text = "قائمة الأصناف في المخزن   (انقر نقراً مزدوجاً على أي صف لفتح شاشة التعديل والحذف)",
            Font = ThemeHelper.SectionFont,
            ForeColor = ThemeHelper.PrimaryDark,
            Dock = DockStyle.Top,
            Height = 32,
            TextAlign = ContentAlignment.MiddleRight,
            RightToLeft = RightToLeft.Yes
        };

        this.dgvProducts = new DataGridView
        {
            Dock = DockStyle.Fill,
            TabIndex = 6
        };

        this.pnlGridCard.Controls.Add(this.dgvProducts);
        this.pnlGridCard.Controls.Add(this.lblGridHeader);

        this.tlpRoot.Controls.Add(this.tlpKpis, 0, 0);
        this.tlpRoot.Controls.Add(this.pnlToolbarCard, 0, 1);
        this.tlpRoot.Controls.Add(this.pnlGridCard, 0, 2);

        // شريط الحالة السفلي
        this.statusStrip = new StatusStrip
        {
            BackColor = Color.White,
            RightToLeft = RightToLeft.Yes,
            SizingGrip = false
        };
        this.lblStatus = new ToolStripStatusLabel
        {
            Text = "جاهز  |  اختصار إضافة صنف: Ctrl + N",
            ForeColor = ThemeHelper.TextPrimary,
            Spring = true,
            TextAlign = ContentAlignment.MiddleRight
        };
        this.lblRecordCount = new ToolStripStatusLabel
        {
            Text = "عدد الأصناف: 0",
            ForeColor = ThemeHelper.AccentGreen,
            Font = ThemeHelper.BodyBoldFont,
            BorderSides = ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Left,
            Padding = new Padding(12, 0, 12, 0)
        };
        this.lblCredits = new ToolStripStatusLabel
        {
            Text = "محمد مجدي الديراوي  |  عماد عماد السيد",
            ForeColor = ThemeHelper.TextMuted,
            Padding = new Padding(12, 0, 8, 0)
        };
        this.statusStrip.Items.AddRange(new ToolStripItem[]
        {
            this.lblStatus,
            this.lblRecordCount,
            this.lblCredits
        });

        // إعدادات النافذة
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1200, 720);
        this.MinimumSize = new Size(1020, 600);
        this.KeyPreview = true;
        this.Controls.Add(this.tlpRoot);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.statusStrip);
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
