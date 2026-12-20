using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text;

namespace InventoryManagementSystem.Data;

/// <summary>
/// الكلاس المركزي والوحيد المسؤول عن الاتصال بقاعدة بيانات Microsoft Access (InventoryDB.accdb)
/// وتنفيذ جميع عمليات القراءة والإضافة والتعديل والحذف والتحقق من المستخدمين والتحليلات.
/// يُستخدم مع جميع الاستعلامات Parameterized Queries لمنع SQL Injection وأخطاء الإدخال.
/// </summary>
public class DatabaseHelper
{
    private const string DefaultDatabaseFileName = "InventoryDB.accdb";
    private readonly string _databasePath;
    private readonly string _connectionString;
    private readonly string _providerName;

    /// <summary>
    /// إنشاء كائن DatabaseHelper باستخدام المسار النسبي الافتراضي بجانب ملف التطبيق.
    /// </summary>
    public DatabaseHelper()
        : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DefaultDatabaseFileName))
    {
    }

    /// <summary>
    /// إنشاء كائن DatabaseHelper بمسار مخصص لقاعدة البيانات (مفيد للاختبارات).
    /// </summary>
    /// <param name="databasePath">المسار الكامل لملف InventoryDB.accdb.</param>
    public DatabaseHelper(string databasePath)
    {
        if (string.IsNullOrWhiteSpace(databasePath))
        {
            throw new ArgumentException("مسار قاعدة البيانات غير صالح.", nameof(databasePath));
        }

        _databasePath = Path.GetFullPath(databasePath);
        _providerName = DetectAceProvider();
        _connectionString = $"Provider={_providerName};Data Source={_databasePath};Persist Security Info=False;";
    }

    /// <summary>المسار الكامل المستخدم لملف قاعدة البيانات.</summary>
    public string DatabasePath => _databasePath;

    /// <summary>اسم مزوّد OLE DB المكتشف على الجهاز.</summary>
    public string ProviderName => _providerName;

    // -------------------------------------------------------------------------
    // 1. إدارة الاتصال واختباره
    // -------------------------------------------------------------------------

    /// <summary>
    /// اكتشاف مزوّد Microsoft.ACE.OLEDB المتوفر تلقائياً (16.0 ثم 12.0).
    /// </summary>
    private static string DetectAceProvider()
    {
        try
        {
            var available = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using var enumerator = OleDbEnumerator.GetRootEnumerator();
            while (enumerator.Read())
            {
                var name = enumerator["SOURCES_NAME"]?.ToString();
                if (!string.IsNullOrWhiteSpace(name))
                {
                    available.Add(name);
                }
            }

            if (available.Contains("Microsoft.ACE.OLEDB.16.0"))
                return "Microsoft.ACE.OLEDB.16.0";
            if (available.Contains("Microsoft.ACE.OLEDB.12.0"))
                return "Microsoft.ACE.OLEDB.12.0";
        }
        catch
        {
            // في حال فشل التعداد، نعتمد المزوّد الافتراضي 16.0 وسيتعامل الاتصال مع الخطأ بوضوح.
        }

        return "Microsoft.ACE.OLEDB.16.0";
    }

    /// <summary>
    /// إنشاء كائن اتصال جديد بقاعدة بيانات Access (يُغلق داخل using).
    /// </summary>
    private OleDbConnection CreateConnection()
    {
        if (!File.Exists(_databasePath))
        {
            throw new FileNotFoundException(
                $"لم يتم العثور على ملف قاعدة البيانات في المسار: {_databasePath}",
                _databasePath);
        }

        return new OleDbConnection(_connectionString);
    }

    /// <summary>
    /// اختبار إمكانية الاتصال الفعلي بقاعدة بيانات Access وإرجاع رسالة توضيحية.
    /// </summary>
    public bool TestConnection(out string message)
    {
        try
        {
            using var connection = CreateConnection();
            connection.Open();
            message = $"تم الاتصال بنجاح باستخدام {_providerName}.";
            return true;
        }
        catch (Exception ex)
        {
            message = $"فشل الاتصال بقاعدة البيانات: {ex.Message}";
            return false;
        }
    }

    // -------------------------------------------------------------------------
    // 2. التشفير والتحقق من المستخدمين (جدول Users)
    // -------------------------------------------------------------------------

    /// <summary>
    /// توليد Salt عشوائي مشفّر بصيغة Base64 بطول 16 بايت.
    /// </summary>
    public static string GenerateSalt()
    {
        var saltBytes = RandomNumberGenerator.GetBytes(16);
        return Convert.ToBase64String(saltBytes);
    }

    /// <summary>
    /// حساب تجزئة SHA-256 لكلمة المرور مع Salt بالصيغة: UTF8("{salt}:{password}") ثم Hex بأحرف صغيرة.
    /// </summary>
    public static string HashPassword(string password, string saltBase64)
    {
        var payload = Encoding.UTF8.GetBytes($"{saltBase64}:{password}");
        var hashBytes = SHA256.HashData(payload);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    /// <summary>
    /// التحقق من مطابقة كلمة المرور المدخلة مع التجزئة المخزّنة باستخدام مقارنة آمنة زمنياً.
    /// </summary>
    public static bool VerifyPassword(string password, string saltBase64, string storedHashHex)
    {
        if (string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(saltBase64) ||
            string.IsNullOrEmpty(storedHashHex))
        {
            return false;
        }

        var computedHex = HashPassword(password, saltBase64);
        var computedBytes = Encoding.UTF8.GetBytes(computedHex);
        var storedBytes = Encoding.UTF8.GetBytes(storedHashHex.Trim().ToLowerInvariant());

        return computedBytes.Length == storedBytes.Length &&
               CryptographicOperations.FixedTimeEquals(computedBytes, storedBytes);
    }

    /// <summary>
    /// التحقق من بيانات تسجيل الدخول من جدول Users باستخدام Parameterized Query وSHA-256 + Salt.
    /// </summary>
    /// <returns>كائن UserInfo عند النجاح، أو null عند خطأ اسم المستخدم/كلمة المرور أو تعطيل الحساب.</returns>
    public UserInfo? AuthenticateUser(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        const string sql = @"
            SELECT UserID, Username, PasswordHash, PasswordSalt, FullName, Role, IsActive, CreatedAt
            FROM Users
            WHERE Username = ?";

        try
        {
            using var connection = CreateConnection();
            using var command = new OleDbCommand(sql, connection);
            command.Parameters.Add("Username", OleDbType.VarWChar, 50).Value = username.Trim();

            connection.Open();
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            var isActive = Convert.ToBoolean(reader["IsActive"]);
            if (!isActive)
            {
                return null;
            }

            var storedHash = reader["PasswordHash"]?.ToString() ?? string.Empty;
            var storedSalt = reader["PasswordSalt"]?.ToString() ?? string.Empty;

            if (!VerifyPassword(password, storedSalt, storedHash))
            {
                return null;
            }

            return new UserInfo
            {
                UserID = Convert.ToInt32(reader["UserID"]),
                Username = reader["Username"]?.ToString() ?? string.Empty,
                FullName = reader["FullName"]?.ToString() ?? string.Empty,
                Role = reader["Role"]?.ToString() ?? string.Empty,
                IsActive = isActive,
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
        catch (OleDbException ex)
        {
            throw new InvalidOperationException("حدث خطأ أثناء التحقق من بيانات تسجيل الدخول في قاعدة البيانات.", ex);
        }
    }

    // -------------------------------------------------------------------------
    // 3. عمليات الأصناف الأساسية (CRUD) – جدول Products
    // -------------------------------------------------------------------------

    /// <summary>
    /// جلب جميع الأصناف المخزّنة في جدول Products مرتبة حسب رقم الصنف.
    /// المسؤول: الطالب الأول – محمد مجدي الديراوي.
    /// </summary>
    public DataTable GetAllProducts()
    {
        const string sql = @"
            SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                   AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
            FROM Products
            ORDER BY ProductID ASC";

        return ExecuteDataTable(sql, null, "تعذر جلب قائمة الأصناف من قاعدة البيانات.");
    }

    /// <summary>
    /// جلب صنف واحد عبر رقم الصنف وإرجاعه ككائن Product (أو null إن لم يوجد).
    /// </summary>
    public Product? GetProductById(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            return null;
        }

        const string sql = @"
            SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                   AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
            FROM Products
            WHERE ProductID = ?";

        var parameters = new[]
        {
            CreateTextParam("ProductID", productId.Trim(), 30)
        };

        var table = ExecuteDataTable(sql, parameters, "تعذر جلب بيانات الصنف المطلوب.");
        return table.Rows.Count > 0 ? MapRowToProduct(table.Rows[0]) : null;
    }

    /// <summary>
    /// التحقق من وجود صنف مسبقاً بنفس رقم الصنف لمنع تكرار المفتاح الأساسي.
    /// </summary>
    public bool ProductExists(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            return false;
        }

        const string sql = "SELECT COUNT(*) FROM Products WHERE ProductID = ?";

        try
        {
            using var connection = CreateConnection();
            using var command = new OleDbCommand(sql, connection);
            command.Parameters.Add(CreateTextParam("ProductID", productId.Trim(), 30));

            connection.Open();
            var count = Convert.ToInt32(command.ExecuteScalar());
            return count > 0;
        }
        catch (OleDbException ex)
        {
            throw new InvalidOperationException("تعذر التحقق من وجود رقم الصنف.", ex);
        }
    }

    /// <summary>
    /// جلب جميع التصنيفات الفريدة الموجودة في جدول Products لتعبئة القوائم المنسدلة.
    /// </summary>
    public List<string> GetDistinctCategories()
    {
        const string sql = "SELECT DISTINCT Category FROM Products WHERE Category IS NOT NULL ORDER BY Category ASC";
        var table = ExecuteDataTable(sql, null, "تعذر جلب قائمة التصنيفات.");

        var categories = new List<string>();
        foreach (DataRow row in table.Rows)
        {
            var cat = row["Category"]?.ToString()?.Trim();
            if (!string.IsNullOrEmpty(cat))
            {
                categories.Add(cat);
            }
        }
        return categories;
    }

    /// <summary>
    /// البحث الديناميكي عن الأصناف بناءً على عمود محدد (القائمة البيضاء للأعمدة تمنع SQL Injection).
    /// المسؤول: الطالب الثاني – عماد عماد السيد.
    /// </summary>
    /// <param name="columnName">أحد المفاتيح: ProductID, ProductName, Category, ProductStatus, All.</param>
    /// <param name="keyword">نص البحث.</param>
    public DataTable SearchProducts(string columnName, string keyword)
    {
        var trimmed = keyword?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmed))
        {
            return GetAllProducts();
        }

        var pattern = $"%{trimmed}%";

        // مطابقة أسماء الأعمدة المسموح بها فقط (Whitelist) لمنع أي حقن SQL في اسم العمود.
        return columnName switch
        {
            "ProductID" or "رقم الصنف" => ExecuteDataTable(
                @"SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                         AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
                  FROM Products
                  WHERE ProductID LIKE ?
                  ORDER BY ProductID ASC",
                new[] { CreateTextParam("Keyword", pattern, 120) },
                "تعذر تنفيذ البحث برقم الصنف."),

            "ProductName" or "اسم الصنف" => ExecuteDataTable(
                @"SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                         AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
                  FROM Products
                  WHERE ProductName LIKE ?
                  ORDER BY ProductID ASC",
                new[] { CreateTextParam("Keyword", pattern, 120) },
                "تعذر تنفيذ البحث باسم الصنف."),

            "Category" or "التصنيف" => ExecuteDataTable(
                @"SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                         AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
                  FROM Products
                  WHERE Category LIKE ?
                  ORDER BY ProductID ASC",
                new[] { CreateTextParam("Keyword", pattern, 120) },
                "تعذر تنفيذ البحث بالتصنيف."),

            "ProductStatus" or "حالة الصنف" => ExecuteDataTable(
                @"SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                         AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
                  FROM Products
                  WHERE ProductStatus LIKE ?
                  ORDER BY ProductID ASC",
                new[] { CreateTextParam("Keyword", pattern, 120) },
                "تعذر تنفيذ البحث بحالة الصنف."),

            _ => ExecuteDataTable(
                @"SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                         AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
                  FROM Products
                  WHERE ProductID LIKE ? OR ProductName LIKE ? OR Category LIKE ? OR ProductStatus LIKE ?
                  ORDER BY ProductID ASC",
                new[]
                {
                    CreateTextParam("K1", pattern, 120),
                    CreateTextParam("K2", pattern, 120),
                    CreateTextParam("K3", pattern, 120),
                    CreateTextParam("K4", pattern, 120)
                },
                "تعذر تنفيذ البحث الشامل في الأصناف.")
        };
    }

    /// <summary>
    /// إضافة صنف جديد إلى جدول Products باستخدام Parameterized Query.
    /// المسؤول: الطالب الأول – محمد مجدي الديراوي.
    /// </summary>
    public bool AddProduct(Product product)
    {
        ValidateProduct(product);

        const string sql = @"
            INSERT INTO Products
                (ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                 AdditionDate, ExpirationDate, ProductStatus, MinStockLevel)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)";

        try
        {
            using var connection = CreateConnection();
            using var command = new OleDbCommand(sql, connection);

            // الترتيب مطابق تماماً لعلامات ? في استعلام INSERT (شرط أساسي في OleDb)
            command.Parameters.Add(CreateTextParam("ProductID", product.ProductID.Trim(), 30));
            command.Parameters.Add(CreateTextParam("ProductName", product.ProductName.Trim(), 120));
            command.Parameters.Add(CreateTextParam("Category", product.Category.Trim(), 60));
            command.Parameters.Add("Quantity", OleDbType.Integer).Value = product.Quantity;
            command.Parameters.Add("PurchasePrice", OleDbType.Currency).Value = product.PurchasePrice;
            command.Parameters.Add("SellingPrice", OleDbType.Currency).Value = product.SellingPrice;
            command.Parameters.Add("AdditionDate", OleDbType.Date).Value = product.AdditionDate.Date;
            command.Parameters.Add("ExpirationDate", OleDbType.Date).Value =
                product.ExpirationDate.HasValue ? product.ExpirationDate.Value.Date : DBNull.Value;
            command.Parameters.Add(CreateTextParam("ProductStatus", product.ProductStatus.Trim(), 30));
            command.Parameters.Add("MinStockLevel", OleDbType.Integer).Value = product.MinStockLevel;

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
        catch (OleDbException ex) when (ex.ErrorCode == -2147467259 || ex.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"رقم الصنف ({product.ProductID}) موجود مسبقاً. يرجى إدخال رقم مختلف.", ex);
        }
        catch (OleDbException ex)
        {
            throw new InvalidOperationException("تعذر إضافة الصنف الجديد إلى قاعدة البيانات.", ex);
        }
    }

    /// <summary>
    /// تحديث بيانات صنف موجود في جدول Products باستخدام Parameterized Query.
    /// المسؤول: الطالب الثاني – عماد عماد السيد.
    /// </summary>
    public bool UpdateProduct(Product product)
    {
        ValidateProduct(product);

        const string sql = @"
            UPDATE Products
            SET ProductName = ?,
                Category = ?,
                Quantity = ?,
                PurchasePrice = ?,
                SellingPrice = ?,
                AdditionDate = ?,
                ExpirationDate = ?,
                ProductStatus = ?,
                MinStockLevel = ?
            WHERE ProductID = ?";

        try
        {
            using var connection = CreateConnection();
            using var command = new OleDbCommand(sql, connection);

            command.Parameters.Add(CreateTextParam("ProductName", product.ProductName.Trim(), 120));
            command.Parameters.Add(CreateTextParam("Category", product.Category.Trim(), 60));
            command.Parameters.Add("Quantity", OleDbType.Integer).Value = product.Quantity;
            command.Parameters.Add("PurchasePrice", OleDbType.Currency).Value = product.PurchasePrice;
            command.Parameters.Add("SellingPrice", OleDbType.Currency).Value = product.SellingPrice;
            command.Parameters.Add("AdditionDate", OleDbType.Date).Value = product.AdditionDate.Date;
            command.Parameters.Add("ExpirationDate", OleDbType.Date).Value =
                product.ExpirationDate.HasValue ? product.ExpirationDate.Value.Date : DBNull.Value;
            command.Parameters.Add(CreateTextParam("ProductStatus", product.ProductStatus.Trim(), 30));
            command.Parameters.Add("MinStockLevel", OleDbType.Integer).Value = product.MinStockLevel;
            command.Parameters.Add(CreateTextParam("ProductID", product.ProductID.Trim(), 30));

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
        catch (OleDbException ex)
        {
            throw new InvalidOperationException("تعذر تعديل بيانات الصنف في قاعدة البيانات.", ex);
        }
    }

    /// <summary>
    /// حذف صنف من جدول Products عبر رقم الصنف باستخدام Parameterized Query.
    /// المسؤول: الطالب الثاني – عماد عماد السيد.
    /// </summary>
    public bool DeleteProduct(string productId)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            throw new ArgumentException("رقم الصنف مطلوب للحذف.", nameof(productId));
        }

        const string sql = "DELETE FROM Products WHERE ProductID = ?";

        try
        {
            using var connection = CreateConnection();
            using var command = new OleDbCommand(sql, connection);
            command.Parameters.Add(CreateTextParam("ProductID", productId.Trim(), 30));

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
        catch (OleDbException ex)
        {
            throw new InvalidOperationException("تعذر حذف الصنف من قاعدة البيانات.", ex);
        }
    }

    // -------------------------------------------------------------------------
    // 4. دوال تنبيهات المخزون المنخفض (Student 1: محمد مجدي الديراوي)
    // -------------------------------------------------------------------------

    /// <summary>
    /// جلب الأصناف التي وصلت كميتها إلى الحد الأدنى للمخزون أو أقل.
    /// عند تمرير overrideThreshold تتم المقارنة بالحد المحدد؛ وإلا يُستخدم حقل MinStockLevel لكل صنف.
    /// </summary>
    public DataTable GetLowStockProducts(int? overrideThreshold = null)
    {
        if (overrideThreshold.HasValue)
        {
            if (overrideThreshold.Value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(overrideThreshold), "الحد الأدنى يجب أن يكون صفراً أو أكبر.");
            }

            const string sqlWithParam = @"
                SELECT ProductID, ProductName, Category, Quantity, MinStockLevel,
                       PurchasePrice, SellingPrice, AdditionDate, ExpirationDate, ProductStatus
                FROM Products
                WHERE Quantity <= ?
                ORDER BY Quantity ASC, ProductID ASC";

            var param = new OleDbParameter("Threshold", OleDbType.Integer) { Value = overrideThreshold.Value };
            return ExecuteDataTable(sqlWithParam, new[] { param }, "تعذر جلب الأصناف منخفضة المخزون.");
        }

        const string sql = @"
            SELECT ProductID, ProductName, Category, Quantity, MinStockLevel,
                   PurchasePrice, SellingPrice, AdditionDate, ExpirationDate, ProductStatus
            FROM Products
            WHERE Quantity <= MinStockLevel
            ORDER BY Quantity ASC, ProductID ASC";

        return ExecuteDataTable(sql, null, "تعذر جلب الأصناف منخفضة المخزون.");
    }

    // -------------------------------------------------------------------------
    // 5. دوال تحليل المخزون (Student 1: محمد مجدي الديراوي)
    // -------------------------------------------------------------------------

    /// <summary>
    /// حساب المؤشرات الإجمالية للمخزون (عدد الأصناف، الوحدات، القيمة الشرائية والبيعية، الربح المتوقع، التنبيهات).
    /// </summary>
    public InventorySummary GetInventorySummary(int expirationWarningDays = 30)
    {
        var allProducts = GetAllProducts();
        var today = DateTime.Today;
        var warningLimit = today.AddDays(expirationWarningDays);
        var categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var summary = new InventorySummary
        {
            TotalProductsCount = allProducts.Rows.Count
        };

        foreach (DataRow row in allProducts.Rows)
        {
            var qty = Convert.ToInt32(row["Quantity"]);
            var minStock = Convert.ToInt32(row["MinStockLevel"]);
            var purchasePrice = Convert.ToDecimal(row["PurchasePrice"]);
            var sellingPrice = Convert.ToDecimal(row["SellingPrice"]);
            var category = row["Category"]?.ToString()?.Trim();

            if (!string.IsNullOrEmpty(category))
                categories.Add(category);

            summary.TotalUnitsQuantity += qty;
            summary.TotalPurchaseValue += qty * purchasePrice;
            summary.TotalSellingValue += qty * sellingPrice;

            if (qty == 0)
            {
                summary.OutOfStockCount++;
                summary.LowStockCount++;
            }
            else if (qty <= minStock)
            {
                summary.LowStockCount++;
            }

            if (row["ExpirationDate"] != DBNull.Value)
            {
                var expDate = Convert.ToDateTime(row["ExpirationDate"]).Date;
                if (expDate < today)
                {
                    summary.ExpiredCount++;
                }
                else if (expDate <= warningLimit)
                {
                    summary.ExpiringSoonCount++;
                }
            }
        }

        summary.CategoriesCount = categories.Count;
        return summary;
    }

    /// <summary>
    /// تحليل المخزون مجمّعاً حسب التصنيف (عدد الأصناف، إجمالي الكميات، إجمالي قيمة الشراء والبيع، والربح المتوقع).
    /// </summary>
    public DataTable GetCategoryAnalytics()
    {
        const string sql = @"
            SELECT Category,
                   COUNT(*) AS ProductsCount,
                   SUM(Quantity) AS TotalQuantity,
                   SUM(Quantity * PurchasePrice) AS TotalCostValue,
                   SUM(Quantity * SellingPrice) AS TotalSellingValue,
                   SUM(Quantity * (SellingPrice - PurchasePrice)) AS ExpectedProfit
            FROM Products
            GROUP BY Category
            ORDER BY SUM(Quantity * SellingPrice) DESC";

        return ExecuteDataTable(sql, null, "تعذر جلب تحليلات المخزون حسب التصنيف.");
    }

    // -------------------------------------------------------------------------
    // 6. دوال متابعة تواريخ الصلاحية (Student 2: عماد عماد السيد)
    // -------------------------------------------------------------------------

    /// <summary>
    /// جلب الأصناف المنتهية الصلاحية فقط (تاريخ الانتهاء أقدم من اليوم).
    /// </summary>
    public DataTable GetExpiredProducts()
    {
        const string sql = @"
            SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                   AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
            FROM Products
            WHERE ExpirationDate IS NOT NULL AND ExpirationDate < ?
            ORDER BY ExpirationDate ASC";

        var param = new OleDbParameter("Today", OleDbType.Date) { Value = DateTime.Today };
        return ExecuteDataTable(sql, new[] { param }, "تعذر جلب الأصناف منتهية الصلاحية.");
    }

    /// <summary>
    /// جلب الأصناف القريبة من انتهاء الصلاحية خلال عدد الأيام المحدد (افتراضياً 30 يوماً).
    /// </summary>
    public DataTable GetExpiringSoonProducts(int warningDays = 30)
    {
        if (warningDays < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(warningDays), "عدد أيام التنبيه يجب أن يكون صفراً أو أكبر.");
        }

        const string sql = @"
            SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                   AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
            FROM Products
            WHERE ExpirationDate IS NOT NULL
              AND ExpirationDate >= ?
              AND ExpirationDate <= ?
            ORDER BY ExpirationDate ASC";

        var parameters = new[]
        {
            new OleDbParameter("Today", OleDbType.Date) { Value = DateTime.Today },
            new OleDbParameter("WarningLimit", OleDbType.Date) { Value = DateTime.Today.AddDays(warningDays) }
        };

        return ExecuteDataTable(sql, parameters, "تعذر جلب الأصناف القريبة من انتهاء الصلاحية.");
    }

    /// <summary>
    /// جلب جميع الأصناف التي لها تنبيه صلاحية (منتهية أو قريبة من الانتهاء خلال warningDays يوماً).
    /// </summary>
    public DataTable GetExpirationAlertProducts(int warningDays = 30)
    {
        if (warningDays < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(warningDays), "عدد أيام التنبيه يجب أن يكون صفراً أو أكبر.");
        }

        const string sql = @"
            SELECT ProductID, ProductName, Category, Quantity, PurchasePrice, SellingPrice,
                   AdditionDate, ExpirationDate, ProductStatus, MinStockLevel
            FROM Products
            WHERE ExpirationDate IS NOT NULL AND ExpirationDate <= ?
            ORDER BY ExpirationDate ASC";

        var param = new OleDbParameter("WarningLimit", OleDbType.Date) { Value = DateTime.Today.AddDays(warningDays) };
        return ExecuteDataTable(sql, new[] { param }, "تعذر جلب تنبيهات انتهاء الصلاحية.");
    }

    // -------------------------------------------------------------------------
    // 7. دوال مساعدة داخلية
    // -------------------------------------------------------------------------

    /// <summary>
    /// تنفيذ استعلام SELECT وإرجاع النتيجة داخل DataTable مع معالجة الأخطاء.
    /// </summary>
    private DataTable ExecuteDataTable(string sql, OleDbParameter[]? parameters, string errorMessage)
    {
        try
        {
            using var connection = CreateConnection();
            using var command = new OleDbCommand(sql, connection);
            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            using var adapter = new OleDbDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        catch (OleDbException ex)
        {
            throw new InvalidOperationException($"{errorMessage}\nالتفاصيل: {ex.Message}", ex);
        }
    }

    private static OleDbParameter CreateTextParam(string name, string value, int maxLength)
    {
        return new OleDbParameter(name, OleDbType.VarWChar, maxLength) { Value = value };
    }

    /// <summary>
    /// تحويل صف من جدول Products إلى كائن Product.
    /// </summary>
    public static Product MapRowToProduct(DataRow row)
    {
        return new Product
        {
            ProductID = row["ProductID"]?.ToString() ?? string.Empty,
            ProductName = row["ProductName"]?.ToString() ?? string.Empty,
            Category = row["Category"]?.ToString() ?? string.Empty,
            Quantity = Convert.ToInt32(row["Quantity"]),
            PurchasePrice = Convert.ToDecimal(row["PurchasePrice"]),
            SellingPrice = Convert.ToDecimal(row["SellingPrice"]),
            AdditionDate = Convert.ToDateTime(row["AdditionDate"]).Date,
            ExpirationDate = row["ExpirationDate"] == DBNull.Value
                ? null
                : Convert.ToDateTime(row["ExpirationDate"]).Date,
            ProductStatus = row["ProductStatus"]?.ToString() ?? string.Empty,
            MinStockLevel = row.Table.Columns.Contains("MinStockLevel") && row["MinStockLevel"] != DBNull.Value
                ? Convert.ToInt32(row["MinStockLevel"])
                : 10
        };
    }

    /// <summary>
    /// التحقق المنطقي الأساسي من بيانات الصنف قبل الإدراج أو التحديث.
    /// </summary>
    private static void ValidateProduct(Product product)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));
        if (string.IsNullOrWhiteSpace(product.ProductID))
            throw new ArgumentException("رقم الصنف مطلوب.", nameof(product));
        if (string.IsNullOrWhiteSpace(product.ProductName))
            throw new ArgumentException("اسم الصنف مطلوب.", nameof(product));
        if (string.IsNullOrWhiteSpace(product.Category))
            throw new ArgumentException("التصنيف مطلوب.", nameof(product));
        if (product.Quantity < 0)
            throw new ArgumentException("الكمية لا يمكن أن تكون سالبة.", nameof(product));
        if (product.PurchasePrice < 0 || product.SellingPrice < 0)
            throw new ArgumentException("الأسعار لا يمكن أن تكون سالبة.", nameof(product));
        if (product.MinStockLevel < 0)
            throw new ArgumentException("الحد الأدنى للمخزون لا يمكن أن يكون سالباً.", nameof(product));
        if (string.IsNullOrWhiteSpace(product.ProductStatus))
            throw new ArgumentException("حالة الصنف مطلوبة.", nameof(product));
    }
}
