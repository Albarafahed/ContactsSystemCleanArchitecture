using System.Net.Http.Json;

namespace ContactsSystemWinForms;

/// <summary>
/// Holds the signed-in session. Refresh tokens rotate on every use, and the server treats
/// reuse of an old one as theft, so refreshes are serialized and skipped if another request already rotated the token.
/// </summary>
public sealed class SessionStore : IDisposable
{
    private readonly HttpClient _plain;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private string? _accessToken;
    private string? _refreshToken;

    public SessionStore(Uri baseAddress)
    {
        _plain = new HttpClient { BaseAddress = baseAddress, Timeout = TimeSpan.FromSeconds(15) };
    }

    public string? AccessToken => _accessToken;
    public string? RefreshToken => _refreshToken;
    public UserDto? CurrentUser { get; private set; }
    public bool IsSignedIn => !string.IsNullOrEmpty(_accessToken);

    public void SetSession(AuthResponseDto auth)
    {
        _accessToken = auth.AccessToken;
        _refreshToken = auth.RefreshToken;
        CurrentUser = auth.User;
    }

    public void Clear()
    {
        _accessToken = null;
        _refreshToken = null;
        CurrentUser = null;
    }

    /// <summary>Returns true if a valid access token is available afterwards.</summary>
    public async Task<bool> RefreshIfStaleAsync(string? staleAccessToken, CancellationToken ct)
    {
        await _refreshLock.WaitAsync(ct);
        try
        {
            if (!string.IsNullOrEmpty(_accessToken) && _accessToken != staleAccessToken)
                return true;

            if (string.IsNullOrEmpty(_refreshToken))
            {
                Clear();
                return false;
            }

            using var response = await _plain.PostAsJsonAsync(
                "api/Auth/Refresh", new RefreshTokenRequest { RefreshToken = _refreshToken }, ct);

            if (!response.IsSuccessStatusCode)
            {
                Clear();
                return false;
            }

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>(ct);
            if (auth is null)
            {
                Clear();
                return false;
            }

            SetSession(auth);
            return true;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    public void Dispose()
    {
        _plain.Dispose();
        _refreshLock.Dispose();
    }
}
