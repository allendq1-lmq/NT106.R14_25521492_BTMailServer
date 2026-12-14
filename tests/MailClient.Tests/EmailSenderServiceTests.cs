using MailClient.Core;
using MimeKit;

namespace MailClient.Tests;

public class EmailSenderServiceTests
{
    private sealed class FakeSmtpTransport(string rawLogToReturn) : ISmtpTransport
    {
        public int CallCount { get; private set; }
        public MimeMessage? LastMessage { get; private set; }
        public EmailRequest? LastRequest { get; private set; }

        public Task<string> SendAsync(MimeMessage message, EmailRequest request, CancellationToken cancellationToken = default)
        {
            CallCount++;
            LastMessage = message;
            LastRequest = request;
            return Task.FromResult(rawLogToReturn);
        }
    }

    [Fact]
    public async Task SendEmailAsync_InvalidRequest_DoesNotInvokeTransportAndReturnsErrors()
    {
        var transport = new FakeSmtpTransport("should not run");
        var service = new EmailSenderService(transport);
        var invalidRequest = new EmailRequest("", "", "bad-email", "", "");

        EmailSendResult result = await service.SendEmailAsync(invalidRequest);

        Assert.False(result.Success);
        Assert.Equal(0, transport.CallCount);
        Assert.NotEmpty(result.Message);
    }

    [Fact]
    public async Task SendEmailAsync_ValidRequest_CallsTransportAndRedactsProtocolLog()
    {
        const string fakeSecretB64 = "ZmFrZS1zZWNyZXQtYjY0";
        string rawLog = $"C: AUTH LOGIN\nS: 334 UGFzc3dvcmQ6\nC: {fakeSecretB64}\nS: 235 2.7.0 Accepted\nS: 250 2.0.0 OK";
        var transport = new FakeSmtpTransport(rawLog);
        var service = new EmailSenderService(transport);
        var validRequest = new EmailRequest(
            FromEmail: "quanlm29062024@gmail.com",
            AppPassword: "dummy-app-password",
            ToEmail: "quanlm29062007@gmail.com",
            Subject: "Tiêu đề tiếng Việt",
            Body: "Nội dung tiếng Việt");

        EmailSendResult result = await service.SendEmailAsync(validRequest);

        Assert.True(result.Success);
        Assert.Equal(1, transport.CallCount);
        Assert.NotNull(transport.LastMessage);
        Assert.Equal("Tiêu đề tiếng Việt", transport.LastMessage.Subject);
        Assert.DoesNotContain(fakeSecretB64, result.ProtocolLog, StringComparison.Ordinal);
        Assert.Contains("[REDACTED_APP_PASSWORD_BASE64]", result.ProtocolLog, StringComparison.Ordinal);
    }
}
