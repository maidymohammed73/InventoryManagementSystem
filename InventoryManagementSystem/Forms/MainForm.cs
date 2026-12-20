using System.Data;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

/// <summary>
/// الواجهة الرئيسية (Main Form) لعرض الأصناف والبحث الديناميكي والتنقل بين الشاشات.
/// المسؤول: الطالب الثاني – عماد عماد السيد.
/// المرحلة السادسة: ربط العرض والبحث وKPI والإضافة (Ctrl+N) والتعديل/الحذف عبر DatabaseHelper.
/// </summary>
public partial class MainForm : Form
{
    private readonly DatabaseHelper _db;
    private readonly UserInfo _currentUser;
    private readonly InventoryInsightsService _insights;
    private bool _startupAlertShown;

    public MainForm()
        : this(new DatabaseHelper(), new UserInfo { Username = "admin", FullName = "مدير النظام", Role = "Admin", IsActive = true })
    {
    }

    public MainForm(DatabaseHelper db, UserInfo currentUser)
    {
        _db = db;
        _currentUser = currentUser;
        _insights = new InventoryInsightsService(_db);
        InitializeComponent();
        ApplyTheme();
        ConfigureGridColumns();
        PopulateSearchColumns();
        WireEvents();

        lblCurrentUser.Text = $"المستخدم: {_currentUser.FullName}";
    }

    private void ApplyTheme()
    {
        ThemeHelper.ApplyFormDefaults(this, "نظام إدارة المخزن – جامعة الأقصى");
        ThemeHelper.StyleTextBox(txtSearch);
        ThemeHelper.StyleComboBox(cmbSearchColumn);
        ThemeHelper.StyleButton(btnAddProduct, ButtonVariant.Primary);
        ThemeHelper.StyleButton(btnEditProduct, ButtonVariant.Info);
        ThemeHelper.StyleButton(btnInsights, ButtonVariant.Warning);
        ThemeHelper.StyleButton(btnRefresh, ButtonVariant.Outline);
        ThemeHelper.StyleButton(btnLogout, ButtonVariant.Outline);
        ThemeHelper.StyleDataGridView(dgvProducts);
    }

    private void WireEvents()
    {
        Load += MainForm_Load;
        KeyDown += MainForm_KeyDown;
        txtSearch.TextChanged += txtSearch_TextChanged;
        cmbSearchColumn.SelectedIndexChanged += cmbSearchColumn_SelectedIndexChanged;
        btnRefresh.Click += btnRefresh_Click;
        btnAddProduct.Click += btnAddProduct_Click;
        btnEditProduct.Click += btnEditProduct_Click;
        btnInsights.Click += btnInsights_Click;
        btnLogout.Click += btnLogout_Click;
        dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
        dgvProducts.CellFormatting += dgvProducts_CellFormatting;
    }

