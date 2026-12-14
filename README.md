# NT106.R14 — Bài tập Thực hành Mail Server

- **Sinh viên thực hiện:** Lê Minh Quân — **MSSV:** `25521492` — **Lớp:** `NT106.R14`
- **Giảng viên hướng dẫn:** ThS. Lê Minh Khánh Hội
- **Nội dung:** Tra cứu bản ghi MX, thực hiện phiên gửi email qua OpenSSL (`STARTTLS`), và xây dựng ứng dụng C# WinForms gửi email tiếng Việt có tệp đính kèm bằng `MailKit` & `MimeKit`.

## Cấu trúc mã nguồn

```text
NT106_MailClient.sln
├── src/
│   ├── MailClient.Core/        # Lớp nghiệp vụ: Validation, MimeMessageFactory (UTF-8 / RFC 2047), MailKitSmtpTransport, ProtocolLogRedactor
│   └── MailClient.WinForms/    # Giao diện Windows Forms gửi email tiếng Việt & đính kèm nhiều tệp
└── tests/
    └── MailClient.Tests/       # Bộ kiểm thử đơn vị xUnit (18 test cases)
```

## Tính năng chính

- Hỗ trợ đầy đủ tiếng Việt có dấu cho tên hiển thị, tiêu đề (`Subject` mã hóa RFC 2047 UTF-8) và nội dung thư (`UTF-8`).
- Hỗ trợ đính kèm một hoặc nhiều tệp (tự động đóng gói `multipart/mixed` và mã hóa Base64 qua `BodyBuilder`), kiểm tra tồn tại tệp và giới hạn tổng dung lượng `<= 25 MB`.
- Kết nối tới `smtp.gmail.com` cổng `587` nâng cấp `SecureSocketOptions.StartTls` (hoặc cổng `465` với `SslOnConnect`).
- Ghi nhận nhật ký phiên SMTP bằng `MailKit.ProtocolLogger` và tự động che thông tin xác thực (`[REDACTED_APP_PASSWORD_BASE64]`) trước khi hiển thị.

## Hướng dẫn cài đặt và chạy

1. Tạo **App Password** cho tài khoản Gmail tại: `https://myaccount.google.com/apppasswords` (yêu cầu bật xác minh 2 bước; **không** dùng mật khẩu chính tài khoản Google và **không** lưu App Password vào mã nguồn).
2. Chạy kiểm thử và build:

```powershell
dotnet test NT106_MailClient.sln
dotnet build NT106_MailClient.sln -c Release
```

3. Chạy ứng dụng WinForms:

```powershell
dotnet run --project src/MailClient.WinForms/MailClient.WinForms.csproj
```
