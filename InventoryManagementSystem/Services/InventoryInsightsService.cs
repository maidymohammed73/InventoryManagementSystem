using System.Data;
using InventoryManagementSystem.Data;

namespace InventoryManagementSystem.Services;

/// <summary>
/// ملخص التنبيه التلقائي الذي يظهر بعد تسجيل الدخول في الواجهة الرئيسية.
/// </summary>
public class StartupAlertInfo
{
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int ExpiredCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public int WarningDays { get; set; } = 30;

    public bool HasAlerts => LowStockCount > 0 || ExpiredCount > 0 || ExpiringSoonCount > 0;

    public string BuildMessage()
    {
        var lines = new List<string> { "تم رصد التنبيهات التالية في المخزن:", string.Empty };

        if (OutOfStockCount > 0)
            lines.Add($"• أصناف نفذت كميتها تماماً: {OutOfStockCount}");
        if (LowStockCount > 0)
            lines.Add($"• إجمالي الأصناف منخفضة المخزون: {LowStockCount}");
        if (ExpiredCount > 0)
            lines.Add($"• أصناف منتهية الصلاحية: {ExpiredCount}");
        if (ExpiringSoonCount > 0)
            lines.Add($"• أصناف قريبة من الانتهاء (خلال {WarningDays} يوماً): {ExpiringSoonCount}");

        lines.Add(string.Empty);
        lines.Add("هل تريد فتح شاشة التحليلات والتنبيهات الآن؟");
        return string.Join(Environment.NewLine, lines);
    }
}

/// <summary>
/// نتيجة حساب اقتراحات إعادة الطلب (إضافة الطالب الثاني: عماد عماد السيد).
/// </summary>
public class ReorderSuggestionsResult
{
    public DataTable Table { get; set; } = new();
    public int ItemsCount { get; set; }
    public int TotalSuggestedUnits { get; set; }
    public decimal TotalEstimatedCost { get; set; }
}

/// <summary>
/// نتيجة تنبيهات انتهاء الصلاحية (إضافة الطالب الثاني: عماد عماد السيد).
/// </summary>
public class ExpirationAlertsResult
{
    public DataTable Table { get; set; } = new();
    public int ExpiredCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public decimal TotalValueAtRisk { get; set; }
}

/// <summary>
/// خدمة الإضافات الأربع للمشروع الثنائي (تعتمد كلياً على DatabaseHelper دون أي SQL داخلها).
/// ملاحظة تقنية شفافة: تعمل جميع الميزات الأربع بقواعد برمجية وحسابية واستعلامات Access فعلية
/// ولا تعتمد على أي نموذج ذكاء اصطناعي خارجي أثناء التشغيل.
/// </summary>
public class InventoryInsightsService
{
    private readonly DatabaseHelper _db;