    /// <summary>
    /// تهيئة أعمدة جدول عرض الأصناف بأسماء عربية واضحة ومتوافقة مع جدول Products.
    /// </summary>
    private void ConfigureGridColumns()
    {
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.Columns.Clear();

        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ProductID",
            DataPropertyName = "ProductID",
            HeaderText = "رقم الصنف",
            FillWeight = 85
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ProductName",
            DataPropertyName = "ProductName",
            HeaderText = "اسم الصنف",
            FillWeight = 165
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Category",
            DataPropertyName = "Category",
            HeaderText = "التصنيف",
            FillWeight = 100
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Quantity",
            DataPropertyName = "Quantity",
            HeaderText = "الكمية",
            FillWeight = 65
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PurchasePrice",
            DataPropertyName = "PurchasePrice",
            HeaderText = "سعر الشراء",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "SellingPrice",
            DataPropertyName = "SellingPrice",
            HeaderText = "سعر البيع",
            FillWeight = 85,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "AdditionDate",
            DataPropertyName = "AdditionDate",
            HeaderText = "تاريخ الإضافة",
            FillWeight = 95,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ExpirationDate",
            DataPropertyName = "ExpirationDate",
            HeaderText = "تاريخ الصلاحية",
            FillWeight = 98,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd", NullValue = "—" }
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ProductStatus",
            DataPropertyName = "ProductStatus",
            HeaderText = "حالة الصنف",
            FillWeight = 105
        });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "MinStockLevel",
            DataPropertyName = "MinStockLevel",
            HeaderText = "الحد الأدنى",
            FillWeight = 75
        });
    }

    private void PopulateSearchColumns()
    {
        cmbSearchColumn.Items.Clear();
        cmbSearchColumn.Items.AddRange(new object[]
        {
            "الكل",
            "رقم الصنف",
            "اسم الصنف",
            "التصنيف",
            "حالة الصنف"
        });
        cmbSearchColumn.SelectedIndex = 0;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        LoadProductsAndSummary();

        // إظهار تنبيه تلقائي بعد تسجيل الدخول عند وجود مخزون منخفض أو أصناف منتهية/قريبة الانتهاء
        if (!_startupAlertShown)
        {
            _startupAlertShown = true;
            BeginInvoke(new Action(CheckAndShowStartupAlert));
        }
    }

    private void CheckAndShowStartupAlert()
    {
        try
        {
            var alert = _insights.GetStartupAlertSummary(30);
            if (!alert.HasAlerts) return;

            var choice = MessageBox.Show(
                alert.BuildMessage(),
                "تنبيهات المخزن التلقائية",
                MessageBoxButtons.YesNo,
                alert.ExpiredCount > 0 || alert.OutOfStockCount > 0
                    ? MessageBoxIcon.Warning
                    : MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

            if (choice == DialogResult.Yes)
            {
                OpenInsightsDialog(alert.ExpiredCount > 0 ? 3 : 0);
            }
        }
        catch
        {
            // نتجاهل أخطاء التنبيه التلقائي إن ظهر خطأ تحميل مسبق
        }
    }

    /// <summary>
    /// تحميل الأصناف (أو نتائج البحث الحالية) وتحديث بطاقات KPI وشريط الحالة.
    /// </summary>
    public void LoadProductsAndSummary(string? selectProductId = null)
    {
        try
        {
            var selectedColumn = cmbSearchColumn.SelectedItem?.ToString() ?? "الكل";
            var keyword = txtSearch.Text.Trim();

            DataTable table = string.IsNullOrEmpty(keyword)
                ? _db.GetAllProducts()
                : _db.SearchProducts(selectedColumn, keyword);

            dgvProducts.DataSource = table;
            lblRecordCount.Text = $"عدد الأصناف: {table.Rows.Count}";

            var summary = _db.GetInventorySummary(30);
            lblKpiTotalProducts.Text = summary.TotalProductsCount.ToString("N0");
            lblKpiTotalUnits.Text = summary.TotalUnitsQuantity.ToString("N0");
            lblKpiLowStock.Text = summary.LowStockCount.ToString("N0");
            lblKpiExpiring.Text = (summary.ExpiredCount + summary.ExpiringSoonCount).ToString("N0");

            lblStatus.Text = string.IsNullOrEmpty(keyword)
                ? "تم تحميل البيانات بنجاح  |  انقر مرتين على أي صف للتعديل  |  Ctrl + N لإضافة صنف"
                : $"نتائج البحث حسب ({selectedColumn}) عن: \"{keyword}\" — {table.Rows.Count} نتيجة";

            if (!string.IsNullOrEmpty(selectProductId))
            {
                SelectRowByProductId(selectProductId);
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = "تعذر تحميل البيانات من قاعدة البيانات.";
            ShowMessage(ex.Message, "خطأ في تحميل البيانات", MessageBoxIcon.Error);
        }
    }

    private void SelectRowByProductId(string productId)
    {
        foreach (DataGridViewRow row in dgvProducts.Rows)
        {
            if (row.Cells["ProductID"].Value?.ToString() == productId)
            {
                row.Selected = true;
                dgvProducts.CurrentCell = row.Cells["ProductID"];
                break;
            }
        }
    }

    private string? GetSelectedProductId()
    {
        if (dgvProducts.CurrentRow == null || dgvProducts.CurrentRow.Index < 0)
        {
            return null;
        }
        return dgvProducts.CurrentRow.Cells["ProductID"].Value?.ToString();
    }

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        // تفعيل اختصار لوحة المفاتيح Ctrl + N لإضافة صنف جديد
        if (e.Control && e.KeyCode == Keys.N)
        {
            e.SuppressKeyPress = true;
            OpenAddProductDialog();
        }
        else if (e.KeyCode == Keys.F5)
        {
            e.SuppressKeyPress = true;
            LoadProductsAndSummary();
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        LoadProductsAndSummary();
    }

    private void cmbSearchColumn_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (IsHandleCreated && !string.IsNullOrWhiteSpace(txtSearch.Text))
        {
            LoadProductsAndSummary();
        }
    }

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        cmbSearchColumn.SelectedIndex = 0;
        LoadProductsAndSummary();
    }

    private void btnAddProduct_Click(object? sender, EventArgs e)
    {
        OpenAddProductDialog();
    }

    private void btnEditProduct_Click(object? sender, EventArgs e)
    {
        OpenEditProductDialog();
    }

    private void dgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        OpenEditProductDialog();
    }

    private void OpenAddProductDialog()
    {
        using var addForm = new AddProductForm(_db);
        if (addForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadProductsAndSummary(addForm.SavedProductId);
        }
    }

    private void OpenEditProductDialog()
    {
        var productId = GetSelectedProductId();
        if (string.IsNullOrEmpty(productId))
        {
            ShowMessage("يرجى تحديد صنف من الجدول أولاً.", "تنبيه", MessageBoxIcon.Information);
            return;
        }

        using var editForm = new EditProductForm(_db, productId);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            LoadProductsAndSummary(editForm.WasDeleted ? null : productId);
        }
    }

    private void btnInsights_Click(object? sender, EventArgs e)
    {
        OpenInsightsDialog(0);
    }

    private void OpenInsightsDialog(int initialTabIndex)
    {
        using var insightsForm = new InsightsForm(_db, initialTabIndex);
        insightsForm.ShowDialog(this);
        if (insightsForm.DataChanged)
        {
            LoadProductsAndSummary();
        }
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show(
            "هل تريد تسجيل الخروج والعودة إلى شاشة الدخول؟",
            "تأكيد تسجيل الخروج",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

        if (confirm == DialogResult.Yes)
        {
            DialogResult = DialogResult.Retry;
            Close();
        }
    }

    /// <summary>
    /// تلوين الصفوف بصرياً بشكل هادئ لتمييز الأصناف المنتهية والمنخفضة والقريبة من الانتهاء.
    /// </summary>
    private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvProducts.Rows[e.RowIndex];
        if (row.DataBoundItem is not DataRowView drv) return;

        var dataRow = drv.Row;
        var qty = Convert.ToInt32(dataRow["Quantity"]);
        var minStock = Convert.ToInt32(dataRow["MinStockLevel"]);
        DateTime? expDate = dataRow["ExpirationDate"] == DBNull.Value
            ? null
            : Convert.ToDateTime(dataRow["ExpirationDate"]).Date;

        var today = DateTime.Today;
        if (expDate.HasValue && expDate.Value < today)
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
            row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
        }
        else if (qty == 0)
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 228, 230);
            row.DefaultCellStyle.ForeColor = Color.FromArgb(159, 18, 57);
        }
        else if (expDate.HasValue && expDate.Value <= today.AddDays(30))
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 237, 213);
            row.DefaultCellStyle.ForeColor = Color.FromArgb(154, 52, 18);
        }
        else if (qty <= minStock)
        {
            row.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
            row.DefaultCellStyle.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }

    private static void ShowMessage(string message, string title, MessageBoxIcon icon)
    {
        MessageBox.Show(
            message,
            title,
            MessageBoxButtons.OK,
            icon,
            MessageBoxDefaultButton.Button1,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
    }
}
