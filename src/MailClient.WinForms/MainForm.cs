using MailClient.Core;

namespace MailClient.WinForms;

public sealed partial class MainForm : Form
{
    private readonly EmailSenderService _emailService;
    private readonly List<string> _attachmentPaths = [];
    private CancellationTokenSource? _sendCts;

    public MainForm() : this(new EmailSenderService())
    {
    }

    public MainForm(EmailSenderService emailService)
    {
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        InitializeComponent();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _sendCts?.Cancel();
        _sendCts?.Dispose();
        _sendCts = null;
    }

    private void btnAddAttachment_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Multiselect = true,
            Title = "Chọn tệp đính kèm gửi qua email"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        AddAttachmentFiles(dialog.FileNames);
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
        try
        {
            await SendCurrentEmailAsync();
        }
        catch (OperationCanceledException)
        {
            // Form đang đóng hoặc thao tác đã bị hủy.
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                SetStatus($"Lỗi không mong muốn: {ex.Message}", Color.FromArgb(185, 28, 28));
                MessageBox.Show(this, ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public async Task SendCurrentEmailAsync()
    {
        txtProtocolLog.Clear();
        SetSendingState(isSending: true, "Đang kết nối SMTP và gửi email...", Color.FromArgb(14, 116, 144));

        _sendCts?.Cancel();
        _sendCts?.Dispose();
        _sendCts = new CancellationTokenSource();
        CancellationToken cancellationToken = _sendCts.Token;

        var request = new EmailRequest(
            FromEmail: txtFromEmail.Text,
            AppPassword: txtAppPassword.Text,
            ToEmail: txtToEmail.Text,
            Subject: txtSubject.Text,
            Body: txtBody.Text,
            AttachmentPaths: _attachmentPaths.ToArray(),
            SmtpHost: txtSmtpHost.Text,
            SmtpPort: (int)numSmtpPort.Value);

        try
        {
            EmailSendResult result = await _emailService.SendEmailAsync(request, cancellationToken);
            if (IsDisposed)
            {
                return;
            }

            txtProtocolLog.Text = result.ProtocolLog;

            if (result.Success)
            {
                SetStatus("Gửi email thành công (250 OK)!", Color.FromArgb(21, 128, 61));
                MessageBox.Show(
                    this,
                    $"Đã gửi email thành công tới {txtToEmail.Text.Trim()}!",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                SetStatus($"Gửi thất bại: {result.Message}", Color.FromArgb(185, 28, 28));
                MessageBox.Show(this, result.Message, "Không thể gửi email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                SetSendingState(isSending: false);
            }
        }
    }

    private void AddAttachmentFiles(IEnumerable<string> paths)
    {
        foreach (string path in paths)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                continue;
            }

            string fullPath = Path.GetFullPath(path);
            if (_attachmentPaths.Contains(fullPath, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            _attachmentPaths.Add(fullPath);
            string display = File.Exists(fullPath)
                ? $"{Path.GetFileName(fullPath)} ({FormatSize(new FileInfo(fullPath).Length)}) — {fullPath}"
                : fullPath;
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
}
