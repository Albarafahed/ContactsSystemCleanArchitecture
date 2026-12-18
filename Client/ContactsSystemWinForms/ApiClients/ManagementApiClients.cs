using System.Globalization;
using System.Net;
using System.Net.Http.Json;

namespace ContactsSystemWinForms;

/// <summary>Admin-only endpoints under api/Users. Every call here needs an Admin token.</summary>
public sealed class UsersApiClient(HttpClient http)
{
    public async Task<List<UserManagementDto>> GetAllAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync("api/Users", ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<List<UserManagementDto>>(ct) ?? [];
    }

    /// <summary>Returns null when the user does not exist.</summary>
    public async Task<UserManagementDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"api/Users/{id}", ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<UserManagementDto>(ct);
    }

    public async Task ChangeRoleAsync(int id, string role, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync($"api/Users/{id}/Role",
            new UpdateUserRoleRequest { Role = role }, ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);
    }

    public async Task ActivateAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.PutAsync($"api/Users/{id}/Activate", null, ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);
    }

    public async Task DeactivateAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.PutAsync($"api/Users/{id}/Deactivate", null, ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);
    }
}

public sealed record AuditLogFilter(
    int? UserId,
    string? Action,
    string? EntityName,
    DateTime? FromUtc,
    DateTime? ToUtc,
    int PageNumber,
    int PageSize);

/// <summary>Admin-only endpoint api/AuditLogs.</summary>
public sealed class AuditApiClient(HttpClient http)
{
    public async Task<AuditLogPagedResultDto> GetPagedAsync(AuditLogFilter filter, CancellationToken ct = default)
    {
        var query = new List<string>();

        void Add(string key, string? value)
        {
            if (!string.IsNullOrEmpty(value))
                query.Add($"{key}={Uri.EscapeDataString(value)}");
        }

        // The server rejects non-UTC dates, so convert and send ISO 8601 with a trailing Z.
        static string? Utc(DateTime? value) =>
            value?.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture);

        Add("userId", filter.UserId?.ToString(CultureInfo.InvariantCulture));
        Add("action", filter.Action);
        Add("entityName", filter.EntityName);
        Add("fromUtc", Utc(filter.FromUtc));
        Add("toUtc", Utc(filter.ToUtc));
        Add("pageNumber", filter.PageNumber.ToString(CultureInfo.InvariantCulture));
        Add("pageSize", filter.PageSize.ToString(CultureInfo.InvariantCulture));

        using var response = await http.GetAsync("api/AuditLogs?" + string.Join("&", query), ct);
        await ApiErrors.EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<AuditLogPagedResultDto>(ct)
            ?? new AuditLogPagedResultDto();
    }
}
