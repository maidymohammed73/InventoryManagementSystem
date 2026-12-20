using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

partial class AddProductForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlHeader = null!;
    private Panel pnlCard = null!;
    private TableLayoutPanel tlpFields = null!;
    private Label lblProductId = null!;
    internal TextBox txtProductId = null!;
    private Label lblProductName = null!;
    internal TextBox txtProductName = null!;
    private Label lblCategory = null!;
    internal ComboBox cmbCategory = null!;
    private Label lblStatus = null!;
    internal ComboBox cmbStatus = null!;
    private Label lblQuantity = null!;
    internal NumericUpDown nudQuantity = null!;
    private Label lblMinStock = null!;
    internal NumericUpDown nudMinStock = null!;
    private Label lblPurchasePrice = null!;
    internal NumericUpDown nudPurchasePrice = null!;
    private Label lblSellingPrice = null!;
    internal NumericUpDown nudSellingPrice = null!;
    private Label lblAdditionDate = null!;
    internal DateTimePicker dtpAdditionDate = null!;
    private Label lblExpirationDate = null!;
    private FlowLayoutPanel flpExpiration = null!;
    internal CheckBox chkHasExpiration = null!;
    internal DateTimePicker dtpExpirationDate = null!;
    internal Label lblValidation = null!;
    private Panel pnlActions = null!;
    private FlowLayoutPanel flpButtons = null!;
    internal Button btnSave = null!;
    internal Button btnClear = null!;
    internal Button btnCancel = null!;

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

        // الترويسة العلوية
        this.pnlHeader = ThemeHelper.CreateHeaderBanner(
            "إضافة صنف جديد",
            "أدخل جميع بيانات الصنف المطلوبة بدقة ثم اضغط حفظ الصنف",
            height: 74);

        // البطاقة الأساسية للحقول
        this.pnlCard = ThemeHelper.CreateCardPanel(new Padding(22, 18, 22, 14));
        this.pnlCard.Location = new Point(20, 92);
        this.pnlCard.Size = new Size(600, 424);
        this.pnlCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.tlpFields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 11,
            RightToLeft = RightToLeft.Yes
        };
        this.tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        this.tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        // 5 أزواج من الصفوف (عنوان + حقل) + سطر رسالة التحقق
        for (int i = 0; i < 5; i++)
        {
            this.tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f));
            this.tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
        }
        this.tlpFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        Label MakeLabel(string text) => new()
        {
            Text = text,
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomRight,
            Padding = new Padding(6, 0, 6, 2)
        };

        // الصف 1: رقم الصنف | اسم الصنف
        this.lblProductId = MakeLabel("رقم الصنف *:");
        this.txtProductId = new TextBox
        {
            Dock = DockStyle.Top,
            Margin = new Padding(8, 3, 6, 3),
            MaxLength = 30,
            PlaceholderText = "مثال: 1017 أو PRD-017",
            TabIndex = 0
        };
        this.lblProductName = MakeLabel("اسم الصنف *:");
        this.txtProductName = new TextBox
        {
            Dock = DockStyle.Top,
            Margin = new Padding(6, 3, 8, 3),
            MaxLength = 120,
            PlaceholderText = "أدخل الاسم الكامل للصنف",
            TabIndex = 1
        };

        // الصف 2: التصنيف | حالة الصنف
        this.lblCategory = MakeLabel("التصنيف *:");
        this.cmbCategory = new ComboBox
        {
            Dock = DockStyle.Top,
            Margin = new Padding(8, 3, 6, 3),
            DropDownStyle = ComboBoxStyle.DropDown,
            TabIndex = 2
        };
        this.lblStatus = MakeLabel("حالة الصنف *:");
        this.cmbStatus = new ComboBox
        {
            Dock = DockStyle.Top,
            Margin = new Padding(6, 3, 8, 3),
            DropDownStyle = ComboBoxStyle.DropDownList,
            TabIndex = 3
        };

        // الصف 3: الكمية | الحد الأدنى للمخزون
        this.lblQuantity = MakeLabel("الكمية المتوفرة *:");
        this.nudQuantity = new NumericUpDown
        {
            Dock = DockStyle.Top,
            Margin = new Padding(8, 3, 6, 3),
            Minimum = 0,
            Maximum = 1000000,
            Value = 0,
            TabIndex = 4
        };
        this.lblMinStock = MakeLabel("الحد الأدنى للمخزون *:");
        this.nudMinStock = new NumericUpDown
        {
            Dock = DockStyle.Top,
            Margin = new Padding(6, 3, 8, 3),
            Minimum = 0,
            Maximum = 100000,
            Value = 10,
            TabIndex = 5
        };

        // الصف 4: سعر الشراء | سعر البيع
        this.lblPurchasePrice = MakeLabel("سعر الشراء *:");
        this.nudPurchasePrice = new NumericUpDown
        {
            Dock = DockStyle.Top,
            Margin = new Padding(8, 3, 6, 3),
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 1000000,
            Increment = 0.50m,
            TabIndex = 6
        };
        this.lblSellingPrice = MakeLabel("سعر البيع *:");
        this.nudSellingPrice = new NumericUpDown
        {
            Dock = DockStyle.Top,
            Margin = new Padding(6, 3, 8, 3),
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 1000000,
            Increment = 0.50m,
            TabIndex = 7
        };

        // الصف 5: تاريخ الإضافة | تاريخ الصلاحية
        this.lblAdditionDate = MakeLabel("تاريخ الإضافة *:");
        this.dtpAdditionDate = new DateTimePicker
        {
            Dock = DockStyle.Top,
            Margin = new Padding(8, 3, 6, 3),
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "yyyy-MM-dd",
            Font = ThemeHelper.BodyFont,
            Value = DateTime.Today,
            TabIndex = 8
        };

        this.lblExpirationDate = MakeLabel("تاريخ الصلاحية (اختياري):");
        this.flpExpiration = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(6, 2, 8, 0),
            RightToLeft = RightToLeft.Yes
        };
        this.chkHasExpiration = new CheckBox
        {
            Text = "له صلاحية",
            AutoSize = true,
            Checked = true,
            Font = ThemeHelper.SmallFont,
            Margin = new Padding(0, 6, 8, 0),
            TabIndex = 9
        };
        this.chkHasExpiration.CheckedChanged += chkHasExpiration_CheckedChanged;
        this.dtpExpirationDate = new DateTimePicker
        {
            Width = 178,
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "yyyy-MM-dd",
            Font = ThemeHelper.BodyFont,
            Value = DateTime.Today.AddMonths(6),
            Margin = new Padding(0, 3, 0, 0),
            TabIndex = 10
        };
        this.flpExpiration.Controls.Add(this.chkHasExpiration);
        this.flpExpiration.Controls.Add(this.dtpExpirationDate);

        // رسالة التحقق / التنبيه
        this.lblValidation = new Label
        {
            Text = "* الحقول التي تحمل نجمة إلزامية. إذا كان الصنف غير قابل للتلف ألغِ خيار (له صلاحية).",
            Font = ThemeHelper.SmallFont,
            ForeColor = ThemeHelper.TextMuted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Padding = new Padding(6, 4, 6, 0)
        };

        // إضافة العناصر إلى الشبكة
        this.tlpFields.Controls.Add(this.lblProductId, 0, 0);
        this.tlpFields.Controls.Add(this.lblProductName, 1, 0);
        this.tlpFields.Controls.Add(this.txtProductId, 0, 1);
        this.tlpFields.Controls.Add(this.txtProductName, 1, 1);

        this.tlpFields.Controls.Add(this.lblCategory, 0, 2);
        this.tlpFields.Controls.Add(this.lblStatus, 1, 2);
        this.tlpFields.Controls.Add(this.cmbCategory, 0, 3);
        this.tlpFields.Controls.Add(this.cmbStatus, 1, 3);

        this.tlpFields.Controls.Add(this.lblQuantity, 0, 4);
        this.tlpFields.Controls.Add(this.lblMinStock, 1, 4);
        this.tlpFields.Controls.Add(this.nudQuantity, 0, 5);
        this.tlpFields.Controls.Add(this.nudMinStock, 1, 5);

        this.tlpFields.Controls.Add(this.lblPurchasePrice, 0, 6);
        this.tlpFields.Controls.Add(this.lblSellingPrice, 1, 6);
        this.tlpFields.Controls.Add(this.nudPurchasePrice, 0, 7);
        this.tlpFields.Controls.Add(this.nudSellingPrice, 1, 7);

        this.tlpFields.Controls.Add(this.lblAdditionDate, 0, 8);
        this.tlpFields.Controls.Add(this.lblExpirationDate, 1, 8);
        this.tlpFields.Controls.Add(this.dtpAdditionDate, 0, 9);
        this.tlpFields.Controls.Add(this.flpExpiration, 1, 9);

        this.tlpFields.Controls.Add(this.lblValidation, 0, 10);
        this.tlpFields.SetColumnSpan(this.lblValidation, 2);

        this.pnlCard.Controls.Add(this.tlpFields);

        // شريط الأزرار السفلي
        this.pnlActions = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            BackColor = Color.White,
            Padding = new Padding(20, 12, 20, 12),
            RightToLeft = RightToLeft.Yes
        };
        this.pnlActions.Paint += (s, e) =>
        {
            using var pen = new Pen(ThemeHelper.BorderLight, 1);
            e.Graphics.DrawLine(pen, 0, 0, this.pnlActions.ClientSize.Width, 0);
        };

        this.flpButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            RightToLeft = RightToLeft.Yes
        };

        this.btnSave = new Button
        {
            Text = "حفظ الصنف",
            Size = new Size(140, 38),
            Margin = new Padding(0, 0, 8, 0),
            TabIndex = 11
        };
        this.btnClear = new Button
        {
            Text = "تفريغ الحقول",
            Size = new Size(126, 38),
            Margin = new Padding(0, 0, 8, 0),
            TabIndex = 12
        };
        this.btnCancel = new Button
        {
            Text = "إلغاء",
            Size = new Size(106, 38),
            Margin = new Padding(0, 0, 0, 0),
            TabIndex = 13
        };
        this.btnCancel.Click += btnCancel_Click;

        this.flpButtons.Controls.Add(this.btnSave);
        this.flpButtons.Controls.Add(this.btnClear);
        this.flpButtons.Controls.Add(this.btnCancel);
        this.pnlActions.Controls.Add(this.flpButtons);

        // إعدادات النافذة
        this.AcceptButton = this.btnSave;
        this.CancelButton = this.btnCancel;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(640, 598);
        this.Controls.Add(this.pnlCard);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.pnlActions);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "AddProductForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.ResumeLayout(false);
    }

    #endregion
}
