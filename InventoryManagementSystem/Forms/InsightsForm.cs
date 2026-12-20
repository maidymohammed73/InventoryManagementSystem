using System.Data;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

/// <summary>
/// واجهة التحليلات والتنبيهات الذكية – تضم الإضافات الأربع للمشروع الثنائي:
/// • الطالب الأول (محمد مجدي الديراوي): (1) تنبيهات المخزون المنخفض | (2) تحليلات المخزون والرسم البياني.
/// • الطالب الثاني (عماد عماد السيد): (3) اقتراحات إعادة الطلب | (4) تنبيهات انتهاء الصلاحية.
/// </summary>
public partial class InsightsForm : Form
{
    private readonly DatabaseHelper _db;
    private readonly InventoryInsightsService _insights;

    /// <summary>هل تم تعديل أو حذف صنف من داخل شاشة التحليلات لتحديث الشاشة الرئيسية؟</summary>
    public bool DataChanged { get; private set; }

    public InsightsForm() : this(new DatabaseHelper())
    {
    }

    public InsightsForm(DatabaseHelper db, int initialTabIndex = 0)
    {
        _db = db;
        _insights = new InventoryInsightsService(_db);
        InitializeComponent();
        ApplyTheme();
        ConfigureGrids();
        WireEvents();

        if (initialTabIndex >= 0 && initialTabIndex < tabInsights.TabCount)
        {
            tabInsights.SelectedIndex = initialTabIndex;
        }
    }

    private void ApplyTheme()
    {
        ThemeHelper.ApplyFormDefaults(this, "التحليلات والتنبيهات الذكية – إضافات المشروع الثنائي");
        ThemeHelper.StyleButton(btnClose, ButtonVariant.Outline);
        ThemeHelper.StyleButton(btnRefreshAll, ButtonVariant.Primary);
        ThemeHelper.StyleButton(btnLowStockApply, ButtonVariant.Info);
        ThemeHelper.StyleButton(btnReorderApply, ButtonVariant.Info);
        ThemeHelper.StyleButton(btnExpiryApply, ButtonVariant.Info);

        ThemeHelper.StyleNumericUpDown(nudLowStockThreshold);
        ThemeHelper.StyleNumericUpDown(nudSafetyFactor);
        ThemeHelper.StyleNumericUpDown(nudWarningDays);

        ThemeHelper.StyleDataGridView(dgvLowStock);
        ThemeHelper.StyleDataGridView(dgvCategories);
        ThemeHelper.StyleDataGridView(dgvReorder);
        ThemeHelper.StyleDataGridView(dgvExpiry);
    }

    private void WireEvents()
    {
        Load += (_, _) => RefreshAllTabs();
        btnRefreshAll.Click += (_, _) => RefreshAllTabs();
        btnClose.Click += (_, _) => Close();

        chkUseCustomThreshold.CheckedChanged += (_, _) => nudLowStockThreshold.Enabled = chkUseCustomThreshold.Checked;
        btnLowStockApply.Click += (_, _) => LoadLowStockTab();
        btnReorderApply.Click += (_, _) => LoadReorderTab();
        btnExpiryApply.Click += (_, _) => LoadExpiryTab();

        dgvLowStock.CellFormatting += dgvLowStock_CellFormatting;
        dgvReorder.CellFormatting += dgvReorder_CellFormatting;
        dgvExpiry.CellFormatting += dgvExpiry_CellFormatting;

        dgvLowStock.CellDoubleClick += (s, e) => OpenEditFromGrid(dgvLowStock, e.RowIndex);
        dgvReorder.CellDoubleClick += (s, e) => OpenEditFromGrid(dgvReorder, e.RowIndex);
        dgvExpiry.CellDoubleClick += (s, e) => OpenEditFromGrid(dgvExpiry, e.RowIndex);
    }

