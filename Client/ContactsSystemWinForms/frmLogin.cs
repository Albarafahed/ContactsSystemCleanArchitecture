
using System.Net;
using ContactsSystemWinForms.UI;

namespace ContactsSystemWinForms;

public partial class frmLogin : Form
{
    private readonly AuthApiClient _auth;

    private readonly System.Windows.Forms.Timer _rateLimitTimer = new()
    {
        Interval = 1000
    };

    private DateTimeOffset _rateLimitUntilUtc;
    private bool _isRateLimited;
    private bool _isBusy;

    public frmLogin() : this(null!)
    {
    }

    public frmLogin(AuthApiClient auth)
    {
        _auth = auth;

        InitializeComponent();

        _rateLimitTimer.Tick += RateLimitTimer_Tick;
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);

        if (_auth is null)
            return;

        // Check the API rate-limit status whenever the form opens.
        await RefreshRateLimitStatusAsync();
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        if (_auth is null || _isRateLimited || _isBusy)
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
        catch (ApiException ex)
        {
            lblError.Text = ex.Message;

            if (ex.StatusCode == HttpStatusCode.TooManyRequests)
            {
                if (ex.RetryAfter is TimeSpan retryAfter
                    && retryAfter > TimeSpan.Zero)
                {
                    StartRateLimit(retryAfter);
                }
                else
                {
                    // Retry-After was unavailable.
                    // Ask the API for the current block status.
                    await RefreshRateLimitStatusAsync();

                    if (!_isRateLimited)
                    {
                        lblError.Text =
                            "Too many login attempts. Please try again later.";
                    }
                }
            }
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
            if (!IsDisposed && !Disposing)
                SetBusy(false);
        }
    }

    private async Task RefreshRateLimitStatusAsync()
    {
        if (_auth is null)
            return;

        try
        {
            var status = await _auth.GetLoginRateLimitStatusAsync();

            if (IsDisposed || Disposing)
                return;

            if (status.IsBlocked && status.RetryAfterSeconds > 0)
            {
                StartRateLimit(
                    TimeSpan.FromSeconds(status.RetryAfterSeconds));
            }
            else
            {
                StopRateLimit();
            }
        }
        catch (Exception ex) when (
            ex is HttpRequestException
            or TaskCanceledException
            or ApiException)
        {
            // Fail open in the UI.
            // The API remains responsible for enforcing the limit.
            if (!IsDisposed && !Disposing)
            {
                lblError.Text =
                    "Could not check the login limit. You can still try to sign in.";
            }
        }
    }

    private void SetBusy(bool busy)
    {
        _isBusy = busy;

        txtEmail.Enabled = !busy;
        txtPassword.Enabled = !busy;

        btnLogin.Enabled = !busy && !_isRateLimited;

        UseWaitCursor = busy;
    }

    private void StartRateLimit(TimeSpan retryAfter)
    {
        if (retryAfter <= TimeSpan.Zero)
            return;

        _isRateLimited = true;

        _rateLimitUntilUtc = DateTimeOffset.UtcNow.Add(retryAfter);

        btnLogin.Enabled = false;

        UpdateCountdown();

        _rateLimitTimer.Start();
    }

    private void RateLimitTimer_Tick(object? sender, EventArgs e)
    {
        UpdateCountdown();
    }

    private void UpdateCountdown()
    {
        var remaining = _rateLimitUntilUtc - DateTimeOffset.UtcNow;

        if (remaining <= TimeSpan.Zero)
        {
            StopRateLimit();
            return;
        }

        var totalSeconds = (int)Math.Ceiling(remaining.TotalSeconds);

        var minutes = totalSeconds / 60;
        var seconds = totalSeconds % 60;

        lblCountdown.Text =
            $"You can try again in {minutes:D2}:{seconds:D2}";
    }

    private void StopRateLimit()
    {
        _rateLimitTimer.Stop();

        _isRateLimited = false;

        lblCountdown.Text = string.Empty;

        btnLogin.Enabled = !_isBusy;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _rateLimitTimer.Stop();
        _rateLimitTimer.Dispose();

        base.OnFormClosed(e);
    }
}
