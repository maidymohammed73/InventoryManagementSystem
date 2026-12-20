using InventoryManagementSystem.Data;
using InventoryManagementSystem.UI;

namespace InventoryManagementSystem.Forms;

/// <summary>
/// واجهة تسجيل الدخول (Login Form).
/// المسؤول: الطالب الأول – محمد مجدي الديراوي.
/// المرحلة السادسة: ربط التحقق من جدول Users عبر DatabaseHelper (SHA-256 + Salt).
/// </summary>
public partial class LoginForm : Form
{
    private readonly DatabaseHelper _db;

    public LoginForm() : this(new DatabaseHelper())
    {
    }

    public LoginForm(DatabaseHelper db)
    {
        _db = db;
        InitializeComponent();
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        ThemeHelper.ApplyFormDefaults(this, "تسجيل الدخول – نظام إدارة المخزن");
        ThemeHelper.StyleTextBox(txtUsername);
        ThemeHelper.StyleTextBox(txtPassword);
        ThemeHelper.StyleButton(btnLogin, ButtonVariant.Primary);
        ThemeHelper.StyleButton(btnExit, ButtonVariant.Outline);
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        var username = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrEmpty(username))
        {
            ShowError("يرجى إدخال اسم المستخدم.");
            txtUsername.Focus();
            return;
        }

        if (string.IsNullOrEmpty(password))
        {
            ShowError("يرجى إدخال كلمة المرور.");
            txtPassword.Focus();
            return;
        }

        try
        {
            var user = _db.AuthenticateUser(username, password);
            if (user == null)
            {
                ShowError("اسم المستخدم أو كلمة المرور غير صحيحة.");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // فتح الواجهة الرئيسية وإخفاء شاشة الدخول مؤقتاً
            using var mainForm = new MainForm(_db, user);
            Hide();
            var result = mainForm.ShowDialog();

            if (result == DialogResult.Retry)
            {
                // تسجيل خروج المستخدم وإعادة عرض شاشة الدخول
                txtPassword.Clear();
                chkShowPassword.Checked = false;
                lblError.Visible = false;
                Show();
                txtPassword.Focus();
            }
            else
            {
                Close();
            }
        }
        catch (Exception ex)
        {
            ShowError("حدث خطأ أثناء الاتصال بقاعدة البيانات.");
            MessageBox.Show(
                ex.Message,
                "خطأ في تسجيل الدخول",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
