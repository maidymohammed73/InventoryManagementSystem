using System.Globalization;
using InventoryManagementSystem.Forms;

namespace InventoryManagementSystem;

/// <summary>
/// نقطة بداية تشغيل نظام إدارة المخزن – جامعة الأقصى.
/// الطالب الأول: محمد مجدي الديراوي | الطالب الثاني: عماد عماد السيد
/// </summary>
internal static class Program
{
    /// <summary>
    /// الدالة الرئيسية لتشغيل تطبيق Windows Forms وفتح شاشة تسجيل الدخول.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // توحيد التقويم الميلادي والأرقام الواضحة لتوافق قاعدة بيانات Access
        var culture = new CultureInfo("ar-EG");
        culture.DateTimeFormat.Calendar = new GregorianCalendar();
        culture.NumberFormat.DigitSubstitution = DigitShapes.None;
        culture.NumberFormat.NumberDecimalSeparator = ".";
        culture.NumberFormat.CurrencyDecimalSeparator = ".";
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}
