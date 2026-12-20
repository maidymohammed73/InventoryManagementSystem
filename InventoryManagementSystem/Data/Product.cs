namespace InventoryManagementSystem.Data;

/// <summary>
/// كلاس يمثل بيانات صنف واحد داخل جدول Products في قاعدة بيانات Access.
/// </summary>
public class Product
{
    /// <summary>رقم الصنف (المفتاح الأساسي).</summary>
    public string ProductID { get; set; } = string.Empty;

    /// <summary>اسم الصنف.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>التصنيف.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>الكمية المتوفرة في المخزن.</summary>
    public int Quantity { get; set; }

    /// <summary>سعر الشراء للوحدة.</summary>
    public decimal PurchasePrice { get; set; }

    /// <summary>سعر البيع للوحدة.</summary>
    public decimal SellingPrice { get; set; }

    /// <summary>تاريخ إضافة الصنف للمخزن.</summary>
    public DateTime AdditionDate { get; set; } = DateTime.Today;

    /// <summary>تاريخ انتهاء الصلاحية (اختياري للأصناف غير القابلة للتلف).</summary>
    public DateTime? ExpirationDate { get; set; }

    /// <summary>حالة الصنف (مثل: متوفر، مخزون منخفض، نفذت الكمية، قريب من الانتهاء، منتهي الصلاحية).</summary>
    public string ProductStatus { get; set; } = "متوفر";

    /// <summary>الحد الأدنى للمخزون المستخدم في التنبيهات واقتراحات إعادة الطلب (الافتراضي 10).</summary>
    public int MinStockLevel { get; set; } = 10;

    /// <summary>إجمالي قيمة الشراء (الكمية × سعر الشراء).</summary>
    public decimal TotalCostValue => Quantity * PurchasePrice;

    /// <summary>إجمالي قيمة البيع المتوقعة (الكمية × سعر البيع).</summary>
    public decimal TotalSellingValue => Quantity * SellingPrice;

    /// <summary>هامش الربح المتوقع للوحدة.</summary>
    public decimal UnitProfit => SellingPrice - PurchasePrice;

    /// <summary>هل كمية الصنف وصلت إلى الحد الأدنى أو أقل؟</summary>
    public bool IsLowStock => Quantity <= MinStockLevel;
}

/// <summary>
/// كلاس يحمل مؤشرات وملخصات تحليل المخزون (إضافة الطالب الأول: محمد مجدي الديراوي).
/// </summary>
public class InventorySummary
{
    public int TotalProductsCount { get; set; }
    public int TotalUnitsQuantity { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int ExpiredCount { get; set; }
    public int ExpiringSoonCount { get; set; }
    public decimal TotalPurchaseValue { get; set; }
    public decimal TotalSellingValue { get; set; }
    public decimal ExpectedProfit => TotalSellingValue - TotalPurchaseValue;
    public int CategoriesCount { get; set; }
}
