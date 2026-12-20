using System.Reflection;

namespace InventoryManagementSystem.UI;

/// <summary>
/// أنماط الأزرار الموحّدة في التطبيق.
/// </summary>
public enum ButtonVariant
{
    Primary,
    Info,
    Danger,
    Warning,
    Outline
}

/// <summary>
/// كلاس مساعد لتوحيد الهوية البصرية (الألوان، الخطوط العربية، الأزرار، البطاقات، وتنسيق الجداول)
/// عبر جميع واجهات نظام إدارة المخزن – جامعة الأقصى.
/// </summary>
public static class ThemeHelper
{
    // --- لوحة الألوان الموحّدة ---
    public static readonly Color PrimaryDark = Color.FromArgb(15, 41, 66);      // أزرق داكن (العناوين والترويسة)
    public static readonly Color AccentGreen = Color.FromArgb(19, 122, 88);     // أخضر الأقصى (الإجراءات الأساسية)
    public static readonly Color AccentGreenHover = Color.FromArgb(14, 95, 68);
    public static readonly Color InfoBlue = Color.FromArgb(29, 111, 165);       // أزرق معلوماتي (التعديل والتحليلات)
    public static readonly Color InfoBlueHover = Color.FromArgb(21, 88, 132);
    public static readonly Color DangerRed = Color.FromArgb(192, 57, 43);       // أحمر (الحذف والتنبيهات الحرجة)
    public static readonly Color DangerRedHover = Color.FromArgb(158, 43, 31);
    public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);    // كهرماني (المخزون المنخفض)
    public static readonly Color BgCanvas = Color.FromArgb(244, 246, 249);      // خلفية النوافذ
    public static readonly Color BgCard = Color.White;                          // خلفية البطاقات
    public static readonly Color BgReadOnly = Color.FromArgb(238, 242, 246);    // خلفية الحقول للقراءة فقط
    public static readonly Color BorderLight = Color.FromArgb(214, 222, 230);   // لون الحدود الخفيفة
    public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);      // النص الرئيسي
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);     // النص الثانوي
    public static readonly Color GridAltRow = Color.FromArgb(248, 250, 252);    // لون الصفوف المتبادلة
    public static readonly Color GridSelection = Color.FromArgb(219, 242, 232); // لون الصف المحدد

    // --- الخطوط العربية الواضحة ---
    private const string FontFamilyName = "Segoe UI";
    public static readonly Font TitleFont = new(FontFamilyName, 16f, FontStyle.Bold);
    public static readonly Font SubTitleFont = new(FontFamilyName, 9.5f, FontStyle.Regular);
    public static readonly Font SectionFont = new(FontFamilyName, 11.5f, FontStyle.Bold);
    public static readonly Font BodyFont = new(FontFamilyName, 9.75f, FontStyle.Regular);
    public static readonly Font BodyBoldFont = new(FontFamilyName, 9.75f, FontStyle.Bold);
    public static readonly Font ButtonFont = new(FontFamilyName, 9.75f, FontStyle.Bold);
    public static readonly Font SmallFont = new(FontFamilyName, 8.75f, FontStyle.Regular);
    public static readonly Font KpiValueFont = new(FontFamilyName, 16f, FontStyle.Bold);
    public static readonly Font GridHeaderFont = new(FontFamilyName, 9.75f, FontStyle.Bold);

    /// <summary>
    /// تطبيق الإعدادات القياسية (RTL، الخلفية، الخط) على أي نافذة.
    /// </summary>
    public static void ApplyFormDefaults(Form form, string title)
    {
        form.Text = title;
        form.BackColor = BgCanvas;
        form.ForeColor = TextPrimary;
        form.Font = BodyFont;
        form.RightToLeft = RightToLeft.Yes;
        form.RightToLeftLayout = true;
    }

    /// <summary>
    /// إنشاء شريط ترويسة علوي موحّد يحمل عنوان الشاشة ووصفها مع خط أخضر جمالي،
    /// مع إمكانية إضافة عناصر جانبية (مثل اسم المستخدم وزر تسجيل الخروج) دون أي تداخل.
    /// </summary>
    public static Panel CreateHeaderBanner(string title, string subtitle, int height = 74, Control? sideContent = null, int sideWidth = 340)
    {
        var banner = new Panel
        {
            Dock = DockStyle.Top,
            Height = height,
            BackColor = PrimaryDark,
            RightToLeft = RightToLeft.Yes
        };

        var accentLine = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 4,
            BackColor = AccentGreen
        };

        var textPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            RightToLeft = RightToLeft.Yes
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = TitleFont,
            ForeColor = Color.White,
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.BottomRight,
            Padding = new Padding(18, 4, 18, 0),
            RightToLeft = RightToLeft.Yes
        };

        var lblSubtitle = new Label
        {
            Text = subtitle,
            Font = SubTitleFont,
            ForeColor = Color.FromArgb(203, 213, 225),
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopRight,
            Padding = new Padding(18, 2, 18, 0),
            RightToLeft = RightToLeft.Yes
        };

        textPanel.Controls.Add(lblSubtitle);
        textPanel.Controls.Add(lblTitle);

        banner.Controls.Add(textPanel);
        if (sideContent != null)
        {
            var sideHost = new Panel
            {
                Dock = DockStyle.Left,
                Width = sideWidth,
                BackColor = Color.Transparent,
                Padding = new Padding(16, 12, 8, 12),
                RightToLeft = RightToLeft.Yes
            };
            sideContent.Dock = DockStyle.Fill;
            sideHost.Controls.Add(sideContent);
            banner.Controls.Add(sideHost);
        }
        banner.Controls.Add(accentLine);
        return banner;
    }

    /// <summary>
    /// تنسيق زر وفق نمط محدد مع ألوان Hover وتأثيرات نظيفة.
    /// </summary>
    public static void StyleButton(Button button, ButtonVariant variant)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.Font = ButtonFont;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
        button.RightToLeft = RightToLeft.Yes;
        button.MinimumSize = new Size(78, 34);

        switch (variant)
        {
            case ButtonVariant.Primary:
                button.BackColor = AccentGreen;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = AccentGreenHover;
                button.FlatAppearance.MouseDownBackColor = PrimaryDark;
                break;

            case ButtonVariant.Info:
                button.BackColor = InfoBlue;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = InfoBlueHover;
                button.FlatAppearance.MouseDownBackColor = PrimaryDark;
                break;

            case ButtonVariant.Danger:
                button.BackColor = DangerRed;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = DangerRedHover;
                break;

            case ButtonVariant.Warning:
                button.BackColor = WarningAmber;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 95, 4);
                break;

            case ButtonVariant.Outline:
            default:
                button.BackColor = BgCard;
                button.ForeColor = PrimaryDark;
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = BorderLight;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 242, 247);
                break;
        }
    }

    /// <summary>
    /// إنشاء لوحة بطاقة بيضاء بإطار خفيف وتباعد داخلي مريح.
    /// </summary>
    public static Panel CreateCardPanel(Padding? padding = null)
    {
        var panel = new Panel
        {
            BackColor = BgCard,
            Padding = padding ?? new Padding(16),
            RightToLeft = RightToLeft.Yes
        };
        panel.Paint += DrawCardBorder;
        return panel;
    }

    private static void DrawCardBorder(object? sender, PaintEventArgs e)
    {
        if (sender is not Control ctrl) return;
        using var pen = new Pen(BorderLight, 1);
        var rect = new Rectangle(0, 0, ctrl.ClientSize.Width - 1, ctrl.ClientSize.Height - 1);
        e.Graphics.DrawRectangle(pen, rect);
    }

    /// <summary>
    /// إنشاء بطاقة مؤشر رقمي (KPI Card) لعرض الإحصائيات السريعة في الشاشة الرئيسية.
    /// </summary>
    public static Panel CreateKpiCard(string title, string initialValue, Color accentColor, out Label valueLabel)
    {
        var card = CreateCardPanel(new Padding(14, 8, 14, 8));
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(6, 0, 6, 0);

        var accentBar = new Panel
        {
            Dock = DockStyle.Right,
            Width = 5,
            BackColor = accentColor
        };

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 10, 0),
            RightToLeft = RightToLeft.Yes
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = SmallFont,
            ForeColor = TextMuted,
            Dock = DockStyle.Top,
            Height = 22,
            TextAlign = ContentAlignment.MiddleRight,
            RightToLeft = RightToLeft.Yes
        };

        valueLabel = new Label
        {
            Text = initialValue,
            Font = KpiValueFont,
            ForeColor = PrimaryDark,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            RightToLeft = RightToLeft.Yes
        };

        content.Controls.Add(valueLabel);
        content.Controls.Add(lblTitle);
        card.Controls.Add(content);
        card.Controls.Add(accentBar);
        return card;
    }

    /// <summary>
    /// تنسيق حقول الإدخال النصية بأسلوب موحّد.
    /// </summary>
    public static void StyleTextBox(TextBox textBox, bool readOnly = false)
    {
        textBox.Font = BodyFont;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.ReadOnly = readOnly;
        textBox.BackColor = readOnly ? BgReadOnly : Color.White;
        textBox.ForeColor = TextPrimary;
        textBox.RightToLeft = RightToLeft.Yes;
    }

    /// <summary>
    /// تنسيق القوائم المنسدلة (ComboBox) بأسلوب موحّد.
    /// </summary>
    public static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.Font = BodyFont;
        comboBox.BackColor = Color.White;
        comboBox.ForeColor = TextPrimary;
        comboBox.FlatStyle = FlatStyle.Standard;
        comboBox.RightToLeft = RightToLeft.Yes;
    }

    /// <summary>
    /// تنسيق حقول الأرقام (NumericUpDown) بأسلوب موحّد.
    /// </summary>
    public static void StyleNumericUpDown(NumericUpDown numeric)
    {
        numeric.Font = BodyFont;
        numeric.BorderStyle = BorderStyle.FixedSingle;
        numeric.BackColor = Color.White;
        numeric.ForeColor = TextPrimary;
        numeric.TextAlign = HorizontalAlignment.Right;
    }

    /// <summary>
    /// تنسيق جدول DataGridView بطريقة حديثة وواضحة ومناسبة للغة العربية وRTL.
    /// </summary>
    public static void StyleDataGridView(DataGridView grid)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = BgCard;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(230, 236, 242);
        grid.EnableHeadersVisualStyles = false;
        grid.RightToLeft = RightToLeft.Yes;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // ترويسة الأعمدة
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = PrimaryDark,
            ForeColor = Color.White,
            Font = GridHeaderFont,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            Padding = new Padding(6, 4, 6, 4),
            SelectionBackColor = PrimaryDark,
            SelectionForeColor = Color.White
        };

        // الصفوف العادية
        grid.RowTemplate.Height = 35;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            SelectionBackColor = GridSelection,
            SelectionForeColor = PrimaryDark,
            Padding = new Padding(4, 2, 4, 2)
        };

        // الصفوف المتبادلة
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GridAltRow,
            ForeColor = TextPrimary,
            Font = BodyFont,
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            SelectionBackColor = GridSelection,
            SelectionForeColor = PrimaryDark,
            Padding = new Padding(4, 2, 4, 2)
        };

        EnableDoubleBuffering(grid);
    }

    /// <summary>
    /// تفعيل DoubleBuffering لمنع التقطيع أثناء تمرير الجداول.
    /// </summary>
    public static void EnableDoubleBuffering(Control control)
    {
        var prop = control.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        prop?.SetValue(control, true, null);
    }
}
