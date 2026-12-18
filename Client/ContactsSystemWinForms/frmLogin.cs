
using ContactsSystemWinForms.UI;

namespace ContactsSystemWinForms;

public partial class frmLogin : Form
{
    private readonly AuthApiClient _auth;

    public frmLogin() : this(null!)
    {
    }

    public frmLogin(AuthApiClient auth)
    {
        _auth = auth;
        InitializeComponent();
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (_auth is null)
            return;

        lblError.Text = string.Empty;

        var email = txtEmail.Text.Trim();
        var password = txtPassword.Text;

        if (email.Length == 0 || password.Length == 0)
        {
            lblError.Text = "Email and password are required.";
            return;
        }

        SetBusy(true);

        try
        {
            await _auth.LoginAsync(email, password);
            DialogResult = DialogResult.OK;
        }
        catch (TaskCanceledException)
        {
            lblError.Text =
                "The server did not respond in time. Check that the API is running.";
        }
        catch (HttpRequestException)
        {
            lblError.Text =
                "Cannot reach the API. Check the server address in appsettings.json.";
        }
        catch (Exception ex)
        {
            lblError.Text = ex.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnLogin.Enabled = !busy;
        txtEmail.Enabled = !busy;
        txtPassword.Enabled = !busy;
        UseWaitCursor = busy;
    }
}
