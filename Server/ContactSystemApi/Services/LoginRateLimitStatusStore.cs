
using System.Collections.Concurrent;

namespace ContactsSystemApi.Services;

public sealed class LoginRateLimitStatusStore
{
    private readonly ConcurrentDictionary<string, DateTimeOffset> _blockedIps = new();

    public void SetBlocked(string ipAddress, TimeSpan retryAfter)
    {
        if (retryAfter <= TimeSpan.Zero)
            return;

        _blockedIps[ipAddress] = DateTimeOffset.UtcNow.Add(retryAfter);
    }

    public TimeSpan? GetRemaining(string ipAddress)
    {
        if (!_blockedIps.TryGetValue(ipAddress, out var blockedUntil))
            return null;

        var remaining = blockedUntil - DateTimeOffset.UtcNow;

        if (remaining <= TimeSpan.Zero)
        {
            _blockedIps.TryRemove(ipAddress, out _);
            return null;
        }

        return remaining;
    }
}
