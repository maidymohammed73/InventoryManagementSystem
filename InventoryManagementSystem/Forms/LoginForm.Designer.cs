using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlHeader = null!;
    private Panel pnlCard = null!;
    private TableLayoutPanel tlpCard = null!;
    private Label lblCardTitle = null!;
    private Label lblUsername = null!;
    internal TextBox txtUsername = null!;
    private Label lblPassword = null!;
    internal TextBox txtPassword = null!;
    internal CheckBox chkShowPassword = null!;
    internal Label lblError = null!;
    internal Button btnLogin = null!;
    internal Button btnExit = null!;
    private TableLayoutPanel tlpButtons = null!;
    private Label lblFooter = null!;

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
            "نظام إدارة المخزن",
            "جامعة الأقصى – قسم نظم المعلومات الإدارية | البرمجة المرئية",
            height: 88);

        // البطاقة الوسطى
        this.pnlCard = ThemeHelper.CreateCardPanel(new Padding(24, 18, 24, 18));
        this.pnlCard.Location = new Point(28, 114);
        this.pnlCard.Size = new Size(404, 316);
        this.pnlCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        this.tlpCard = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 8,
            RightToLeft = RightToLeft.Yes
        };
        this.tlpCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f)); // Title
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f)); // User label
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f)); // User input
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 26f)); // Pass label
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f)); // Pass input
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f)); // Show pass
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f)); // Error msg
        this.tlpCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));  // Buttons

        this.lblCardTitle = new Label
        {
            Text = "تسجيل الدخول إلى النظام",
            Font = ThemeHelper.SectionFont,
            ForeColor = ThemeHelper.PrimaryDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight
        };

        this.lblUsername = new Label
        {
            Text = "اسم المستخدم:",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomRight
        };

        this.txtUsername = new TextBox
        {
            Dock = DockStyle.Top,
            Height = 30,
            Margin = new Padding(0, 4, 0, 4),
            PlaceholderText = "أدخل اسم المستخدم (مثال: admin)",
            TabIndex = 0
        };

        this.lblPassword = new Label
        {
            Text = "كلمة المرور:",
            Font = ThemeHelper.BodyBoldFont,
            ForeColor = ThemeHelper.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomRight
        };

        this.txtPassword = new TextBox
        {
            Dock = DockStyle.Top,
            Height = 30,
            Margin = new Padding(0, 4, 0, 4),
            UseSystemPasswordChar = true,
            PlaceholderText = "أدخل كلمة المرور",
            TabIndex = 1
        };

        this.chkShowPassword = new CheckBox
        {
            Text = "إظهار كلمة المرور",
            Font = ThemeHelper.SmallFont,
            ForeColor = ThemeHelper.TextMuted,
            Dock = DockStyle.Fill,
            TabIndex = 2
        };
        this.chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        this.lblError = new Label
        {
            Text = string.Empty,
            Font = ThemeHelper.SmallFont,
            ForeColor = ThemeHelper.DangerRed,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            Visible = false
        };

        this.tlpButtons = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 8, 0, 0),
            RightToLeft = RightToLeft.Yes
        };
        this.tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
        this.tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));

        this.btnLogin = new Button
        {
            Text = "تسجيل الدخول",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 2, 0, 2),
            TabIndex = 3
        };
        this.btnLogin.Click += btnLogin_Click;

        this.btnExit = new Button
        {
            Text = "خروج",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 4, 2),
            TabIndex = 4
        };
        this.btnExit.Click += btnExit_Click;

        this.tlpButtons.Controls.Add(this.btnLogin, 0, 0);
        this.tlpButtons.Controls.Add(this.btnExit, 1, 0);

        this.tlpCard.Controls.Add(this.lblCardTitle, 0, 0);
        this.tlpCard.Controls.Add(this.lblUsername, 0, 1);
        this.tlpCard.Controls.Add(this.txtUsername, 0, 2);
        this.tlpCard.Controls.Add(this.lblPassword, 0, 3);
        this.tlpCard.Controls.Add(this.txtPassword, 0, 4);
        this.tlpCard.Controls.Add(this.chkShowPassword, 0, 5);
        this.tlpCard.Controls.Add(this.lblError, 0, 6);
        this.tlpCard.Controls.Add(this.tlpButtons, 0, 7);
        this.pnlCard.Controls.Add(this.tlpCard);

        // تذييل بأسماء الطالبين
        this.lblFooter = new Label
        {
            Text = "إعداد: محمد مجدي الديراوي  •  عماد عماد السيد",
            Font = ThemeHelper.SmallFont,
            ForeColor = ThemeHelper.TextMuted,
            Dock = DockStyle.Bottom,
            Height = 36,
            TextAlign = ContentAlignment.MiddleCenter,
            RightToLeft = RightToLeft.Yes
        };

        // إعدادات النافذة
        this.AcceptButton = this.btnLogin;
        this.CancelButton = this.btnExit;
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(460, 480);
        this.Controls.Add(this.pnlCard);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.lblFooter);
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ResumeLayout(false);
    }

    #endregion
}