    private void ConfigureGrids()
    {
        // --- Tab 1: Low Stock ---
        dgvLowStock.AutoGenerateColumns = false;
        dgvLowStock.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "ProductID", DataPropertyName = "ProductID", HeaderText = "رقم الصنف", FillWeight = 78 },
            new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "اسم الصنف", FillWeight = 160 },
            new DataGridViewTextBoxColumn { Name = "Category", DataPropertyName = "Category", HeaderText = "التصنيف", FillWeight = 95 },
            new DataGridViewTextBoxColumn { Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "الكمية الحالية", FillWeight = 78 },
            new DataGridViewTextBoxColumn { Name = "MinStockLevel", DataPropertyName = "MinStockLevel", HeaderText = "الحد الأدنى", FillWeight = 75 },
            new DataGridViewTextBoxColumn { Name = "Shortage", DataPropertyName = "Shortage", HeaderText = "مقدار العجز", FillWeight = 75 },
            new DataGridViewTextBoxColumn { Name = "Severity", DataPropertyName = "Severity", HeaderText = "مستوى الخطورة", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "ProductStatus", DataPropertyName = "ProductStatus", HeaderText = "الحالة المسجّلة", FillWeight = 95 }
        });

        // --- Tab 2: Category Analytics ---
        dgvCategories.AutoGenerateColumns = false;
        dgvCategories.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "Category", DataPropertyName = "Category", HeaderText = "التصنيف", FillWeight = 118 },
            new DataGridViewTextBoxColumn { Name = "ProductsCount", DataPropertyName = "ProductsCount", HeaderText = "الأصناف", FillWeight = 66 },
            new DataGridViewTextBoxColumn { Name = "TotalQuantity", DataPropertyName = "TotalQuantity", HeaderText = "الوحدات", FillWeight = 72 },
            new DataGridViewTextBoxColumn { Name = "TotalCostValue", DataPropertyName = "TotalCostValue", HeaderText = "قيمة الشراء", FillWeight = 96, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "TotalSellingValue", DataPropertyName = "TotalSellingValue", HeaderText = "قيمة البيع", FillWeight = 96, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "ExpectedProfit", DataPropertyName = "ExpectedProfit", HeaderText = "الربح المتوقع", FillWeight = 104, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } }
        });

        // --- Tab 3: Reorder Suggestions ---
        dgvReorder.AutoGenerateColumns = false;
        dgvReorder.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "ProductID", DataPropertyName = "ProductID", HeaderText = "رقم الصنف", FillWeight = 72 },
            new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "اسم الصنف", FillWeight = 148 },
            new DataGridViewTextBoxColumn { Name = "Category", DataPropertyName = "Category", HeaderText = "التصنيف", FillWeight = 88 },
            new DataGridViewTextBoxColumn { Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "المتوفر", FillWeight = 62 },
            new DataGridViewTextBoxColumn { Name = "MinStockLevel", DataPropertyName = "MinStockLevel", HeaderText = "الحد الأدنى", FillWeight = 68 },
            new DataGridViewTextBoxColumn { Name = "TargetQuantity", DataPropertyName = "TargetQuantity", HeaderText = "المستهدف", FillWeight = 68 },
            new DataGridViewTextBoxColumn { Name = "SuggestedOrderQty", DataPropertyName = "SuggestedOrderQty", HeaderText = "الكمية المقترحة", FillWeight = 82 },
            new DataGridViewTextBoxColumn { Name = "PurchasePrice", DataPropertyName = "PurchasePrice", HeaderText = "سعر الوحدة", FillWeight = 76, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "EstimatedCost", DataPropertyName = "EstimatedCost", HeaderText = "التكلفة التقديرية", FillWeight = 92, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } },
            new DataGridViewTextBoxColumn { Name = "Priority", DataPropertyName = "Priority", HeaderText = "الأولوية", FillWeight = 76 }
        });

        // --- Tab 4: Expiration Alerts ---
        dgvExpiry.AutoGenerateColumns = false;
        dgvExpiry.Columns.AddRange(new DataGridViewColumn[]
        {
            new DataGridViewTextBoxColumn { Name = "ProductID", DataPropertyName = "ProductID", HeaderText = "رقم الصنف", FillWeight = 72 },
            new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "اسم الصنف", FillWeight = 155 },
            new DataGridViewTextBoxColumn { Name = "Category", DataPropertyName = "Category", HeaderText = "التصنيف", FillWeight = 92 },
            new DataGridViewTextBoxColumn { Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "الكمية", FillWeight = 64 },
            new DataGridViewTextBoxColumn { Name = "ExpirationDate", DataPropertyName = "ExpirationDate", HeaderText = "تاريخ الصلاحية", FillWeight = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" } },
            new DataGridViewTextBoxColumn { Name = "DaysLabel", DataPropertyName = "DaysLabel", HeaderText = "المدة", FillWeight = 108 },
            new DataGridViewTextBoxColumn { Name = "AlertStatus", DataPropertyName = "AlertStatus", HeaderText = "تصنيف التنبيه", FillWeight = 105 },
            new DataGridViewTextBoxColumn { Name = "ValueAtRisk", DataPropertyName = "ValueAtRisk", HeaderText = "القيمة بالتكلفة", FillWeight = 88, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } }
        });
    }

    public void RefreshAllTabs()
    {
        try
        {
            LoadLowStockTab();
            LoadAnalyticsTab();
            LoadReorderTab();
            LoadExpiryTab();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "خطأ في تحميل التحليلات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    /// <summary>تحميل الإضافة (1): تنبيهات المخزون المنخفض (محمد مجدي الديراوي).</summary>
    public void LoadLowStockTab()
    {
        int? threshold = chkUseCustomThreshold.Checked ? Convert.ToInt32(nudLowStockThreshold.Value) : null;
        var table = _insights.GetSmartLowStockAlerts(threshold);
        dgvLowStock.DataSource = table;

        var criticalCount = table.AsEnumerable().Count(r => r["Severity"]?.ToString()?.Contains("حرج") == true);
        lblLowStockSummary.Text = table.Rows.Count == 0
            ? "ممتاز! لا توجد أصناف تحت الحد الأدنى للمخزون حالياً."
            : $"عدد الأصناف المنخفضة: {table.Rows.Count}   |   حالات حرجة (نفذت الكمية): {criticalCount}   |   انقر مرتين على أي صف لتعديله.";
        lblLowStockSummary.ForeColor = table.Rows.Count == 0 ? ThemeHelper.AccentGreen : ThemeHelper.DangerRed;
    }

    /// <summary>تحميل الإضافة (2): تحليلات المخزون والرسم البياني (محمد مجدي الديراوي).</summary>
    public void LoadAnalyticsTab()
    {
        var warningDays = Convert.ToInt32(nudWarningDays.Value);
        var (summary, categories) = _insights.GetInventoryAnalytics(warningDays);

        lblAnaProducts.Text = summary.TotalProductsCount.ToString("N0");
        lblAnaUnits.Text = summary.TotalUnitsQuantity.ToString("N0");
        lblAnaCategories.Text = summary.CategoriesCount.ToString("N0");
        lblAnaCost.Text = summary.TotalPurchaseValue.ToString("N2");
        lblAnaSell.Text = summary.TotalSellingValue.ToString("N2");
        lblAnaProfit.Text = summary.ExpectedProfit.ToString("N2");

        dgvCategories.DataSource = categories;

        var chartItems = categories.AsEnumerable().Select(r => new BarChartItem
        {
            Label = r["Category"]?.ToString() ?? string.Empty,
            CostValue = Convert.ToDecimal(r["TotalCostValue"]),
            SellingValue = Convert.ToDecimal(r["TotalSellingValue"])
        });
        barChartCategories.SetData(chartItems);
    }

    /// <summary>تحميل الإضافة (3): اقتراحات إعادة الطلب (عماد عماد السيد).</summary>
    public void LoadReorderTab()
    {
        var multiplier = Convert.ToDouble(nudSafetyFactor.Value);
        var res = _insights.GetReorderSuggestions(multiplier, chkReorderLowOnly.Checked);
        dgvReorder.DataSource = res.Table;

        lblReorderSummary.Text = res.ItemsCount == 0
            ? "لا توجد أصناف تحتاج إلى إعادة طلب وفق المعايير الحالية."
            : $"أصناف مقترحة للطلب: {res.ItemsCount}   |   إجمالي الوحدات المقترحة: {res.TotalSuggestedUnits:N0}   |   إجمالي التكلفة التقديرية: {res.TotalEstimatedCost:N2}";
        lblReorderSummary.ForeColor = res.ItemsCount == 0 ? ThemeHelper.AccentGreen : ThemeHelper.PrimaryDark;
    }

    /// <summary>تحميل الإضافة (4): تنبيهات انتهاء الصلاحية (عماد عماد السيد).</summary>
    public void LoadExpiryTab()
    {
        var warningDays = Convert.ToInt32(nudWarningDays.Value);
        var res = _insights.GetExpirationAlerts(warningDays, chkShowExpired.Checked, chkShowSoon.Checked);
        dgvExpiry.DataSource = res.Table;

        lblExpirySummary.Text = (res.ExpiredCount + res.ExpiringSoonCount) == 0
            ? $"لا توجد أصناف منتهية أو قريبة من الانتهاء خلال {warningDays} يوماً."
            : $"منتهية الصلاحية: {res.ExpiredCount}   |   قريبة من الانتهاء: {res.ExpiringSoonCount}   |   القيمة المعرّضة للخطر (بالتكلفة): {res.TotalValueAtRisk:N2}";
        lblExpirySummary.ForeColor = res.ExpiredCount > 0 ? ThemeHelper.DangerRed :
            (res.ExpiringSoonCount > 0 ? ThemeHelper.WarningAmber : ThemeHelper.AccentGreen);
    }

    private void OpenEditFromGrid(DataGridView grid, int rowIndex)
    {
        if (rowIndex < 0) return;
        var productId = grid.Rows[rowIndex].Cells["ProductID"].Value?.ToString();
        if (string.IsNullOrEmpty(productId)) return;

        using var editForm = new EditProductForm(_db, productId);
        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            DataChanged = true;
            RefreshAllTabs();
        }
    }

    private void dgvLowStock_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var severity = dgvLowStock.Rows[e.RowIndex].Cells["Severity"].Value?.ToString() ?? string.Empty;
        var rowStyle = dgvLowStock.Rows[e.RowIndex].DefaultCellStyle;

        if (severity.Contains("حرج"))
        {
            rowStyle.BackColor = Color.FromArgb(254, 226, 226);
            rowStyle.ForeColor = Color.FromArgb(153, 27, 27);
        }
        else if (severity == "مرتفع")
        {
            rowStyle.BackColor = Color.FromArgb(255, 237, 213);
            rowStyle.ForeColor = Color.FromArgb(154, 52, 18);
        }
        else
        {
            rowStyle.BackColor = Color.FromArgb(254, 243, 199);
            rowStyle.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }

    private void dgvReorder_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var priority = dgvReorder.Rows[e.RowIndex].Cells["Priority"].Value?.ToString() ?? string.Empty;
        var rowStyle = dgvReorder.Rows[e.RowIndex].DefaultCellStyle;

        if (priority == "عاجل جداً")
        {
            rowStyle.BackColor = Color.FromArgb(254, 226, 226);
            rowStyle.ForeColor = Color.FromArgb(153, 27, 27);
        }
        else if (priority == "عاجل")
        {
            rowStyle.BackColor = Color.FromArgb(255, 237, 213);
            rowStyle.ForeColor = Color.FromArgb(154, 52, 18);
        }
        else if (priority == "مرتفع")
        {
            rowStyle.BackColor = Color.FromArgb(254, 243, 199);
            rowStyle.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }

    private void dgvExpiry_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var status = dgvExpiry.Rows[e.RowIndex].Cells["AlertStatus"].Value?.ToString() ?? string.Empty;
        var rowStyle = dgvExpiry.Rows[e.RowIndex].DefaultCellStyle;

        if (status == "منتهي الصلاحية")
        {
            rowStyle.BackColor = Color.FromArgb(254, 226, 226);
            rowStyle.ForeColor = Color.FromArgb(153, 27, 27);
        }
        else if (status.Contains("اليوم") || status.Contains("عاجل"))
        {
            rowStyle.BackColor = Color.FromArgb(255, 237, 213);
            rowStyle.ForeColor = Color.FromArgb(154, 52, 18);
        }
        else
        {
            rowStyle.BackColor = Color.FromArgb(254, 243, 199);
            rowStyle.ForeColor = Color.FromArgb(146, 64, 14);
        }
    }
}
