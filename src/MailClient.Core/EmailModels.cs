using System.Text;

namespace MailClient.Core;

/// <summary>
/// Đại diện yêu cầu gửi một email qua SMTP với tùy chọn tệp đính kèm.
/// </summary>
public sealed record EmailRequest(
    string FromEmail,
    string AppPassword,
    string ToEmail,
    string Subject,
    string Body,
    IReadOnlyList<string>? AttachmentPaths = null,
    string SmtpHost = "smtp.gmail.com",
    int SmtpPort = 587,
    string? SenderDisplayName = null)
{
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("FromEmail = ").Append(FromEmail)
            .Append(", AppPassword = [REDACTED]")
            .Append(", ToEmail = ").Append(ToEmail)
            .Append(", Subject = ").Append(Subject)
            .Append(", SmtpHost = ").Append(SmtpHost)
            .Append(", SmtpPort = ").Append(SmtpPort)
            .Append(", AttachmentCount = ").Append(AttachmentPaths?.Count ?? 0);
        return true;
    }
}

/// <summary>
/// Kết quả kiểm tra tính hợp lệ của yêu cầu gửi email.
/// </summary>
public sealed record ValidationResult(bool IsValid, IReadOnlyList<string> Errors);

/// <summary>
/// Kết quả sau khi thực hiện gửi email.
/// </summary>
public sealed record EmailSendResult(bool Success, string Message, string ProtocolLog);

/// <summary>
/// Ngoại lệ SMTP kèm theo nhật ký giao thức đã che thông tin xác thực để hỗ trợ chẩn đoán lỗi.
/// </summary>
public sealed class SmtpProtocolException(string message, string protocolLog, Exception? innerException = null)
    : Exception(message, innerException)
{
    public string ProtocolLog { get; } = protocolLog;
}
