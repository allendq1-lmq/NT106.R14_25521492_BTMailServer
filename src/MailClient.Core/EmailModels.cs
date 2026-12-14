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
    string? SenderDisplayName = null);

/// <summary>
/// Kết quả kiểm tra tính hợp lệ của yêu cầu gửi email.
/// </summary>
public sealed record ValidationResult(bool IsValid, IReadOnlyList<string> Errors);

/// <summary>
/// Kết quả sau khi thực hiện gửi email.
/// </summary>
public sealed record EmailSendResult(bool Success, string Message, string ProtocolLog);
