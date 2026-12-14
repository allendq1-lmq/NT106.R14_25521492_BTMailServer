using MailClient.Core;

namespace MailClient.Tests;

public class EmailRequestValidatorTests
{
    private static EmailRequest CreateValidRequest(IReadOnlyList<string>? attachments = null) =>
        new(
            FromEmail: "quanlm29062024@gmail.com",
            AppPassword: "dummy-app-password-for-test",
            ToEmail: "quanlm29062007@gmail.com",
            Subject: "Tiêu đề tiếng Việt có dấu - NT106.R14",
            Body: "Nội dung kiểm thử gửi email bằng tiếng Việt.",
            AttachmentPaths: attachments);

    [Fact]
    public void Validate_NullRequest_ReturnsInvalid()
    {
        var result = EmailRequestValidator.Validate(null);

        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Validate_ValidRequestWithoutAttachments_ReturnsValid()
    {
        var result = EmailRequestValidator.Validate(CreateValidRequest());

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("", "pass", "to@gmail.com", "Sub", "Body")]
    [InlineData("not-an-email", "pass", "to@gmail.com", "Sub", "Body")]
    [InlineData("from@gmail.com", "   ", "to@gmail.com", "Sub", "Body")]
    [InlineData("from@gmail.com", "pass", "invalid-to", "Sub", "Body")]
    [InlineData("from@gmail.com", "pass", "to@gmail.com", "", "Body")]
    [InlineData("from@gmail.com", "pass", "to@gmail.com", "Sub", "   ")]
    public void Validate_InvalidRequiredFields_ReturnsInvalid(
        string from,
        string password,
        string to,
        string subject,
        string body)
    {
        var request = new EmailRequest(from, password, to, subject, body);

        var result = EmailRequestValidator.Validate(request);

        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    [Fact]
    public void Validate_EmptySmtpHost_ReturnsInvalid()
    {
        var request = CreateValidRequest() with { SmtpHost = "   " };

        var result = EmailRequestValidator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("SMTP", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(70000)]
    public void Validate_InvalidSmtpPort_ReturnsInvalid(int port)
    {
        var request = CreateValidRequest() with { SmtpPort = port };

        var result = EmailRequestValidator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("cổng", StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData(@"\\attacker-server\share\payload.txt")]
    [InlineData(@"\\?\C:\Windows\System32\drivers\etc\hosts")]
    public void Validate_UncOrDeviceAttachmentPath_ReturnsInvalid(string uncPath)
    {
        var request = CreateValidRequest([uncPath]);

        var result = EmailRequestValidator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("mạng", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_MissingAttachmentFile_ReturnsInvalid()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"nonexistent-{Guid.NewGuid():N}.txt");
        var request = CreateValidRequest([missingPath]);

        var result = EmailRequestValidator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Contains("tồn tại", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_AttachmentExceedsMaxTotalBytes_ReturnsInvalid()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"nt106-oversize-{Guid.NewGuid():N}.bin");
        using (var fs = new FileStream(tempFile, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            fs.SetLength(EmailRequestValidator.MaxTotalAttachmentBytes + 1);
        }

        try
        {
            var request = CreateValidRequest([tempFile]);

            var result = EmailRequestValidator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.Contains("25 MB", StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void Validate_ExistingAttachments_ReturnsValid()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"nt106-test-{Guid.NewGuid():N}.txt");
        File.WriteAllText(tempFile, "Tệp đính kèm tiếng Việt");
        try
        {
            var request = CreateValidRequest([tempFile]);

            var result = EmailRequestValidator.Validate(request);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
        finally
        {
            File.Delete(tempFile);
        }
    }

    [Fact]
    public void EmailRequest_ToString_DoesNotExposeAppPassword()
    {
        const string secret = "super-secret-value-1234";
        var request = CreateValidRequest() with { AppPassword = secret };

        string text = request.ToString();

        Assert.DoesNotContain(secret, text, StringComparison.Ordinal);
        Assert.Contains("[REDACTED]", text, StringComparison.Ordinal);
    }
}
