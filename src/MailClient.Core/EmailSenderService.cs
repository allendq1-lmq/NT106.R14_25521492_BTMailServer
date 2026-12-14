using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace MailClient.Core;

/// <summary>
/// Giao diện trừu tượng hóa tầng truyền tải SMTP để phục vụ kiểm thử đơn vị.
/// </summary>
public interface ISmtpTransport
{
    Task<string> SendAsync(MimeMessage message, EmailRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// Triển khai gửi email qua SMTP dùng MailKit kết hợp ProtocolLogger và STARTTLS.
/// </summary>
public sealed class MailKitSmtpTransport : ISmtpTransport
{
    public const int DefaultTimeoutMs = 30_000;

    public async Task<string> SendAsync(MimeMessage message, EmailRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(request);

        using var logStream = new MemoryStream();
        using var logger = new ProtocolLogger(logStream, leaveOpen: true);
        using var client = new SmtpClient(logger) { Timeout = DefaultTimeoutMs };

        SecureSocketOptions socketOptions = request.SmtpPort == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        try
        {
            await client.ConnectAsync(request.SmtpHost.Trim(), request.SmtpPort, socketOptions, cancellationToken)
                .ConfigureAwait(false);
            await client.AuthenticateAsync(request.FromEmail.Trim(), request.AppPassword.Trim(), cancellationToken)
                .ConfigureAwait(false);
            await client.SendAsync(message, cancellationToken).ConfigureAwait(false);
            await client.DisconnectAsync(quit: true, cancellationToken).ConfigureAwait(false);

            return ExtractRedactedLog(logStream);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new SmtpProtocolException(ex.Message, ExtractRedactedLog(logStream), ex);
        }
    }

    private static string ExtractRedactedLog(MemoryStream logStream)
    {
        string rawLog = Encoding.UTF8.GetString(logStream.ToArray());
        return ProtocolLogRedactor.Redact(rawLog);
    }
}

/// <summary>
/// Dịch vụ điều phối kiểm tra hợp lệ, tạo bản tin MIME và gửi email qua SMTP.
/// </summary>
public sealed class EmailSenderService(ISmtpTransport transport)
{
    private readonly ISmtpTransport _transport = transport ?? throw new ArgumentNullException(nameof(transport));

    public EmailSenderService() : this(new MailKitSmtpTransport())
    {
    }

    public async Task<EmailSendResult> SendEmailAsync(EmailRequest request, CancellationToken cancellationToken = default)
    {
        ValidationResult validation = EmailRequestValidator.Validate(request);
        if (!validation.IsValid)
        {
            return new EmailSendResult(false, string.Join(" ", validation.Errors), string.Empty);
        }

        using MimeMessage message = MimeMessageFactory.Create(request);

        try
        {
            string rawLog = await _transport.SendAsync(message, request, cancellationToken).ConfigureAwait(false);
            string safeLog = ProtocolLogRedactor.Redact(rawLog);
            return new EmailSendResult(true, "Gửi email thành công.", safeLog);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (SmtpProtocolException ex)
        {
            string safeLog = ProtocolLogRedactor.Redact(ex.ProtocolLog);
            return new EmailSendResult(false, ex.Message, safeLog);
        }
        catch (Exception ex)
        {
            return new EmailSendResult(false, ex.Message, string.Empty);
        }
    }
}
