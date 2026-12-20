namespace InventoryManagementSystem.Data;

/// <summary>
/// كلاس يمثل بيانات المستخدم المسجل دخوله من جدول Users (دون حفظ كلمة المرور أو الهاش داخله).
/// </summary>
public class UserInfo
{
    /// <summary>المعرّف التلقائي للمستخدم.</summary>
    public int UserID { get; set; }

    /// <summary>اسم المستخدم لتسجيل الدخول.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>الاسم الكامل للمستخدم.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>دور/صلاحية المستخدم (مثل Admin).</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>حالة تفعيل الحساب.</summary>
    public bool IsActive { get; set; }

    /// <summary>تاريخ إنشاء الحساب.</summary>
    public DateTime CreatedAt { get; set; }
}
