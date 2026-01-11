namespace FaceClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.GroupBox groupConnection;
        private System.Windows.Forms.Label labelIP;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Button btnStartCam;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label labelUserName;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
        private System.Windows.Forms.Panel panelButtons;

        private void InitializeComponent()
        {
    this.labelTitle = new Label();
    this.panelHeader = new Panel();
    this.groupConnection = new GroupBox();
    this.labelIP = new Label();
    this.labelPort = new Label();
    this.txtIP = new TextBox();
    this.txtPort = new TextBox();
    this.btnConnect = new Button();
    this.btnDisconnect = new Button();
    this.pictureBoxPreview = new PictureBox();
    this.btnStartCam = new Button();
    this.btnSend = new Button();
    this.btnRegister = new Button();
    this.txtUserName = new TextBox();
    this.labelUserName = new Label();
    this.panelButtons = new Panel();
    this.richTextBoxLog = new RichTextBox();
    
    ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
    this.panelHeader.SuspendLayout();
    this.panelButtons.SuspendLayout();
    this.groupConnection.SuspendLayout();
    this.SuspendLayout();

    // ==============================================================
    // panelHeader - Blue gradient background with title
    // ==============================================================
    this.panelHeader.BackColor = Color.FromArgb(41, 128, 185);
    this.panelHeader.Controls.Add(this.labelTitle);
    this.panelHeader.Dock = DockStyle.Top;
    this.panelHeader.Location = new Point(0, 0);
    this.panelHeader.Name = "panelHeader";
    this.panelHeader.Size = new Size(750, 70);
    this.panelHeader.TabIndex = 0;

    // labelTitle
    this.labelTitle.AutoSize = true;
    this.labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
    this.labelTitle.ForeColor = Color.White;
    this.labelTitle.Location = new Point(20, 15);
    this.labelTitle.Name = "labelTitle";
    this.labelTitle.Size = new Size(350, 45);
    this.labelTitle.TabIndex = 0;
    this.labelTitle.Text = "🔐 FaceAuth Client";

    // ==============================================================
    // groupConnection
    // ==============================================================
    this.groupConnection.Controls.Add(this.labelIP);
    this.groupConnection.Controls.Add(this.labelPort);
    this.groupConnection.Controls.Add(this.txtIP);
    this.groupConnection.Controls.Add(this.txtPort);
    this.groupConnection.Controls.Add(this.btnConnect);
    this.groupConnection.Controls.Add(this.btnDisconnect);
    this.groupConnection.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    this.groupConnection.ForeColor = Color.FromArgb(52, 73, 94);
    this.groupConnection.Location = new Point(20, 85);
    this.groupConnection.Name = "groupConnection";
    this.groupConnection.Size = new Size(710, 110);
    this.groupConnection.TabIndex = 1;
    this.groupConnection.TabStop = false;
    this.groupConnection.Text = "Server Connection";

    // labelIP
    this.labelIP.AutoSize = true;
    this.labelIP.Font = new Font("Segoe UI", 9.5F);
    this.labelIP.Location = new Point(20, 35);
    this.labelIP.Name = "labelIP";
    this.labelIP.Size = new Size(24, 20);
    this.labelIP.TabIndex = 0;
    this.labelIP.Text = "IP:";

    // labelPort
    this.labelPort.AutoSize = true;
    this.labelPort.Font = new Font("Segoe UI", 9.5F);
    this.labelPort.Location = new Point(20, 70);
    this.labelPort.Name = "labelPort";
    this.labelPort.Size = new Size(38, 20);
    this.labelPort.TabIndex = 1;
    this.labelPort.Text = "Port:";

    // txtIP
    this.txtIP.Location = new Point(80, 32);
    this.txtIP.Name = "txtIP";
    this.txtIP.Size = new Size(200, 27);
    this.txtIP.TabIndex = 2;
    this.txtIP.Text = "127.0.0.1";
    this.txtIP.Font = new Font("Segoe UI", 10F);

    // txtPort
    this.txtPort.Location = new Point(80, 67);
    this.txtPort.Name = "txtPort";
    this.txtPort.Size = new Size(200, 27);
    this.txtPort.TabIndex = 3;
    this.txtPort.Text = "5000";
    this.txtPort.Font = new Font("Segoe UI", 10F);

    // btnConnect
    this.btnConnect.BackColor = Color.FromArgb(46, 204, 113);
    this.btnConnect.FlatStyle = FlatStyle.Flat;
    this.btnConnect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    this.btnConnect.ForeColor = Color.White;
    this.btnConnect.Location = new Point(380, 32);
    this.btnConnect.Name = "btnConnect";
    this.btnConnect.Size = new Size(140, 35);
    this.btnConnect.TabIndex = 4;
    this.btnConnect.Text = "Connect";
    this.btnConnect.UseVisualStyleBackColor = false;

    // btnDisconnect
    this.btnDisconnect.BackColor = Color.FromArgb(231, 76, 60);
    this.btnDisconnect.Enabled = false;
    this.btnDisconnect.FlatStyle = FlatStyle.Flat;
    this.btnDisconnect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    this.btnDisconnect.ForeColor = Color.White;
    this.btnDisconnect.Location = new Point(530, 32);
    this.btnDisconnect.Name = "btnDisconnect";
    this.btnDisconnect.Size = new Size(140, 35);
    this.btnDisconnect.TabIndex = 5;
    this.btnDisconnect.Text = "Disconnect";
    this.btnDisconnect.UseVisualStyleBackColor = false;

    // ==============================================================
    // pictureBoxPreview - Camera preview with border
    // ==============================================================
    this.pictureBoxPreview.BorderStyle = BorderStyle.FixedSingle;
    this.pictureBoxPreview.Location = new Point(20, 210);
    this.pictureBoxPreview.Name = "pictureBoxPreview";
    this.pictureBoxPreview.Size = new Size(500, 350);
    this.pictureBoxPreview.SizeMode = PictureBoxSizeMode.StretchImage;
    this.pictureBoxPreview.TabIndex = 2;
    this.pictureBoxPreview.TabStop = false;
    this.pictureBoxPreview.BackColor = Color.FromArgb(236, 240, 241);

    // ==============================================================
    // panelButtons
    // ==============================================================
    this.panelButtons.Controls.Add(this.btnStartCam);
    this.panelButtons.Controls.Add(this.btnSend);
    this.panelButtons.Controls.Add(this.btnRegister);
    this.panelButtons.Controls.Add(this.labelUserName);
    this.panelButtons.Controls.Add(this.txtUserName);
    this.panelButtons.Location = new Point(540, 210);
    this.panelButtons.Name = "panelButtons";
    this.panelButtons.Size = new Size(190, 350);
    this.panelButtons.TabIndex = 3;

    // btnStartCam
    this.btnStartCam.BackColor = Color.FromArgb(52, 152, 219);
    this.btnStartCam.FlatStyle = FlatStyle.Flat;
    this.btnStartCam.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
    this.btnStartCam.ForeColor = Color.White;
    this.btnStartCam.Location = new Point(10, 20);
    this.btnStartCam.Name = "btnStartCam";
    this.btnStartCam.Size = new Size(170, 50);
    this.btnStartCam.TabIndex = 3;
    this.btnStartCam.Text = "📷 Start Camera";
    this.btnStartCam.UseVisualStyleBackColor = false;

    // btnRegister
    this.btnRegister.BackColor = Color.FromArgb(46, 204, 113);
    this.btnRegister.FlatStyle = FlatStyle.Flat;
    this.btnRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
    this.btnRegister.ForeColor = Color.White;
    this.btnRegister.Location = new Point(10, 75);
    this.btnRegister.Name = "btnRegister";
    this.btnRegister.Size = new Size(170, 40);
    this.btnRegister.TabIndex = 5;
    this.btnRegister.Text = "🔄 Chế độ: Xác thực";
    this.btnRegister.UseVisualStyleBackColor = false;

    // labelUserName
    this.labelUserName.AutoSize = true;
    this.labelUserName.Font = new Font("Segoe UI", 9F);
    this.labelUserName.Location = new Point(10, 125);
    this.labelUserName.Name = "labelUserName";
    this.labelUserName.Size = new Size(72, 15);
    this.labelUserName.Text = "Tên người dùng:";
    this.labelUserName.Visible = false;

    // txtUserName
    this.txtUserName.Location = new Point(10, 145);
    this.txtUserName.Name = "txtUserName";
    this.txtUserName.Size = new Size(170, 27);
    this.txtUserName.Font = new Font("Segoe UI", 10F);
    this.txtUserName.Visible = false;

    // btnSend
    this.btnSend.BackColor = Color.FromArgb(46, 204, 113);
    this.btnSend.Enabled = false;
    this.btnSend.FlatStyle = FlatStyle.Flat;
    this.btnSend.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
    this.btnSend.ForeColor = Color.White;
    this.btnSend.Location = new Point(10, 180);
    this.btnSend.Name = "btnSend";
    this.btnSend.Size = new Size(170, 50);
    this.btnSend.TabIndex = 4;
    this.btnSend.Text = "✅ Xác thực";
    this.btnSend.UseVisualStyleBackColor = false;

    // ==============================================================
    // richTextBoxLog - Status log
    // ==============================================================
    this.richTextBoxLog.BackColor = Color.FromArgb(44, 62, 80);
    this.richTextBoxLog.Dock = DockStyle.Bottom;
    this.richTextBoxLog.Font = new Font("Consolas", 9F);
    this.richTextBoxLog.ForeColor = Color.FromArgb(46, 204, 113);
    this.richTextBoxLog.Location = new Point(0, 570);
    this.richTextBoxLog.Name = "richTextBoxLog";
    this.richTextBoxLog.ReadOnly = true;
    this.richTextBoxLog.Size = new Size(750, 150);
    this.richTextBoxLog.TabIndex = 5;
    this.richTextBoxLog.Text = "";

    // ==============================================================
    // Form1
    // ==============================================================
    this.AutoScaleDimensions = new SizeF(8F, 20F);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.BackColor = Color.FromArgb(236, 240, 241);
    this.ClientSize = new Size(750, 720);
    this.Controls.Add(this.richTextBoxLog);
    this.Controls.Add(this.panelButtons);
    this.Controls.Add(this.pictureBoxPreview);
    this.Controls.Add(this.groupConnection);
    this.Controls.Add(this.panelHeader);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.MaximizeBox = false;
    this.Name = "Form1";
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = "FaceAuth Client - Face Recognition & Verification";
    
    ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
    this.panelHeader.ResumeLayout(false);
    this.panelHeader.PerformLayout();
    this.panelButtons.ResumeLayout(false);
    this.groupConnection.ResumeLayout(false);
    this.groupConnection.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
}
    }
}