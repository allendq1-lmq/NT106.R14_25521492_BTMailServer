using System.Net.Mail;

namespace MailClient.Core;

/// <summary>
/// Kiểm tra dữ liệu đầu vào trước khi khởi tạo phiên kết nối SMTP.
/// </summary>
public static class EmailRequestValidator
{
    public const long MaxTotalAttachmentBytes = 25L * 1024 * 1024;

    public static ValidationResult Validate(EmailRequest? request)
    {
        if (request is null)
        {
            return new ValidationResult(false, ["Yêu cầu gửi email không được để trống."]);
        }

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.SmtpHost))
        {
            errors.Add("Máy chủ SMTP không được để trống.");
        }

        if (request.SmtpPort is < 1 or > 65535)
        {
            errors.Add("Số cổng SMTP phải nằm trong khoảng 1 đến 65535.");
        }

        if (!IsValidEmailAddress(request.FromEmail))
        {
            errors.Add("Địa chỉ email người gửi (From) không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(request.AppPassword))
        {
            errors.Add("App Password không được để trống.");
        }

        if (!IsValidEmailAddress(request.ToEmail))
        {
            errors.Add("Địa chỉ email người nhận (To) không hợp lệ.");
        }

        if (string.IsNullOrWhiteSpace(request.Subject))
        {
            errors.Add("Tiêu đề email không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(request.Body))
        {
            errors.Add("Nội dung email không được để trống.");
        }

        ValidateAttachments(request.AttachmentPaths, errors);

        return new ValidationResult(errors.Count == 0, errors);
    }

    private static bool IsValidEmailAddress(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string trimmed = value.Trim();
        return MailAddress.TryCreate(trimmed, out MailAddress? parsed)
               && string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase);
    }

    private static void ValidateAttachments(IReadOnlyList<string>? attachmentPaths, List<string> errors)
    {
        if (attachmentPaths is null || attachmentPaths.Count == 0)
        {
            return;
        }

        long totalBytes = 0;
        foreach (string rawPath in attachmentPaths)
        {
            if (string.IsNullOrWhiteSpace(rawPath) || !File.Exists(rawPath))
            {
                errors.Add($"Tệp đính kèm không tồn tại: {rawPath}");
                continue;
            }

            totalBytes += new FileInfo(rawPath).Length;
        }

        if (totalBytes > MaxTotalAttachmentBytes)
        {
            errors.Add("Tổng dung lượng các tệp đính kèm vượt quá giới hạn 25 MB.");
        }
    }
}
