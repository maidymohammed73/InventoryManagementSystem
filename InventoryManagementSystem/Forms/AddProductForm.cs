using InventoryManagementSystem.Data;
using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

/// <summary>
/// واجهة إضافة صنف جديد (Add Product Form).
/// المسؤول: الطالب الأول – محمد مجدي الديراوي.
/// المرحلة السادسة: التحقق من صحة المدخلات والحفظ الفعلي عبر DatabaseHelper.
/// </summary>
public partial class AddProductForm : Form
{
    private readonly DatabaseHelper _db;

    /// <summary>رقم الصنف الذي تم حفظه بنجاح لتحديده في الجدول الرئيسي.</summary>
    public string? SavedProductId { get; private set; }

    public AddProductForm() : this(new DatabaseHelper())
    {
    }

    public AddProductForm(DatabaseHelper db)
    {
        _db = db;
        InitializeComponent();
        ApplyTheme();
        LoadPresetLists();
        WireEvents();
    }

    private void ApplyTheme()
    {
        ThemeHelper.ApplyFormDefaults(this, "إضافة صنف جديد");
        ThemeHelper.StyleTextBox(txtProductId);
        ThemeHelper.StyleTextBox(txtProductName);
        ThemeHelper.StyleComboBox(cmbCategory);
        ThemeHelper.StyleComboBox(cmbStatus);
        ThemeHelper.StyleNumericUpDown(nudQuantity);
        ThemeHelper.StyleNumericUpDown(nudMinStock);
        ThemeHelper.StyleNumericUpDown(nudPurchasePrice);
        ThemeHelper.StyleNumericUpDown(nudSellingPrice);
        ThemeHelper.StyleButton(btnSave, ButtonVariant.Primary);
        ThemeHelper.StyleButton(btnClear, ButtonVariant.Outline);
        ThemeHelper.StyleButton(btnCancel, ButtonVariant.Outline);
    }

    private void WireEvents()
    {
        btnSave.Click += btnSave_Click;
        btnClear.Click += btnClear_Click;
    }

    private void LoadPresetLists()
    {
        var categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "مواد غذائية",
            "مشروبات",
            "منتجات ألبان",
            "منظفات",
            "قرطاسية",
            "إلكترونيات"
        };

        try
        {
            foreach (var cat in _db.GetDistinctCategories())
            {
                categories.Add(cat);
            }
        }
        catch
        {
            // نكتفي بالتصنيفات الافتراضية إن تعذر الجلب المسبق
        }

        cmbCategory.Items.Clear();
        foreach (var cat in categories.OrderBy(c => c))
        {
            cmbCategory.Items.Add(cat);
        }

        cmbStatus.Items.Clear();
        cmbStatus.Items.AddRange(new object[]
        {
            "متوفر",
            "مخزون منخفض",
            "نفذت الكمية",
            "قريب من الانتهاء",
            "منتهي الصلاحية",
            "غير نشط"
        });
        cmbStatus.SelectedIndex = 0;
    }

    private void chkHasExpiration_CheckedChanged(object? sender, EventArgs e)
    {
        dtpExpirationDate.Enabled = chkHasExpiration.Checked;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        ResetValidationMessage();

        var productId = txtProductId.Text.Trim();
        var productName = txtProductName.Text.Trim();
        var category = cmbCategory.Text.Trim();
        var status = cmbStatus.SelectedItem?.ToString() ?? string.Empty;

        if (string.IsNullOrEmpty(productId))
        {
            ShowValidationError("يرجى إدخال رقم الصنف.");
            txtProductId.Focus();
            return;
        }

        if (string.IsNullOrEmpty(productName))
        {
            ShowValidationError("يرجى إدخال اسم الصنف.");
            txtProductName.Focus();
            return;
        }

        if (string.IsNullOrEmpty(category))
        {
            ShowValidationError("يرجى اختيار التصنيف أو كتابته.");
            cmbCategory.Focus();
            return;
        }

        if (string.IsNullOrEmpty(status))
        {
            ShowValidationError("يرجى اختيار حالة الصنف.");
            cmbStatus.Focus();
            return;
        }

        if (chkHasExpiration.Checked && dtpExpirationDate.Value.Date < dtpAdditionDate.Value.Date)
        {
            ShowValidationError("تاريخ الصلاحية لا يمكن أن يكون قبل تاريخ الإضافة.");
            dtpExpirationDate.Focus();
            return;
        }

        if (nudSellingPrice.Value < nudPurchasePrice.Value)
        {
            var confirmLoss = MessageBox.Show(
                "سعر البيع أقل من سعر الشراء (قد يسبب خسارة). هل تريد المتابعة والحفظ؟",
                "تنبيه التسعير",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

            if (confirmLoss != DialogResult.Yes)
            {
                nudSellingPrice.Focus();
                return;
            }
        }

        try
        {
            if (_db.ProductExists(productId))
            {
                ShowValidationError($"رقم الصنف ({productId}) مستخدم مسبقاً. يرجى إدخال رقم آخر.");
                txtProductId.Focus();
                txtProductId.SelectAll();
                return;
            }

            var product = new Product
            {
                ProductID = productId,
                ProductName = productName,
                Category = category,
                Quantity = Convert.ToInt32(nudQuantity.Value),
                MinStockLevel = Convert.ToInt32(nudMinStock.Value),
                PurchasePrice = nudPurchasePrice.Value,
                SellingPrice = nudSellingPrice.Value,
                AdditionDate = dtpAdditionDate.Value.Date,
                ExpirationDate = chkHasExpiration.Checked ? dtpExpirationDate.Value.Date : null,
                ProductStatus = status
            };

            if (_db.AddProduct(product))
            {
                SavedProductId = product.ProductID;
                MessageBox.Show(
                    $"تم إضافة الصنف ({product.ProductName}) بنجاح.",
                    "تم الحفظ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowValidationError("لم يتم حفظ الصنف. يرجى المحاولة مرة أخرى.");
            }
        }
        catch (Exception ex)
        {
            ShowValidationError(ex.Message);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        txtProductId.Clear();
        txtProductName.Clear();
        cmbCategory.Text = string.Empty;
        cmbStatus.SelectedIndex = 0;
        nudQuantity.Value = 0;
        nudMinStock.Value = 10;
        nudPurchasePrice.Value = 0;
        nudSellingPrice.Value = 0;
        dtpAdditionDate.Value = DateTime.Today;
        chkHasExpiration.Checked = true;
        dtpExpirationDate.Value = DateTime.Today.AddMonths(6);
        ResetValidationMessage();
        txtProductId.Focus();
    }

    private void ShowValidationError(string message)
    {
        lblValidation.Text = message;
        lblValidation.ForeColor = ThemeHelper.DangerRed;
    }

    private void ResetValidationMessage()
    {
        lblValidation.Text = "* الحقول التي تحمل نجمة إلزامية. إذا كان الصنف غير قابل للتلف ألغِ خيار (له صلاحية).";
        lblValidation.ForeColor = ThemeHelper.TextMuted;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
