using InventoryManagementSystem.Data;
using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

/// <summary>
/// واجهة تعديل وحذف صنف (Edit Product Form).
/// المسؤول: الطالب الثاني – عماد عماد السيد.
/// المرحلة السادسة: تحميل بيانات الصنف تلقائياً وتنفيذ التعديل والحذف مع التأكيد عبر DatabaseHelper.
/// </summary>
public partial class EditProductForm : Form
{
    private readonly DatabaseHelper _db;
    private readonly string _productId;

    /// <summary>هل انتهت النافذة بحذف الصنف؟</summary>
    public bool WasDeleted { get; private set; }

    public EditProductForm() : this(new DatabaseHelper(), string.Empty)
    {
    }

    public EditProductForm(DatabaseHelper db, string productId)
    {
        _db = db;
        _productId = productId;
        InitializeComponent();
        ApplyTheme();
        LoadPresetLists();
        WireEvents();
    }

    private void ApplyTheme()
    {
        ThemeHelper.ApplyFormDefaults(this, "تعديل وحذف بيانات الصنف");
        // رقم الصنف للقراءة فقط لحماية المفتاح الأساسي
        ThemeHelper.StyleTextBox(txtProductId, readOnly: true);
        ThemeHelper.StyleTextBox(txtProductName);
        ThemeHelper.StyleComboBox(cmbCategory);
        ThemeHelper.StyleComboBox(cmbStatus);
        ThemeHelper.StyleNumericUpDown(nudQuantity);
        ThemeHelper.StyleNumericUpDown(nudMinStock);
        ThemeHelper.StyleNumericUpDown(nudPurchasePrice);
        ThemeHelper.StyleNumericUpDown(nudSellingPrice);
        ThemeHelper.StyleButton(btnUpdate, ButtonVariant.Primary);
        ThemeHelper.StyleButton(btnDelete, ButtonVariant.Danger);
        ThemeHelper.StyleButton(btnCancel, ButtonVariant.Outline);
    }

    private void WireEvents()
    {
        Load += EditProductForm_Load;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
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
            // نكتفي بالتصنيفات الافتراضية عند تعذر الجلب المسبق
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

    private void EditProductForm_Load(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_productId))
        {
            return;
        }

        try
        {
            var product = _db.GetProductById(_productId);
            if (product == null)
            {
                MessageBox.Show(
                    "لم يتم العثور على الصنف المحدد في قاعدة البيانات.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                Close();
                return;
            }

            txtProductId.Text = product.ProductID;
            txtProductName.Text = product.ProductName;
            cmbCategory.Text = product.Category;
            nudQuantity.Value = Math.Clamp(product.Quantity, nudQuantity.Minimum, nudQuantity.Maximum);
            nudMinStock.Value = Math.Clamp(product.MinStockLevel, nudMinStock.Minimum, nudMinStock.Maximum);
            nudPurchasePrice.Value = Math.Clamp(product.PurchasePrice, nudPurchasePrice.Minimum, nudPurchasePrice.Maximum);
            nudSellingPrice.Value = Math.Clamp(product.SellingPrice, nudSellingPrice.Minimum, nudSellingPrice.Maximum);
            dtpAdditionDate.Value = product.AdditionDate;

            if (product.ExpirationDate.HasValue)
            {
                chkHasExpiration.Checked = true;
                dtpExpirationDate.Enabled = true;
                dtpExpirationDate.Value = product.ExpirationDate.Value;
            }
            else
            {
                chkHasExpiration.Checked = false;
                dtpExpirationDate.Enabled = false;
            }

            if (cmbStatus.Items.Contains(product.ProductStatus))
            {
                cmbStatus.SelectedItem = product.ProductStatus;
            }
            else
            {
                cmbStatus.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            ShowValidationError(ex.Message);
        }
    }

    private void chkHasExpiration_CheckedChanged(object? sender, EventArgs e)
    {
        dtpExpirationDate.Enabled = chkHasExpiration.Checked;
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        ResetValidationMessage();

        var productName = txtProductName.Text.Trim();
        var category = cmbCategory.Text.Trim();
        var status = cmbStatus.SelectedItem?.ToString() ?? string.Empty;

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
                "سعر البيع أقل من سعر الشراء (قد يسبب خسارة). هل تريد متابعة التعديل؟",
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
            var updated = new Product
            {
                ProductID = txtProductId.Text.Trim(),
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

            if (_db.UpdateProduct(updated))
            {
                WasDeleted = false;
                MessageBox.Show(
                    $"تم تحديث بيانات الصنف ({updated.ProductName}) بنجاح.",
                    "تم التعديل",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowValidationError("لم يتم تعديل أي سجل. تأكد من وجود الصنف.");
            }
        }
        catch (Exception ex)
        {
            ShowValidationError(ex.Message);
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        var id = txtProductId.Text.Trim();
        var name = txtProductName.Text.Trim();

        var confirm = MessageBox.Show(
            $"هل أنت متأكد من حذف الصنف التالي نهائياً؟\n\nرقم الصنف: {id}\nاسم الصنف: {name}",
            "تأكيد الحذف",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2,
            MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (_db.DeleteProduct(id))
            {
                WasDeleted = true;
                MessageBox.Show(
                    $"تم حذف الصنف ({name}) بنجاح.",
                    "تم الحذف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowValidationError("لم يتم العثور على الصنف لحذفه.");
            }
        }
        catch (Exception ex)
        {
            ShowValidationError(ex.Message);
        }
    }

    private void ShowValidationError(string message)
    {
        lblValidation.Text = message;
        lblValidation.ForeColor = ThemeHelper.DangerRed;
    }

    private void ResetValidationMessage()
    {
        lblValidation.Text = "ملاحظة: عملية الحذف نهائية وتظهر رسالة تأكيد قبل حذف الصنف من قاعدة البيانات.";
        lblValidation.ForeColor = ThemeHelper.TextMuted;
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
