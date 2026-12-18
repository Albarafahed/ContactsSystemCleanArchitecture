using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ContactsSystemWinForms;

public sealed class ContactDto
{
    public int ContactId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int CountryId { get; set; }
    public string? ImagePath { get; set; }
}

public sealed class SaveContactRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public int CountryId { get; set; }
    public string? ImagePath { get; set; }
}

public sealed class CountryDto
{
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string PhoneCode { get; set; } = string.Empty;
}

public sealed class UserDto
{
    public int UserId { get; set; }
    public int ContactId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class UserManagementDto
{
    public int UserId { get; set; }
    public int ContactId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public UserDto User { get; set; } = new();
}

public sealed class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public sealed class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public sealed class RegisterRequest
{
    public SaveContactRequest Contact { get; set; } = new();
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class UpdateUserRoleRequest
{
    public string Role { get; set; } = string.Empty;
}

public sealed class AuditLogDto
{
    public int AuditLogId { get; set; }
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string Outcome { get; set; } = string.Empty;
    public DateTime TimestampUtc { get; set; }
    public string? TraceId { get; set; }
}

public sealed class AuditLogPagedResultDto
{
    public List<AuditLogDto> Items { get; set; } = [];
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}

/// <summary>Thrown for any non-success response. <see cref="StatusCode"/> lets forms react to 403, 404 or 429.</summary>
public sealed class ApiException(
    HttpStatusCode statusCode,
    string message,
    TimeSpan? retryAfter = null) : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;

    public TimeSpan? RetryAfter { get; } = retryAfter;
}


public sealed class AuthApiClient(HttpClient http, SessionStore session)
{
    public sealed class LoginRateLimitStatusDto
    {
        public bool IsBlocked { get; set; }

        public int RetryAfterSeconds { get; set; }
    }
    public async Task<UserDto> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/Auth/Login",
            new LoginRequest { Email = email, Password = password }, ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>(ct)
            ?? throw new InvalidOperationException("The server returned an empty login response.");
        session.SetSession(auth);
        return auth.User;
    }

    /// <summary>
    /// Creates an account. With signIn = false (admin screens) the returned tokens are revoked
    /// so the current administrator's session is not replaced.
    /// </summary>
    public async Task<UserDto> RegisterAsync(RegisterRequest request, bool signIn, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("api/Auth/Register", request, ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>(ct)
            ?? throw new InvalidOperationException("The server returned an empty register response.");

        if (signIn)
            session.SetSession(auth);
        else
            await RevokeQuietlyAsync(auth.RefreshToken, ct);

        return auth.User;
    }

    /// <summary>Revokes the refresh token on the server (best effort), then clears the local session.</summary>
    public async Task LogoutAsync(CancellationToken ct = default)
    {
        await RevokeQuietlyAsync(session.RefreshToken, ct);
        session.Clear();
    }

    private async Task RevokeQuietlyAsync(string? refreshToken, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(refreshToken)) return;
        try
        {
            using var _ = await http.PostAsJsonAsync("api/Auth/Logout",
                new RefreshTokenRequest { RefreshToken = refreshToken }, ct);
        }
        catch (HttpRequestException)
        {
            // Server unreachable: nothing more we can do; the token expires on its own.
        }
    }

    public async Task<LoginRateLimitStatusDto>
    GetLoginRateLimitStatusAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync(
            "api/Auth/LoginRateLimitStatus",
            ct);

        await ApiErrors.EnsureSuccessAsync(response, ct);

        return await response.Content
            .ReadFromJsonAsync<LoginRateLimitStatusDto>(ct)
            ?? new LoginRateLimitStatusDto();
    }
}

public sealed class ContactsApiClient(HttpClient http)
{
    public async Task<List<ContactDto>> GetAllAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/Contacts/All", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return [];
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<ContactDto>>(ct) ?? [];
    }

    /// <summary>Returns null when the contact does not exist.</summary>
    public async Task<ContactDto?> GetAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/Contacts/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<ContactDto>(ct);
    }

    public async Task<ContactDto?> SaveAsync(ContactDto value, CancellationToken ct = default)
    {
        using var response = value.ContactId == 0
            ? await http.PostAsJsonAsync("api/Contacts", value, ct)
            : await http.PutAsJsonAsync($"api/Contacts/{value.ContactId}", value, ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<ContactDto>(ct);
    }

    /// <summary>Returns false when the contact does not exist; throws on other failures.</summary>
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.DeleteAsync($"api/Contacts/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return false;
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return true;
    }
}

public sealed class CountriesApiClient(HttpClient http)
{
    public async Task<List<CountryDto>> GetAllAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/Countries/All", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return [];
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<CountryDto>>(ct) ?? [];
    }
}

internal static class ApiErrors
{
    public static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync(ct);

        var retryAfter = GetRetryAfter(response);

        throw new ApiException(
            response.StatusCode,
            ExtractMessage(body, response),
            retryAfter);
    }

    private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
    {
        var retryAfter = response.Headers.RetryAfter;

        if (retryAfter?.Delta is TimeSpan delta)
            return delta > TimeSpan.Zero ? delta : TimeSpan.Zero;

        if (retryAfter?.Date is DateTimeOffset date)
        {
            var remaining = date - DateTimeOffset.UtcNow;

            return remaining > TimeSpan.Zero
                ? remaining
                : TimeSpan.Zero;
        }

        return null;
    }

    private static string ExtractMessage(
        string body,
        HttpResponseMessage response)
    {
        var fallback =
            $"Request failed ({(int)response.StatusCode} {response.ReasonPhrase}).";

        if (string.IsNullOrWhiteSpace(body))
            return fallback;

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.String)
                return root.GetString() ?? fallback;

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var key in new[]
                {
                    "detail",
                    "title",
                    "message",
                    "Message",
                    "error"
                })
                {
                    if (root.TryGetProperty(key, out var value)
                        && value.ValueKind == JsonValueKind.String
                        && !string.IsNullOrWhiteSpace(value.GetString()))
                    {
                        return value.GetString()!;
                    }
                }
            }

            return fallback;
        }
        catch (JsonException)
        {
            var text = body.Trim();

            return text.Length is > 0 and <= 300
                ? text
                : fallback;
        }
    }
}
