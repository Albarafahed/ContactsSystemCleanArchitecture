using System.Net;
using System.Net.Http.Headers;

namespace ContactsSystemWinForms;

/// <summary>
/// Adds the bearer token to API calls. On 401 it refreshes the session once and retries.
/// The request body is buffered so the retry can send it again.
/// </summary>
public sealed class AuthHandler(SessionStore session) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        byte[]? body = null;
        string? contentType = null;
        if (request.Content is not null)
        {
            body = await request.Content.ReadAsByteArrayAsync(ct);
            contentType = request.Content.Headers.ContentType?.ToString();
        }

        var token = session.AccessToken;
        var response = await SendCopyAsync(request, body, contentType, token, ct);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        if (!await session.RefreshIfStaleAsync(token, ct))
            return response; // session is over; the caller shows the 401 message

        response.Dispose();
        return await SendCopyAsync(request, body, contentType, session.AccessToken, ct);
    }

    private Task<HttpResponseMessage> SendCopyAsync(
        HttpRequestMessage original, byte[]? body, string? contentType, string? token, CancellationToken ct)
    {
        var copy = new HttpRequestMessage(original.Method, original.RequestUri);
        if (body is not null)
        {
            copy.Content = new ByteArrayContent(body);
            if (contentType is not null)
                copy.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        }
        if (!string.IsNullOrEmpty(token))
            copy.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return base.SendAsync(copy, ct);
    }
}
