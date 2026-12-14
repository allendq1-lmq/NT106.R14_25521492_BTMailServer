using System.Text;
using MimeKit;

namespace MailClient.Core;

/// <summary>
/// Tạo đối tượng MimeMessage chuẩn RFC 5322/2047 hỗ trợ tiếng Việt UTF-8 và tệp đính kèm.
/// </summary>
public static class MimeMessageFactory
{
    public static MimeMessage Create(EmailRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var message = new MimeMessage();
        string fromAddress = request.FromEmail.Trim();
        MailboxAddress from = string.IsNullOrWhiteSpace(request.SenderDisplayName)
            ? MailboxAddress.Parse(fromAddress)
            : new MailboxAddress(Encoding.UTF8, request.SenderDisplayName.Trim(), fromAddress);

        message.From.Add(from);
        message.To.Add(MailboxAddress.Parse(request.ToEmail.Trim()));
        message.Headers.Replace(HeaderId.Subject, Encoding.UTF8, request.Subject.Trim());

        var builder = new BodyBuilder
        {
            TextBody = request.Body
        };

        if (request.AttachmentPaths is not null)
        {
            foreach (string path in request.AttachmentPaths)
            {
                if (!string.IsNullOrWhiteSpace(path))
                {
                    builder.Attachments.Add(path);
                }
            }
        }

        message.Body = builder.ToMessageBody();
        return message;
    }
}
