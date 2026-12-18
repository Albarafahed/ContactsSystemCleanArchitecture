
using System.Net;

namespace ContactsSystemWinForms;

public partial class frmRegister : Form
{
    private readonly AuthApiClient _auth;

    public UserDto? CreatedUser { get; private set; }

    public frmRegister(AuthApiClient auth, List<CountryDto> countries)
    {
        _auth = auth;

        InitializeComponent();

        _dtpDob.MinDate = new DateTime(1900, 1, 1);
        _dtpDob.MaxDate = DateTime.Today;
        _dtpDob.Value = DateTime.Today.AddYears(-18);

        _cbCountry.DataSource = countries;
        _cbCountry.DisplayMember = nameof(CountryDto.CountryName);
        _cbCountry.ValueMember = nameof(CountryDto.CountryId);

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        _lblError.Text = string.Empty;

        var required = new (string Value, string Name)[]
        {
            (_txtFirst.Text, "First name"),
            (_txtLast.Text, "Last name"),
            (_txtEmail.Text, "Email"),
            (_txtPassword.Text, "Password")
        };

        foreach (var (value, name) in required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _lblError.Text = $"{name} is required.";
                return;
            }
        }

        if (_cbCountry.SelectedValue is not int countryId)
        {
            _lblError.Text = "Please select a country.";
            return;
        }

        if (_txtPassword.Text != _txtConfirm.Text)
        {
            _lblError.Text = "Password and confirmation do not match.";
            _txtConfirm.Focus();
            return;
        }

        if (_txtPassword.Text.Length < 8)
        {
            _lblError.Text = "Password must contain at least 8 characters.";
            _txtPassword.Focus();
            return;
        }

        var request = new RegisterRequest
        {
            Contact = new SaveContactRequest
            {
                FirstName = _txtFirst.Text.Trim(),
                LastName = _txtLast.Text.Trim(),
                Email = _txtEmail.Text.Trim(),
                Phone = _txtPhone.Text.Trim(),
                Address = _txtAddress.Text.Trim(),
                DateOfBirth = _dtpDob.Value.Date,
                CountryId = countryId,
                ImagePath = null
            },
            Password = _txtPassword.Text,
            ConfirmPassword = _txtConfirm.Text
        };

        _btnSave.Enabled = false;
        _btnCancel.Enabled = false;
        _btnSave.Text = "Creating...";
        UseWaitCursor = true;

        try
        {
            // Keep the administrator's current session.
            CreatedUser = await _auth.RegisterAsync(request, signIn: false);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ApiException ex) when (
            ex.StatusCode == HttpStatusCode.TooManyRequests)
        {
            _lblError.Text =
                "Too many registrations. Please wait before trying again.";
        }
        catch (ApiException ex)
        {
            _lblError.Text = ex.Message;
        }
        catch (HttpRequestException)
        {
            _lblError.Text =
                "Cannot reach the API. Check that the server is running.";
        }
        finally
        {
            if (!IsDisposed)
            {
                _btnSave.Enabled = true;
                _btnCancel.Enabled = true;
                _btnSave.Text = "Create User";
                UseWaitCursor = false;
            }
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
