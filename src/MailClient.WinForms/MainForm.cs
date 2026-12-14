using System.Drawing.Imaging;
using MailClient.Core;

namespace MailClient.WinForms;

public sealed partial class MainForm : Form
{
    private readonly EmailSenderService _emailService;
    private readonly List<string> _attachmentPaths = [];

    public MainForm() : this(new EmailSenderService())
    {
    }

    public MainForm(EmailSenderService emailService)
    {
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        InitializeComponent();
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        ApplyRuntimeEnvironmentPrefill();

        if (string.Equals(Environment.GetEnvironmentVariable("MAILCLIENT_AUTOSEND"), "1", StringComparison.Ordinal))
        {
            await SendCurrentEmailAsync(autoCaptureAndClose: true);
        }
    }

    private void btnAddAttachment_Click(object? sender, EventArgs e)
    {
        if (openFileDialogAttachments.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        AddAttachmentFiles(openFileDialogAttachments.FileNames);
    }

    private void btnRemoveAttachment_Click(object? sender, EventArgs e)
    {
        int index = lstAttachments.SelectedIndex;
        if (index < 0 || index >= _attachmentPaths.Count)
        {
            return;
        }

        _attachmentPaths.RemoveAt(index);
        lstAttachments.Items.RemoveAt(index);
    }

    private void btnClearAttachments_Click(object? sender, EventArgs e)
    {
        _attachmentPaths.Clear();
        lstAttachments.Items.Clear();
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        await SendCurrentEmailAsync(autoCaptureAndClose: false);
    }

    public async Task SendCurrentEmailAsync(bool autoCaptureAndClose)
    {
        SetSendingState(isSending: true, "Đang kết nối SMTP và gửi email...", Color.FromArgb(14, 116, 144));

        var request = new EmailRequest(
            FromEmail: txtFromEmail.Text,
            AppPassword: txtAppPassword.Text,
            ToEmail: txtToEmail.Text,
            Subject: txtSubject.Text,
            Body: txtBody.Text,
            AttachmentPaths: _attachmentPaths.ToArray(),
            SmtpHost: txtSmtpHost.Text,
            SmtpPort: (int)numSmtpPort.Value,
            SenderDisplayName: "Lê Minh Quân");

        try
        {
            EmailSendResult result = await _emailService.SendEmailAsync(request);
            if (result.Success)
            {
                txtProtocolLog.Text = result.ProtocolLog;
                SetStatus("Gửi email thành công (250 OK)!", Color.FromArgb(21, 128, 61));

                if (autoCaptureAndClose)
                {
                    await CaptureWindowIfRequestedAsync();
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        this,
                        $"Đã gửi email thành công tới {txtToEmail.Text.Trim()}!",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                SetStatus("Dữ liệu chưa hợp lệ.", Color.FromArgb(185, 28, 28));
                if (!autoCaptureAndClose)
                {
                    MessageBox.Show(this, result.Message, "Thiếu hoặc sai thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Gửi thất bại: {ex.Message}", Color.FromArgb(185, 28, 28));
            if (!autoCaptureAndClose)
            {
                MessageBox.Show(this, $"Không thể gửi email:\n{ex.Message}", "Lỗi SMTP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            SetSendingState(isSending: false);
        }
    }

    private void ApplyRuntimeEnvironmentPrefill()
    {
        SetTextFromEnv("MAILCLIENT_FROM", txtFromEmail);
        SetTextFromEnv("MAILCLIENT_APP_PASSWORD", txtAppPassword);
        SetTextFromEnv("MAILCLIENT_TO", txtToEmail);
        SetTextFromEnv("MAILCLIENT_SUBJECT", txtSubject);
        SetTextFromEnv("MAILCLIENT_BODY", txtBody);

        string? attachmentsEnv = Environment.GetEnvironmentVariable("MAILCLIENT_ATTACHMENTS");
        if (!string.IsNullOrWhiteSpace(attachmentsEnv))
        {
            string[] files = attachmentsEnv.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            AddAttachmentFiles(files);
        }
    }

    private static void SetTextFromEnv(string envName, TextBox target)
    {
        string? value = Environment.GetEnvironmentVariable(envName);
        if (!string.IsNullOrEmpty(value))
        {
            target.Text = value;
        }
    }

    private void AddAttachmentFiles(IEnumerable<string> paths)
    {
        foreach (string path in paths)
        {
            if (string.IsNullOrWhiteSpace(path) || _attachmentPaths.Contains(path, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            _attachmentPaths.Add(path);
            string display = File.Exists(path)
                ? $"{Path.GetFileName(path)} ({FormatSize(new FileInfo(path).Length)}) — {path}"
                : path;
            lstAttachments.Items.Add(display);
        }
    }

    private static string FormatSize(long bytes) =>
        bytes < 1024 ? $"{bytes} B"
        : bytes < 1024 * 1024 ? $"{bytes / 1024.0:F1} KB"
        : $"{bytes / (1024.0 * 1024.0):F2} MB";

    private void SetSendingState(bool isSending, string? statusText = null, Color? statusColor = null)
    {
        btnSend.Enabled = !isSending;
        btnAddAttachment.Enabled = !isSending;
        btnRemoveAttachment.Enabled = !isSending;
        btnClearAttachments.Enabled = !isSending;

        if (statusText is not null && statusColor is not null)
        {
            SetStatus(statusText, statusColor.Value);
        }
    }

    private void SetStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }

    private async Task CaptureWindowIfRequestedAsync()
    {
        string? screenshotPath = Environment.GetEnvironmentVariable("MAILCLIENT_SCREENSHOT_PATH");
        if (string.IsNullOrWhiteSpace(screenshotPath))
        {
            return;
        }

        string? dir = Path.GetDirectoryName(screenshotPath);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Scroll log to the end so MAIL FROM / RCPT TO / DATA / 250 OK are visible in the screenshot
        if (txtProtocolLog.TextLength > 0)
        {
            txtProtocolLog.SelectionStart = txtProtocolLog.TextLength;
            txtProtocolLog.ScrollToCaret();
        }

        Refresh();
        Application.DoEvents();
        await Task.Delay(350);

        using var bitmap = new Bitmap(Width, Height);
        DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
        bitmap.Save(screenshotPath, ImageFormat.Png);
    }
}
