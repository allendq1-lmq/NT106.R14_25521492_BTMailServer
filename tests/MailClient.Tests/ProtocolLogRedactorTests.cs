using MailClient.Core;

namespace MailClient.Tests;

public class ProtocolLogRedactorTests
{
    [Fact]
    public void Redact_NullOrEmpty_ReturnsEmptyString()
    {
        Assert.Equal(string.Empty, ProtocolLogRedactor.Redact(null));
        Assert.Equal(string.Empty, ProtocolLogRedactor.Redact(string.Empty));
    }

    [Theory]
    [InlineData("334 UGFzc3dvcmQ6")] // "Password:"
    [InlineData("334 UGFzc3dvcmQA")] // "Password\0"
    [InlineData("334 cGFzc3dvcmQ6")] // "password:"
    public void Redact_AuthLoginPasswordLine_ReplacesBase64SecretWithRedactedMarker(string challenge)
    {
        const string secretBase64 = "c2VjcmV0LWFwcC1wYXNzd29yZA==";
        string rawLog = string.Join("\n",
            "S: 220 smtp.gmail.com ESMTP",
            "C: EHLO localhost",
            "S: 250-smtp.gmail.com at your service",
            "S: 250 AUTH LOGIN PLAIN",
            "C: AUTH LOGIN",
            "S: 334 VXNlcm5hbWU6",
            "C: cXVhbmxtMjkwNjIwMjRAZ21haWwuY29t",
            $"S: {challenge}",
            $"C: {secretBase64}",
            "S: 235 2.7.0 Accepted",
            "C: QUIT");

        string redacted = ProtocolLogRedactor.Redact(rawLog);

        Assert.DoesNotContain(secretBase64, redacted, StringComparison.Ordinal);
        Assert.Contains("C: [REDACTED_APP_PASSWORD_BASE64]", redacted, StringComparison.Ordinal);
        Assert.Contains("S: 235 2.7.0 Accepted", redacted, StringComparison.Ordinal);
    }

    [Fact]
    public void Redact_AuthPlainInlineSecret_ReplacesPayloadWithRedactedMarker()
    {
        const string plainSecret = "AHVzZXIAc2VjcmV0";
        string rawLog = $"C: AUTH PLAIN {plainSecret}\nS: 235 2.7.0 Accepted";

        string redacted = ProtocolLogRedactor.Redact(rawLog);

        Assert.DoesNotContain(plainSecret, redacted, StringComparison.Ordinal);
        Assert.Contains("C: AUTH PLAIN [REDACTED_AUTH_PLAIN]", redacted, StringComparison.Ordinal);
    }

    [Fact]
    public void Redact_AuthPlainTwoStepSecret_ReplacesContinuationLineWithRedactedMarker()
    {
        const string plainSecret = "AHVzZXIAc2VjcmV0";
        string rawLog = string.Join("\n",
            "C: AUTH PLAIN",
            "S: 334 ",
            $"C: {plainSecret}",
            "S: 235 2.7.0 Accepted");

        string redacted = ProtocolLogRedactor.Redact(rawLog);

        Assert.DoesNotContain(plainSecret, redacted, StringComparison.Ordinal);
        Assert.Contains("C: [REDACTED_AUTH_PLAIN]", redacted, StringComparison.Ordinal);
    }
}
