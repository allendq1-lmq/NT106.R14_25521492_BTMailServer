using System.Text;

namespace MailClient.Core;

/// <summary>
/// Che thông tin mật khẩu / chuỗi Base64 xác thực trong nhật ký giao thức SMTP trước khi hiển thị.
/// </summary>
public static class ProtocolLogRedactor
{
    public static string Redact(string? rawLog)
    {
        if (string.IsNullOrEmpty(rawLog))
        {
            return string.Empty;
        }

        string[] lines = rawLog.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        string? pendingRedactionMarker = null;
        bool awaitingAuthPlainChallenge = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (pendingRedactionMarker is not null && line.StartsWith("C:", StringComparison.Ordinal))
            {
                lines[i] = $"C: {pendingRedactionMarker}";
                pendingRedactionMarker = null;
                continue;
            }

            if (line.StartsWith("C: AUTH PLAIN ", StringComparison.OrdinalIgnoreCase))
            {
                lines[i] = "C: AUTH PLAIN [REDACTED_AUTH_PLAIN]";
                awaitingAuthPlainChallenge = false;
                continue;
            }

            if (string.Equals(line.Trim(), "C: AUTH PLAIN", StringComparison.OrdinalIgnoreCase))
            {
                awaitingAuthPlainChallenge = true;
                continue;
            }

            if (awaitingAuthPlainChallenge && line.StartsWith("S: 334", StringComparison.Ordinal))
            {
                pendingRedactionMarker = "[REDACTED_AUTH_PLAIN]";
                awaitingAuthPlainChallenge = false;
                continue;
            }

            if (IsAuthLoginPasswordChallenge(line))
            {
                pendingRedactionMarker = "[REDACTED_APP_PASSWORD_BASE64]";
            }
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static bool IsAuthLoginPasswordChallenge(string line)
    {
        int idx = line.IndexOf("334 ", StringComparison.Ordinal);
        if (idx < 0)
        {
            return false;
        }

        string token = line[(idx + 4)..].Trim();
        if (string.IsNullOrEmpty(token))
        {
            return false;
        }

        try
        {
            string decoded = Encoding.ASCII.GetString(Convert.FromBase64String(token));
            return decoded.Contains("password", StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
