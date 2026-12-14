using System.Text;
using MailClient.Core;
using MimeKit;

namespace MailClient.Tests;

public class MimeMessageFactoryTests
{
    [Fact]
    public void Create_VietnameseSubjectAndBody_UsesUtf8EncodingAndRfc2047()
    {
        var request = new EmailRequest(
            FromEmail: "quanlm29062024@gmail.com",
            AppPassword: "dummy-password",
            ToEmail: "quanlm29062007@gmail.com",
            Subject: "Báo cáo thực hành NT106.R14 — Tiếng Việt có dấu",
            Body: "Xin chào Cô và các bạn,\nĐây là nội dung tiếng Việt: ă â đ ê ô ơ ư.",
            SenderDisplayName: "Lê Minh Quân");

        using MimeMessage message = MimeMessageFactory.Create(request);

        using var ms = new MemoryStream();
        message.WriteTo(ms);
        string rawMime = Encoding.ASCII.GetString(ms.ToArray());

        Assert.Contains("=?utf-8?", rawMime, StringComparison.OrdinalIgnoreCase);

        ms.Position = 0;
        using var parsed = MimeMessage.Load(ms);
        Assert.Equal(request.Subject, parsed.Subject);
        Assert.Equal(
            request.Body.ReplaceLineEndings("\n").TrimEnd('\n'),
            parsed.TextBody?.ReplaceLineEndings("\n").TrimEnd('\n'));
        Assert.Equal("Lê Minh Quân", parsed.From.Mailboxes.Single().Name);
    }

    [Fact]
    public void Create_WithMultipleAttachments_BuildsMultipartMixedWithAttachments()
    {
        string file1 = Path.Combine(Path.GetTempPath(), $"tep-tieng-viet-{Guid.NewGuid():N}.txt");
        string file2 = Path.Combine(Path.GetTempPath(), $"data-{Guid.NewGuid():N}.bin");
        File.WriteAllText(file1, "Nội dung tệp đính kèm số 1", Encoding.UTF8);
        File.WriteAllBytes(file2, [0x01, 0x02, 0x03, 0x04]);

        try
        {
            var request = new EmailRequest(
                FromEmail: "quanlm29062024@gmail.com",
                AppPassword: "dummy-password",
                ToEmail: "quanlm29062007@gmail.com",
                Subject: "Kiểm thử đính kèm nhiều tệp",
                Body: "Thư có 2 tệp đính kèm.",
                AttachmentPaths: [file1, file2]);

            using MimeMessage message = MimeMessageFactory.Create(request);

            var attachments = message.Attachments.OfType<MimePart>().ToList();
            Assert.Equal(2, attachments.Count);
            Assert.Contains(attachments, a => a.FileName == Path.GetFileName(file1));
            Assert.Contains(attachments, a => a.FileName == Path.GetFileName(file2));
            Assert.All(attachments, a => Assert.Equal(ContentEncoding.Base64, a.ContentTransferEncoding));
        }
        finally
        {
            File.Delete(file1);
            File.Delete(file2);
        }
    }
}
