namespace MailClient.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label lblHeaderTitle = null!;
    private Label lblHeaderSubtitle = null!;
    private TableLayoutPanel formGrid = null!;
    private Label lblSmtpHost = null!;
    private FlowLayoutPanel smtpPanel = null!;
    private TextBox txtSmtpHost = null!;
    private Label lblSmtpPort = null!;
    private NumericUpDown numSmtpPort = null!;
    private Label lblFromEmail = null!;
    private TextBox txtFromEmail = null!;
    private Label lblAppPassword = null!;
    private TableLayoutPanel passwordPanel = null!;
    private TextBox txtAppPassword = null!;
    private Label lblAppPasswordHint = null!;
    private Label lblToEmail = null!;
    private TextBox txtToEmail = null!;
    private Label lblSubject = null!;
    private TextBox txtSubject = null!;
    private Label lblBody = null!;
    private TextBox txtBody = null!;
    private Label lblAttachments = null!;
    private TableLayoutPanel attachmentPanel = null!;
    private ListBox lstAttachments = null!;
    private FlowLayoutPanel attachmentButtonsPanel = null!;
    private Button btnAddAttachment = null!;
    private Button btnRemoveAttachment = null!;
    private Button btnClearAttachments = null!;
    private FlowLayoutPanel actionPanel = null!;
    private Button btnSend = null!;
    private Label lblStatus = null!;
    private Label lblProtocolLog = null!;
    private TextBox txtProtocolLog = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components is not null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
        this.headerPanel = new System.Windows.Forms.Panel();
        this.lblHeaderSubtitle = new System.Windows.Forms.Label();
        this.lblHeaderTitle = new System.Windows.Forms.Label();
        this.formGrid = new System.Windows.Forms.TableLayoutPanel();
        this.lblSmtpHost = new System.Windows.Forms.Label();
        this.smtpPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.txtSmtpHost = new System.Windows.Forms.TextBox();
        this.lblSmtpPort = new System.Windows.Forms.Label();
        this.numSmtpPort = new System.Windows.Forms.NumericUpDown();
        this.lblFromEmail = new System.Windows.Forms.Label();
        this.txtFromEmail = new System.Windows.Forms.TextBox();
        this.lblAppPassword = new System.Windows.Forms.Label();
        this.passwordPanel = new System.Windows.Forms.TableLayoutPanel();
        this.lblAppPasswordHint = new System.Windows.Forms.Label();
        this.txtAppPassword = new System.Windows.Forms.TextBox();
        this.lblToEmail = new System.Windows.Forms.Label();
        this.txtToEmail = new System.Windows.Forms.TextBox();
        this.lblSubject = new System.Windows.Forms.Label();
        this.txtSubject = new System.Windows.Forms.TextBox();
        this.lblBody = new System.Windows.Forms.Label();
        this.txtBody = new System.Windows.Forms.TextBox();
        this.lblAttachments = new System.Windows.Forms.Label();
        this.attachmentPanel = new System.Windows.Forms.TableLayoutPanel();
        this.lstAttachments = new System.Windows.Forms.ListBox();
        this.attachmentButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.btnAddAttachment = new System.Windows.Forms.Button();
        this.btnRemoveAttachment = new System.Windows.Forms.Button();
        this.btnClearAttachments = new System.Windows.Forms.Button();
        this.actionPanel = new System.Windows.Forms.FlowLayoutPanel();
        this.btnSend = new System.Windows.Forms.Button();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblProtocolLog = new System.Windows.Forms.Label();
        this.txtProtocolLog = new System.Windows.Forms.TextBox();
        this.rootLayout.SuspendLayout();
        this.headerPanel.SuspendLayout();
        this.formGrid.SuspendLayout();
        this.smtpPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numSmtpPort)).BeginInit();
        this.passwordPanel.SuspendLayout();
        this.attachmentPanel.SuspendLayout();
        this.attachmentButtonsPanel.SuspendLayout();
        this.actionPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // rootLayout
        // 
        this.rootLayout.ColumnCount = 1;
        this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
        this.rootLayout.Controls.Add(this.formGrid, 0, 1);
        this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rootLayout.Location = new System.Drawing.Point(0, 0);
        this.rootLayout.Name = "rootLayout";
        this.rootLayout.Padding = new System.Windows.Forms.Padding(14);
        this.rootLayout.RowCount = 2;
        this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.rootLayout.Size = new System.Drawing.Size(960, 780);
        this.rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        this.headerPanel.AutoSize = true;
        this.headerPanel.BackColor = System.Drawing.Color.FromArgb(15, 76, 80);
        this.headerPanel.Controls.Add(this.lblHeaderSubtitle);
        this.headerPanel.Controls.Add(this.lblHeaderTitle);
        this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.headerPanel.Location = new System.Drawing.Point(17, 17);
        this.headerPanel.MinimumSize = new System.Drawing.Size(0, 62);
        this.headerPanel.Name = "headerPanel";
        this.headerPanel.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
        this.headerPanel.Size = new System.Drawing.Size(926, 62);
        this.headerPanel.TabIndex = 0;
        // 
        // lblHeaderSubtitle
        // 
        this.lblHeaderSubtitle.AutoSize = true;
        this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(209, 250, 229);
        this.lblHeaderSubtitle.Location = new System.Drawing.Point(15, 36);
        this.lblHeaderSubtitle.Name = "lblHeaderSubtitle";
        this.lblHeaderSubtitle.Size = new System.Drawing.Size(442, 15);
        this.lblHeaderSubtitle.TabIndex = 1;
        this.lblHeaderSubtitle.Text = "Sinh viên: Lê Minh Quân (25521492) — MailKit + MimeKit · STARTTLS (Cổng 587)";
        // 
        // lblHeaderTitle
        // 
        this.lblHeaderTitle.AutoSize = true;
        this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        this.lblHeaderTitle.Location = new System.Drawing.Point(14, 9);
        this.lblHeaderTitle.Name = "lblHeaderTitle";
        this.lblHeaderTitle.Size = new System.Drawing.Size(419, 25);
        this.lblHeaderTitle.TabIndex = 0;
        this.lblHeaderTitle.Text = "NT106.R14 — Ứng dụng Gửi Email Gmail (SMTP)";
        // 
        // formGrid
        // 
        this.formGrid.ColumnCount = 2;
        this.formGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.formGrid.Controls.Add(this.lblSmtpHost, 0, 0);
        this.formGrid.Controls.Add(this.smtpPanel, 1, 0);
        this.formGrid.Controls.Add(this.lblFromEmail, 0, 1);
        this.formGrid.Controls.Add(this.txtFromEmail, 1, 1);
        this.formGrid.Controls.Add(this.lblAppPassword, 0, 2);
        this.formGrid.Controls.Add(this.passwordPanel, 1, 2);
        this.formGrid.Controls.Add(this.lblToEmail, 0, 3);
        this.formGrid.Controls.Add(this.txtToEmail, 1, 3);
        this.formGrid.Controls.Add(this.lblSubject, 0, 4);
        this.formGrid.Controls.Add(this.txtSubject, 1, 4);
        this.formGrid.Controls.Add(this.lblBody, 0, 5);
        this.formGrid.Controls.Add(this.txtBody, 1, 5);
        this.formGrid.Controls.Add(this.lblAttachments, 0, 6);
        this.formGrid.Controls.Add(this.attachmentPanel, 1, 6);
        this.formGrid.Controls.Add(this.actionPanel, 1, 7);
        this.formGrid.Controls.Add(this.lblProtocolLog, 0, 8);
        this.formGrid.Controls.Add(this.txtProtocolLog, 1, 8);
        this.formGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.formGrid.Location = new System.Drawing.Point(17, 85);
        this.formGrid.Name = "formGrid";
        this.formGrid.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.formGrid.RowCount = 9;
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.formGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
        this.formGrid.Size = new System.Drawing.Size(926, 678);
        this.formGrid.TabIndex = 1;
        // 
        // lblSmtpHost
        // 
        this.lblSmtpHost.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSmtpHost.AutoSize = true;
        this.lblSmtpHost.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblSmtpHost.Location = new System.Drawing.Point(3, 18);
        this.lblSmtpHost.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
        this.lblSmtpHost.Name = "lblSmtpHost";
        this.lblSmtpHost.Size = new System.Drawing.Size(113, 17);
        this.lblSmtpHost.TabIndex = 0;
        this.lblSmtpHost.Text = "Máy chủ SMTP:";
        // 
        // smtpPanel
        // 
        this.smtpPanel.AutoSize = true;
        this.smtpPanel.Controls.Add(this.txtSmtpHost);
        this.smtpPanel.Controls.Add(this.lblSmtpPort);
        this.smtpPanel.Controls.Add(this.numSmtpPort);
        this.smtpPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.smtpPanel.Location = new System.Drawing.Point(168, 11);
        this.smtpPanel.Name = "smtpPanel";
        this.smtpPanel.Size = new System.Drawing.Size(755, 31);
        this.smtpPanel.TabIndex = 1;
        // 
        // txtSmtpHost
        // 
        this.txtSmtpHost.Location = new System.Drawing.Point(0, 3);
        this.txtSmtpHost.Margin = new System.Windows.Forms.Padding(0, 3, 12, 3);
        this.txtSmtpHost.Name = "txtSmtpHost";
        this.txtSmtpHost.Size = new System.Drawing.Size(260, 25);
        this.txtSmtpHost.TabIndex = 0;
        this.txtSmtpHost.Text = "smtp.gmail.com";
        // 
        // lblSmtpPort
        // 
        this.lblSmtpPort.AutoSize = true;
        this.lblSmtpPort.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblSmtpPort.Location = new System.Drawing.Point(272, 7);
        this.lblSmtpPort.Margin = new System.Windows.Forms.Padding(0, 7, 8, 3);
        this.lblSmtpPort.Name = "lblSmtpPort";
        this.lblSmtpPort.Size = new System.Drawing.Size(96, 17);
        this.lblSmtpPort.TabIndex = 1;
        this.lblSmtpPort.Text = "Cổng (Port):";
        // 
        // numSmtpPort
        // 
        this.numSmtpPort.Location = new System.Drawing.Point(376, 3);
        this.numSmtpPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        this.numSmtpPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numSmtpPort.Name = "numSmtpPort";
        this.numSmtpPort.Size = new System.Drawing.Size(90, 25);
        this.numSmtpPort.TabIndex = 2;
        this.numSmtpPort.Value = new decimal(new int[] { 587, 0, 0, 0 });
        // 
        // lblFromEmail
        // 
        this.lblFromEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblFromEmail.AutoSize = true;
        this.lblFromEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblFromEmail.Location = new System.Drawing.Point(3, 52);
        this.lblFromEmail.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
        this.lblFromEmail.Name = "lblFromEmail";
        this.lblFromEmail.Size = new System.Drawing.Size(124, 17);
        this.lblFromEmail.TabIndex = 2;
        this.lblFromEmail.Text = "Email gửi (From):";
        // 
        // txtFromEmail
        // 
        this.txtFromEmail.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtFromEmail.Location = new System.Drawing.Point(168, 48);
        this.txtFromEmail.Name = "txtFromEmail";
        this.txtFromEmail.PlaceholderText = "example@gmail.com";
        this.txtFromEmail.Size = new System.Drawing.Size(755, 25);
        this.txtFromEmail.TabIndex = 3;
        // 
        // lblAppPassword
        // 
        this.lblAppPassword.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblAppPassword.AutoSize = true;
        this.lblAppPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAppPassword.Location = new System.Drawing.Point(3, 93);
        this.lblAppPassword.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
        this.lblAppPassword.Name = "lblAppPassword";
        this.lblAppPassword.Size = new System.Drawing.Size(113, 17);
        this.lblAppPassword.TabIndex = 4;
        this.lblAppPassword.Text = "App Password:";
        // 
        // passwordPanel
        // 
        this.passwordPanel.AutoSize = true;
        this.passwordPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.passwordPanel.ColumnCount = 1;
        this.passwordPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.passwordPanel.Controls.Add(this.txtAppPassword, 0, 0);
        this.passwordPanel.Controls.Add(this.lblAppPasswordHint, 0, 1);
        this.passwordPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.passwordPanel.Location = new System.Drawing.Point(168, 79);
        this.passwordPanel.Margin = new System.Windows.Forms.Padding(0);
        this.passwordPanel.Name = "passwordPanel";
        this.passwordPanel.RowCount = 2;
        this.passwordPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.passwordPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
        this.passwordPanel.Size = new System.Drawing.Size(755, 45);
        this.passwordPanel.TabIndex = 5;
        // 
        // txtAppPassword
        // 
        this.txtAppPassword.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtAppPassword.Location = new System.Drawing.Point(3, 3);
        this.txtAppPassword.Name = "txtAppPassword";
        this.txtAppPassword.PlaceholderText = "Nhập 16 ký tự App Password";
        this.txtAppPassword.Size = new System.Drawing.Size(749, 25);
        this.txtAppPassword.TabIndex = 0;
        this.txtAppPassword.UseSystemPasswordChar = true;
        // 
        // lblAppPasswordHint
        // 
        this.lblAppPasswordHint.AutoSize = true;
        this.lblAppPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic);
        this.lblAppPasswordHint.ForeColor = System.Drawing.Color.DimGray;
        this.lblAppPasswordHint.Location = new System.Drawing.Point(3, 31);
        this.lblAppPasswordHint.Margin = new System.Windows.Forms.Padding(3, 0, 3, 2);
        this.lblAppPasswordHint.Name = "lblAppPasswordHint";
        this.lblAppPasswordHint.Size = new System.Drawing.Size(447, 13);
        this.lblAppPasswordHint.TabIndex = 1;
        this.lblAppPasswordHint.Text = "Dùng App Password tạo tại myaccount.google.com/apppasswords (không dùng mật khẩu chính).";
        // 
        // lblToEmail
        // 
        this.lblToEmail.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblToEmail.AutoSize = true;
        this.lblToEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblToEmail.Location = new System.Drawing.Point(3, 134);
        this.lblToEmail.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
        this.lblToEmail.Name = "lblToEmail";
        this.lblToEmail.Size = new System.Drawing.Size(119, 17);
        this.lblToEmail.TabIndex = 6;
        this.lblToEmail.Text = "Người nhận (To):";
        // 
        // txtToEmail
        // 
        this.txtToEmail.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtToEmail.Location = new System.Drawing.Point(168, 130);
        this.txtToEmail.Name = "txtToEmail";
        this.txtToEmail.PlaceholderText = "recipient@gmail.com";
        this.txtToEmail.Size = new System.Drawing.Size(755, 25);
        this.txtToEmail.TabIndex = 7;
        // 
        // lblSubject
        // 
        this.lblSubject.Anchor = System.Windows.Forms.AnchorStyles.Left;
        this.lblSubject.AutoSize = true;
        this.lblSubject.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblSubject.Location = new System.Drawing.Point(3, 165);
        this.lblSubject.Margin = new System.Windows.Forms.Padding(3, 0, 12, 0);
        this.lblSubject.Name = "lblSubject";
        this.lblSubject.Size = new System.Drawing.Size(128, 17);
        this.lblSubject.TabIndex = 8;
        this.lblSubject.Text = "Tiêu đề (Subject):";
        // 
        // txtSubject
        // 
        this.txtSubject.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtSubject.Location = new System.Drawing.Point(168, 161);
        this.txtSubject.Name = "txtSubject";
        this.txtSubject.PlaceholderText = "Nhập tiêu đề email tiếng Việt có dấu...";
        this.txtSubject.Size = new System.Drawing.Size(755, 25);
        this.txtSubject.TabIndex = 9;
        // 
        // lblBody
        // 
        this.lblBody.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
        this.lblBody.AutoSize = true;
        this.lblBody.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblBody.Location = new System.Drawing.Point(3, 195);
        this.lblBody.Margin = new System.Windows.Forms.Padding(3, 6, 12, 0);
        this.lblBody.Name = "lblBody";
        this.lblBody.Size = new System.Drawing.Size(123, 17);
        this.lblBody.TabIndex = 10;
        this.lblBody.Text = "Nội dung (Body):";
        // 
        // txtBody
        // 
        this.txtBody.AcceptsReturn = true;
        this.txtBody.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtBody.Location = new System.Drawing.Point(168, 192);
        this.txtBody.Multiline = true;
        this.txtBody.Name = "txtBody";
        this.txtBody.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtBody.Size = new System.Drawing.Size(755, 146);
        this.txtBody.TabIndex = 11;
        // 
        // lblAttachments
        // 
        this.lblAttachments.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
        this.lblAttachments.AutoSize = true;
        this.lblAttachments.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblAttachments.Location = new System.Drawing.Point(3, 347);
        this.lblAttachments.Margin = new System.Windows.Forms.Padding(3, 6, 12, 0);
        this.lblAttachments.Name = "lblAttachments";
        this.lblAttachments.Size = new System.Drawing.Size(108, 17);
        this.lblAttachments.TabIndex = 12;
        this.lblAttachments.Text = "Tệp đính kèm:";
        // 
        // attachmentPanel
        // 
        this.attachmentPanel.AutoSize = true;
        this.attachmentPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.attachmentPanel.ColumnCount = 2;
        this.attachmentPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.attachmentPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
        this.attachmentPanel.Controls.Add(this.lstAttachments, 0, 0);
        this.attachmentPanel.Controls.Add(this.attachmentButtonsPanel, 1, 0);
        this.attachmentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.attachmentPanel.Location = new System.Drawing.Point(168, 344);
        this.attachmentPanel.Name = "attachmentPanel";
        this.attachmentPanel.RowCount = 1;
        this.attachmentPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.attachmentPanel.Size = new System.Drawing.Size(755, 104);
        this.attachmentPanel.TabIndex = 13;
        // 
        // lstAttachments
        // 
        this.lstAttachments.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lstAttachments.FormattingEnabled = true;
        this.lstAttachments.ItemHeight = 17;
        this.lstAttachments.Location = new System.Drawing.Point(0, 0);
        this.lstAttachments.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.lstAttachments.MinimumSize = new System.Drawing.Size(0, 102);
        this.lstAttachments.Name = "lstAttachments";
        this.lstAttachments.Size = new System.Drawing.Size(607, 104);
        this.lstAttachments.TabIndex = 0;
        // 
        // attachmentButtonsPanel
        // 
        this.attachmentButtonsPanel.AutoSize = true;
        this.attachmentButtonsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        this.attachmentButtonsPanel.Controls.Add(this.btnAddAttachment);
        this.attachmentButtonsPanel.Controls.Add(this.btnRemoveAttachment);
        this.attachmentButtonsPanel.Controls.Add(this.btnClearAttachments);
        this.attachmentButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.attachmentButtonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.attachmentButtonsPanel.Location = new System.Drawing.Point(615, 0);
        this.attachmentButtonsPanel.Margin = new System.Windows.Forms.Padding(0);
        this.attachmentButtonsPanel.Name = "attachmentButtonsPanel";
        this.attachmentButtonsPanel.Size = new System.Drawing.Size(140, 104);
        this.attachmentButtonsPanel.TabIndex = 1;
        this.attachmentButtonsPanel.WrapContents = false;
        // 
        // btnAddAttachment
        // 
        this.btnAddAttachment.Location = new System.Drawing.Point(0, 0);
        this.btnAddAttachment.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
        this.btnAddAttachment.Name = "btnAddAttachment";
        this.btnAddAttachment.Size = new System.Drawing.Size(136, 29);
        this.btnAddAttachment.TabIndex = 0;
        this.btnAddAttachment.Text = "Thêm tệp...";
        this.btnAddAttachment.UseVisualStyleBackColor = true;
        this.btnAddAttachment.Click += new System.EventHandler(this.btnAddAttachment_Click);
        // 
        // btnRemoveAttachment
        // 
        this.btnRemoveAttachment.Location = new System.Drawing.Point(0, 35);
        this.btnRemoveAttachment.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
        this.btnRemoveAttachment.Name = "btnRemoveAttachment";
        this.btnRemoveAttachment.Size = new System.Drawing.Size(136, 29);
        this.btnRemoveAttachment.TabIndex = 1;
        this.btnRemoveAttachment.Text = "Xóa tệp chọn";
        this.btnRemoveAttachment.UseVisualStyleBackColor = true;
        this.btnRemoveAttachment.Click += new System.EventHandler(this.btnRemoveAttachment_Click);
        // 
        // btnClearAttachments
        // 
        this.btnClearAttachments.Location = new System.Drawing.Point(0, 70);
        this.btnClearAttachments.Margin = new System.Windows.Forms.Padding(0);
        this.btnClearAttachments.Name = "btnClearAttachments";
        this.btnClearAttachments.Size = new System.Drawing.Size(136, 29);
        this.btnClearAttachments.TabIndex = 2;
        this.btnClearAttachments.Text = "Xóa tất cả";
        this.btnClearAttachments.UseVisualStyleBackColor = true;
        this.btnClearAttachments.Click += new System.EventHandler(this.btnClearAttachments_Click);
        // 
        // actionPanel
        // 
        this.actionPanel.AutoSize = true;
        this.actionPanel.Controls.Add(this.btnSend);
        this.actionPanel.Controls.Add(this.lblStatus);
        this.actionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.actionPanel.Location = new System.Drawing.Point(168, 454);
        this.actionPanel.Name = "actionPanel";
        this.actionPanel.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.actionPanel.Size = new System.Drawing.Size(755, 44);
        this.actionPanel.TabIndex = 14;
        // 
        // btnSend
        // 
        this.btnSend.BackColor = System.Drawing.Color.FromArgb(15, 118, 110);
        this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSend.ForeColor = System.Drawing.Color.White;
        this.btnSend.Location = new System.Drawing.Point(0, 4);
        this.btnSend.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new System.Drawing.Size(150, 36);
        this.btnSend.TabIndex = 0;
        this.btnSend.Text = "Gửi Email";
        this.btnSend.UseVisualStyleBackColor = false;
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
        this.lblStatus.Location = new System.Drawing.Point(164, 13);
        this.lblStatus.Margin = new System.Windows.Forms.Padding(0, 9, 0, 0);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(158, 17);
        this.lblStatus.TabIndex = 1;
        this.lblStatus.Text = "Sẵn sàng kết nối SMTP.";
        // 
        // lblProtocolLog
        // 
        this.lblProtocolLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
        this.lblProtocolLog.AutoSize = true;
        this.lblProtocolLog.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblProtocolLog.Location = new System.Drawing.Point(3, 507);
        this.lblProtocolLog.Margin = new System.Windows.Forms.Padding(3, 6, 12, 0);
        this.lblProtocolLog.Name = "lblProtocolLog";
        this.lblProtocolLog.Size = new System.Drawing.Size(147, 34);
        this.lblProtocolLog.TabIndex = 15;
        this.lblProtocolLog.Text = "Nhật ký SMTP:\r\n(Đã che mật khẩu)";
        // 
        // txtProtocolLog
        // 
        this.txtProtocolLog.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.txtProtocolLog.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtProtocolLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtProtocolLog.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.txtProtocolLog.Location = new System.Drawing.Point(168, 504);
        this.txtProtocolLog.Multiline = true;
        this.txtProtocolLog.Name = "txtProtocolLog";
        this.txtProtocolLog.ReadOnly = true;
        this.txtProtocolLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this.txtProtocolLog.Size = new System.Drawing.Size(755, 171);
        this.txtProtocolLog.TabIndex = 16;
        this.txtProtocolLog.WordWrap = false;
        // 
        // MainForm
        // 
        this.AcceptButton = this.btnSend;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.ClientSize = new System.Drawing.Size(960, 780);
        this.Controls.Add(this.rootLayout);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.MinimumSize = new System.Drawing.Size(840, 680);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "NT106.R14 — Gmail SMTP Client (25521492 - Lê Minh Quân)";
        this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
        this.rootLayout.ResumeLayout(false);
        this.rootLayout.PerformLayout();
        this.headerPanel.ResumeLayout(false);
        this.headerPanel.PerformLayout();
        this.formGrid.ResumeLayout(false);
        this.formGrid.PerformLayout();
        this.smtpPanel.ResumeLayout(false);
        this.smtpPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numSmtpPort)).EndInit();
        this.passwordPanel.ResumeLayout(false);
        this.passwordPanel.PerformLayout();
        this.attachmentPanel.ResumeLayout(false);
        this.attachmentPanel.PerformLayout();
        this.attachmentButtonsPanel.ResumeLayout(false);
        this.actionPanel.ResumeLayout(false);
        this.actionPanel.PerformLayout();
        this.ResumeLayout(false);
    }
}
