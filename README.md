# NT106.R14 — Bài tập Thực hành Mail Server

- **Sinh viên thực hiện:** Lê Minh Quân — **MSSV:** `25521492` — **Lớp:** `NT106.R14`
- **Giảng viên hướng dẫn:** ThS. Lê Minh Khánh Hội
- **Nội dung:** Tra cứu bản ghi MX, thực hiện phiên gửi email qua OpenSSL (`STARTTLS`), và xây dựng ứng dụng C# WinForms gửi email tiếng Việt có tệp đính kèm bằng `MailKit` & `MimeKit`.
- 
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
