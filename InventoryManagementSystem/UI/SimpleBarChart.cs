using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace InventoryManagementSystem.UI;

/// <summary>
/// عنصر بيانات واحد للرسم البياني العمودي المبسّط.
/// </summary>
public class BarChartItem
{
    public string Label { get; set; } = string.Empty;
    public decimal CostValue { get; set; }
    public decimal SellingValue { get; set; }
}

/// <summary>
/// رسم بياني عمودي مبسّط مرسوم بـ GDI+ داخل Windows Forms دون أي مكتبات خارجية.
/// يقارن بين قيمة الشراء وقيمة البيع المتوقعة لكل تصنيف.
/// المسؤول: الطالب الأول – محمد مجدي الديراوي (إضافة تحليلات المخزون).
/// </summary>
public class SimpleBarChart : Control
{
    private List<BarChartItem> _items = new();

    public SimpleBarChart()
    {
        DoubleBuffered = true;
        BackColor = Color.White;
        ResizeRedraw = true;
        Font = ThemeHelper.SmallFont;
    }

    [DefaultValue("مقارنة قيمة الشراء والبيع المتوقعة حسب التصنيف")]
    public string ChartTitle { get; set; } = "مقارنة قيمة الشراء والبيع المتوقعة حسب التصنيف";

    public void SetData(IEnumerable<BarChartItem> items)
    {
        _items = items?.ToList() ?? new List<BarChartItem>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        // خلفية وإطار هادئ
        using var bgBrush = new SolidBrush(BackColor);
        g.FillRectangle(bgBrush, ClientRectangle);

        // عنوان الرسم البياني ووسيلة الإيضاح
        using var titleBrush = new SolidBrush(ThemeHelper.PrimaryDark);
        using var mutedBrush = new SolidBrush(ThemeHelper.TextMuted);
        using var costBrush = new SolidBrush(ThemeHelper.PrimaryDark);
        using var sellBrush = new SolidBrush(ThemeHelper.AccentGreen);

        var titleRect = new RectangleF(16, 10, Width - 32, 24);
        using var titleFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        g.DrawString(ChartTitle, ThemeHelper.BodyBoldFont, titleBrush, titleRect, titleFormat);

        // Legend (أعلى اليسار)
        g.FillRectangle(sellBrush, 18, 16, 12, 12);
        g.DrawString("قيمة البيع", ThemeHelper.SmallFont, mutedBrush, 34, 13);
        g.FillRectangle(costBrush, 108, 16, 12, 12);
        g.DrawString("قيمة الشراء", ThemeHelper.SmallFont, mutedBrush, 124, 13);

        var plotLeft = 58;
        var plotRight = Width - 22;
        var plotTop = 52;
        var plotBottom = Height - 44;
        var plotWidth = Math.Max(40, plotRight - plotLeft);
        var plotHeight = Math.Max(40, plotBottom - plotTop);

        if (_items.Count == 0)
        {
            using var emptyFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("لا توجد بيانات لعرض الرسم البياني.", ThemeHelper.BodyFont, mutedBrush,
                new RectangleF(plotLeft, plotTop, plotWidth, plotHeight), emptyFormat);
            return;
        }

        var maxValue = _items.Max(i => Math.Max(i.CostValue, i.SellingValue));
        if (maxValue <= 0) maxValue = 1;

        // خطوط الشبكة الأفقية وقيم المحور الصادي
        using var gridPen = new Pen(Color.FromArgb(228, 234, 240), 1);
        using var axisPen = new Pen(ThemeHelper.BorderLight, 1.5f);
        using var yLabelFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

        const int steps = 4;
        for (int s = 0; s <= steps; s++)
        {
            var ratio = (float)s / steps;
            var y = plotBottom - (int)(plotHeight * ratio);
            g.DrawLine(gridPen, plotLeft, y, plotRight, y);

            var tickVal = maxValue * (decimal)ratio;
            g.DrawString(tickVal.ToString("N0"), ThemeHelper.SmallFont, mutedBrush,
                new RectangleF(4, y - 9, plotLeft - 10, 18), yLabelFormat);
        }
        g.DrawLine(axisPen, plotLeft, plotBottom, plotRight, plotBottom);

        // رسم الأعمدة المزدوجة (من اليمين لليسار ليتناسق مع RTL)
        var groupWidth = (float)plotWidth / _items.Count;
        var barWidth = Math.Clamp((int)(groupWidth * 0.28f), 10, 34);
        var barGap = 4;

        using var labelFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
        using var valueFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Far };

        for (int i = 0; i < _items.Count; i++)
        {
            var item = _items[i];
            var visualIndex = _items.Count - 1 - i; // يبدأ الترتيب من اليمين
            var centerX = plotLeft + (groupWidth * visualIndex) + (groupWidth / 2f);

            var costHeight = (int)((double)(item.CostValue / maxValue) * (plotHeight - 18));
            var sellHeight = (int)((double)(item.SellingValue / maxValue) * (plotHeight - 18));

            var costRect = new Rectangle((int)centerX + barGap / 2, plotBottom - costHeight, barWidth, costHeight);
            var sellRect = new Rectangle((int)centerX - barWidth - barGap / 2, plotBottom - sellHeight, barWidth, sellHeight);

            if (costHeight > 0)
            {
                g.FillRectangle(costBrush, costRect);
            }
            if (sellHeight > 0)
            {
                g.FillRectangle(sellBrush, sellRect);
            }

            // القيمة فوق العمود الأعلى لتقليل الازدحام
            var topY = Math.Min(costRect.Top, sellRect.Top);
            g.DrawString(item.SellingValue.ToString("N0"), ThemeHelper.SmallFont, sellBrush,
                new RectangleF(centerX - 38, Math.Max(plotTop - 16, topY - 18), 76, 16), valueFormat);

            // اسم التصنيف أسفل العمود
            g.DrawString(item.Label, ThemeHelper.SmallFont, titleBrush,
                new RectangleF(centerX - groupWidth / 2f, plotBottom + 8, groupWidth, 30), labelFormat);
        }
    }
}