    public InventoryInsightsService(DatabaseHelper db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    // -------------------------------------------------------------------------
    // الطالب الأول: محمد مجدي الديراوي
    // الإضافة (1): Smart Low Stock Alerts – تنبيهات المخزون المنخفض مع مستوى الخطورة
    // -------------------------------------------------------------------------

    /// <summary>
    /// بناء جدول تنبيهات المخزون المنخفض مع حساب العجز وتحديد مستوى الخطورة لكل صنف.
    /// </summary>
    public DataTable GetSmartLowStockAlerts(int? overrideThreshold = null)
    {
        var raw = _db.GetLowStockProducts(overrideThreshold);

        var result = new DataTable();
        result.Columns.Add("ProductID", typeof(string));
        result.Columns.Add("ProductName", typeof(string));
        result.Columns.Add("Category", typeof(string));
        result.Columns.Add("Quantity", typeof(int));
        result.Columns.Add("MinStockLevel", typeof(int));
        result.Columns.Add("Shortage", typeof(int));
        result.Columns.Add("Severity", typeof(string));
        result.Columns.Add("ProductStatus", typeof(string));

        foreach (DataRow row in raw.Rows)
        {
            var qty = Convert.ToInt32(row["Quantity"]);
            var minStock = Convert.ToInt32(row["MinStockLevel"]);
            var effectiveLimit = overrideThreshold ?? minStock;
            var shortage = Math.Max(0, effectiveLimit - qty);

            string severity;
            if (qty == 0)
            {
                severity = "حرج (نفذت الكمية)";
            }
            else if (effectiveLimit > 0 && qty <= Math.Max(1, (int)Math.Ceiling(effectiveLimit * 0.35)))
            {
                severity = "مرتفع";
            }
            else if (effectiveLimit > 0 && qty <= (int)Math.Ceiling(effectiveLimit * 0.70))
            {
                severity = "متوسط";
            }
            else
            {
                severity = "تحذير";
            }

            result.Rows.Add(
                row["ProductID"]?.ToString() ?? string.Empty,
                row["ProductName"]?.ToString() ?? string.Empty,
                row["Category"]?.ToString() ?? string.Empty,
                qty,
                effectiveLimit,
                shortage,
                severity,
                row["ProductStatus"]?.ToString() ?? string.Empty);
        }

        return result;
    }

    // -------------------------------------------------------------------------
    // الطالب الأول: محمد مجدي الديراوي
    // الإضافة (2): Inventory Analytics – إحصائيات المخزون وتحليل حسب التصنيف
    // -------------------------------------------------------------------------

    /// <summary>
    /// جلب الإحصائيات الإجمالية وجدول تحليل المخزون حسب التصنيف عبر DatabaseHelper.
    /// </summary>
    public (InventorySummary Summary, DataTable CategoryTable) GetInventoryAnalytics(int expirationWarningDays = 30)
    {
        var summary = _db.GetInventorySummary(expirationWarningDays);
        var categories = _db.GetCategoryAnalytics();
        return (summary, categories);
    }

    // -------------------------------------------------------------------------
    // الطالب الثاني: عماد عماد السيد
    // الإضافة (3): Smart Reorder Suggestions – اقتراحات إعادة الطلب والتكلفة التقديرية
    // -------------------------------------------------------------------------

    /// <summary>
    /// حساب اقتراحات إعادة الشراء وفق القاعدة:
    /// الكمية المستهدفة = الحد الأدنى × معامل الأمان (افتراضياً 2.0)،
    /// والكمية المقترحة = max(0, الكمية المستهدفة − الكمية الحالية)،
    /// والتكلفة التقديرية = الكمية المقترحة × سعر الشراء.
    /// </summary>
    public ReorderSuggestionsResult GetReorderSuggestions(double safetyMultiplier = 2.0, bool includeOnlyLowStock = true)
    {
        if (safetyMultiplier < 1.0)
        {
            safetyMultiplier = 1.0;
        }

        var source = includeOnlyLowStock ? _db.GetLowStockProducts() : _db.GetAllProducts();

        var table = new DataTable();
        table.Columns.Add("ProductID", typeof(string));
        table.Columns.Add("ProductName", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        table.Columns.Add("MinStockLevel", typeof(int));
        table.Columns.Add("TargetQuantity", typeof(int));
        table.Columns.Add("SuggestedOrderQty", typeof(int));
        table.Columns.Add("PurchasePrice", typeof(decimal));
        table.Columns.Add("EstimatedCost", typeof(decimal));
        table.Columns.Add("Priority", typeof(string));

        var totalUnits = 0;
        var totalCost = 0m;

        foreach (DataRow row in source.Rows)
        {
            var qty = Convert.ToInt32(row["Quantity"]);
            var minStock = Convert.ToInt32(row["MinStockLevel"]);
            var purchasePrice = Convert.ToDecimal(row["PurchasePrice"]);

            var effectiveMin = minStock > 0 ? minStock : 10;
            var targetQty = Math.Max(effectiveMin, (int)Math.Ceiling(effectiveMin * safetyMultiplier));
            var suggestedQty = Math.Max(0, targetQty - qty);

            if (suggestedQty == 0)
            {
                continue;
            }

            var estimatedCost = suggestedQty * purchasePrice;
            string priority;
            if (qty == 0)
                priority = "عاجل جداً";
            else if (qty <= Math.Ceiling(effectiveMin * 0.5))
                priority = "عاجل";
            else if (qty <= effectiveMin)
                priority = "مرتفع";
            else
                priority = "عادي";

            table.Rows.Add(
                row["ProductID"]?.ToString() ?? string.Empty,
                row["ProductName"]?.ToString() ?? string.Empty,
                row["Category"]?.ToString() ?? string.Empty,
                qty,
                minStock,
                targetQty,
                suggestedQty,
                purchasePrice,
                estimatedCost,
                priority);

            totalUnits += suggestedQty;
            totalCost += estimatedCost;
        }

        // ترتيب حسب الأولوية (الأكثر إلحاحاً أولاً عبر الفرز في الذاكرة)
        var sorted = table.Clone();
        var priorityRank = new Dictionary<string, int>
        {
            ["عاجل جداً"] = 0,
            ["عاجل"] = 1,
            ["مرتفع"] = 2,
            ["عادي"] = 3
        };

        var orderedRows = table.AsEnumerable()
            .OrderBy(r => priorityRank.GetValueOrDefault(r["Priority"]?.ToString() ?? "", 9))
            .ThenByDescending(r => Convert.ToDecimal(r["EstimatedCost"]));

        foreach (var r in orderedRows)
        {
            sorted.ImportRow(r);
        }

        return new ReorderSuggestionsResult
        {
            Table = sorted,
            ItemsCount = sorted.Rows.Count,
            TotalSuggestedUnits = totalUnits,
            TotalEstimatedCost = totalCost
        };
    }

    // -------------------------------------------------------------------------
    // الطالب الثاني: عماد عماد السيد
    // الإضافة (4): Expiration Date Alerts – تنبيهات انتهاء الصلاحية والأيام المتبقية/المنقضية
    // -------------------------------------------------------------------------

    /// <summary>
    /// تصنيف الأصناف المنتهية والقريبة من الانتهاء مع حساب الأيام المتبقية أو المنقضية والقيمة المعرّضة للخطر.
    /// </summary>
    public ExpirationAlertsResult GetExpirationAlerts(int warningDays = 30, bool includeExpired = true, bool includeExpiringSoon = true)
    {
        if (warningDays < 0) warningDays = 0;

        var raw = _db.GetExpirationAlertProducts(warningDays);
        var today = DateTime.Today;

        var table = new DataTable();
        table.Columns.Add("ProductID", typeof(string));
        table.Columns.Add("ProductName", typeof(string));
        table.Columns.Add("Category", typeof(string));
        table.Columns.Add("Quantity", typeof(int));
        table.Columns.Add("ExpirationDate", typeof(DateTime));
        table.Columns.Add("DaysDiff", typeof(int));
        table.Columns.Add("DaysLabel", typeof(string));
        table.Columns.Add("AlertStatus", typeof(string));
        table.Columns.Add("ValueAtRisk", typeof(decimal));

        var expiredCount = 0;
        var soonCount = 0;
        var totalAtRisk = 0m;

        foreach (DataRow row in raw.Rows)
        {
            if (row["ExpirationDate"] == DBNull.Value) continue;

            var expDate = Convert.ToDateTime(row["ExpirationDate"]).Date;
            var daysDiff = (expDate - today).Days;
            var isExpired = daysDiff < 0;

            if (isExpired && !includeExpired) continue;
            if (!isExpired && !includeExpiringSoon) continue;

            var qty = Convert.ToInt32(row["Quantity"]);
            var purchasePrice = Convert.ToDecimal(row["PurchasePrice"]);
            var valueAtRisk = qty * purchasePrice;

            string status;
            string daysLabel;
            if (isExpired)
            {
                expiredCount++;
                status = "منتهي الصلاحية";
                var elapsed = Math.Abs(daysDiff);
                daysLabel = elapsed == 1 ? "منتهي منذ يوم" : elapsed == 2 ? "منتهي منذ يومين" : $"منتهي منذ {elapsed} يوماً";
            }
            else if (daysDiff == 0)
            {
                soonCount++;
                status = "ينتهي اليوم";
                daysLabel = "آخر يوم صلاحية";
            }
            else
            {
                soonCount++;
                status = daysDiff <= 7 ? "عاجل (خلال أسبوع)" : "قريب من الانتهاء";
                daysLabel = daysDiff == 1 ? "متبقي يوم واحد" : daysDiff == 2 ? "متبقي يومان" : $"متبقي {daysDiff} يوماً";
            }

            totalAtRisk += valueAtRisk;

            table.Rows.Add(
                row["ProductID"]?.ToString() ?? string.Empty,
                row["ProductName"]?.ToString() ?? string.Empty,
                row["Category"]?.ToString() ?? string.Empty,
                qty,
                expDate,
                daysDiff,
                daysLabel,
                status,
                valueAtRisk);
        }

        return new ExpirationAlertsResult
        {
            Table = table,
            ExpiredCount = expiredCount,
            ExpiringSoonCount = soonCount,
            TotalValueAtRisk = totalAtRisk
        };
    }

    /// <summary>
    /// جلب ملخص التنبيه التلقائي عند الدخول للنظام.
    /// </summary>
    public StartupAlertInfo GetStartupAlertSummary(int warningDays = 30)
    {
        var summary = _db.GetInventorySummary(warningDays);
        return new StartupAlertInfo
        {
            LowStockCount = summary.LowStockCount,
            OutOfStockCount = summary.OutOfStockCount,
            ExpiredCount = summary.ExpiredCount,
            ExpiringSoonCount = summary.ExpiringSoonCount,
            WarningDays = warningDays
        };
    }
}
