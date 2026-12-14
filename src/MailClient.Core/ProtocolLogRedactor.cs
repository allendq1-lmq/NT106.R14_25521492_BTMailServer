namespace MailClient.Core;

/// <summary>
/// Che thông tin mật khẩu / chuỗi Base64 xác thực trong nhật ký giao thức SMTP trước khi hiển thị.
/// </summary>
public static class ProtocolLogRedactor
{
    private const string AuthLoginPasswordPrompt = "334 UGFzc3dvcmQ6";

    public static string Redact(string? rawLog)
    {
        if (string.IsNullOrEmpty(rawLog))
        {
            return string.Empty;
        }

        string[] lines = rawLog.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        bool expectPasswordLine = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (expectPasswordLine && line.StartsWith("C:", StringComparison.Ordinal))
            {
                lines[i] = "C: [REDACTED_APP_PASSWORD_BASE64]";
                expectPasswordLine = false;
                continue;
            }

            if (line.Contains(AuthLoginPasswordPrompt, StringComparison.Ordinal))
            {
                expectPasswordLine = true;
                continue;
            }

            if (line.StartsWith("C: AUTH PLAIN ", StringComparison.OrdinalIgnoreCase))
            {
                lines[i] = "C: AUTH PLAIN [REDACTED_AUTH_PLAIN]";
            }
        }

        return string.Join(Environment.NewLine, lines);
    }
}
