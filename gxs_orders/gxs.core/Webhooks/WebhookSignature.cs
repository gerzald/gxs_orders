using System.Security.Cryptography;
using System.Text;

namespace gxs.core.Webhooks;

public static class WebhookSignature
{
    public const string TimestampHeader = "X-Webhook-Timestamp";
    public const string SignatureHeader = "X-Webhook-Signature";
    public const string Prefix = "sha256=";

    public static readonly TimeSpan DefaultTolerance = TimeSpan.FromMinutes(5);

    public static string Compute(string secret, string timestamp, string body)
    {
        byte[] key = Encoding.UTF8.GetBytes(secret);
        byte[] payload = Encoding.UTF8.GetBytes($"{timestamp}.{body}");
        byte[] hash = HMACSHA256.HashData(key, payload);
        return Prefix + Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool IsValid(string secret, string? timestamp, string body, string? signature, TimeSpan? tolerance = null)
    {
        if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(timestamp) || string.IsNullOrEmpty(signature))
            return false;

        if (!long.TryParse(timestamp, out long unixSeconds))
            return false;

        DateTimeOffset sentAt;
        try
        {
            sentAt = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }

        TimeSpan age = DateTimeOffset.UtcNow - sentAt;
        if (age.Duration() > (tolerance ?? DefaultTolerance))
            return false;

        byte[] expected = Encoding.UTF8.GetBytes(Compute(secret, timestamp, body));
        byte[] received = Encoding.UTF8.GetBytes(signature);
        return CryptographicOperations.FixedTimeEquals(expected, received);
    }

    public static string CreateTimestamp() => DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
}
