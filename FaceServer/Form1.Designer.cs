namespace FaceServer
{
    partial class Form1 : System.Windows.Forms.Form
    {
        private System.ComponentModel.IContainer components = null;

        // Declare UI controls
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Panel panelControls;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnFree;
        private System.Windows.Forms.Panel panelImages;
        private System.Windows.Forms.PictureBox pictureBoxFull;
        private System.Windows.Forms.PictureBox pictureBoxFace;
        private System.Windows.Forms.Label labelFullImage;
        private System.Windows.Forms.Label labelDetectedFace;
        private System.Windows.Forms.RichTextBox richTextBoxLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnFree = new System.Windows.Forms.Button();
            this.panelImages = new System.Windows.Forms.Panel();
            this.pictureBoxFull = new System.Windows.Forms.PictureBox();
            this.pictureBoxFace = new System.Windows.Forms.PictureBox();
            this.labelFullImage = new System.Windows.Forms.Label();
            this.labelDetectedFace = new System.Windows.Forms.Label();
            this.richTextBoxLog = new System.Windows.Forms.RichTextBox();

            this.panelHeader.SuspendLayout();
            this.panelControls.SuspendLayout();
            this.panelImages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFull)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFace)).BeginInit();
            this.SuspendLayout();

            // ========== panelHeader ==========
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(41, 128, 185); // Blue #2980B9
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Controls.Add(this.labelStatus);

            // labelTitle
            this.labelTitle.Text = "🖥️ FaceAuth Server";
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(20, 8);
            this.labelTitle.Size = new System.Drawing.Size(400, 35);
            this.labelTitle.AutoSize = false;

            // labelStatus
            this.labelStatus.Text = "⚫ Server Offline";
            this.labelStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelStatus.ForeColor = System.Drawing.Color.White;
            this.labelStatus.Location = new System.Drawing.Point(20, 42);
            this.labelStatus.Size = new System.Drawing.Size(300, 20);

            // ========== panelControls ==========
            this.panelControls.BackColor = System.Drawing.Color.FromArgb(236, 240, 241); // Light gray
            this.panelControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControls.Height = 90;
            this.panelControls.Padding = new System.Windows.Forms.Padding(15);
            this.panelControls.Controls.Add(this.btnStart);
            this.panelControls.Controls.Add(this.btnStop);
            this.panelControls.Controls.Add(this.btnTrain);
            this.panelControls.Controls.Add(this.btnFree);

            // btnStart
            this.btnStart.Text = "▶ Start Server";
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(46, 204, 113); // Green #2ECC71
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(15, 15);
            this.btnStart.Size = new System.Drawing.Size(140, 35);
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnStop
            this.btnStop.Text = "⏹ Stop Server";
            this.btnStop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(231, 76, 60); // Red #E74C3C
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(165, 15);
            this.btnStop.Size = new System.Drawing.Size(140, 35);
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnTrain
            this.btnTrain.Text = "🎓 Train Model";
            this.btnTrain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTrain.BackColor = System.Drawing.Color.FromArgb(155, 89, 182); // Purple #9B59B6
            this.btnTrain.ForeColor = System.Drawing.Color.White;
            this.btnTrain.Location = new System.Drawing.Point(315, 15);
            this.btnTrain.Size = new System.Drawing.Size(140, 35);
            this.btnTrain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrain.FlatAppearance.BorderSize = 0;
            this.btnTrain.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnFree
            this.btnFree.Text = "🗑 Free Resources";
            this.btnFree.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFree.BackColor = System.Drawing.Color.FromArgb(52, 152, 219); // Lighter Blue #3498DB
            this.btnFree.ForeColor = System.Drawing.Color.White;
            this.btnFree.Location = new System.Drawing.Point(465, 15);
            this.btnFree.Size = new System.Drawing.Size(140, 35);
            this.btnFree.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFree.FlatAppearance.BorderSize = 0;
            this.btnFree.Cursor = System.Windows.Forms.Cursors.Hand;

            // ========== panelImages ==========
            this.panelImages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImages.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.panelImages.Padding = new System.Windows.Forms.Padding(10);
            this.panelImages.Controls.Add(this.pictureBoxFace);
            this.panelImages.Controls.Add(this.labelDetectedFace);
            this.panelImages.Controls.Add(this.pictureBoxFull);
            this.panelImages.Controls.Add(this.labelFullImage);

            // labelFullImage
            this.labelFullImage.Text = "📸 Full Image";
            this.labelFullImage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelFullImage.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.labelFullImage.Location = new System.Drawing.Point(10, 10);
            this.labelFullImage.Size = new System.Drawing.Size(300, 25);

            // pictureBoxFull
            this.pictureBoxFull.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxFull.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFull.BackColor = System.Drawing.Color.Black;
            this.pictureBoxFull.Location = new System.Drawing.Point(10, 35);
            this.pictureBoxFull.Size = new System.Drawing.Size(300, 280);

            // labelDetectedFace
            this.labelDetectedFace.Text = "👤 Detected Face";
            this.labelDetectedFace.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelDetectedFace.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.labelDetectedFace.Location = new System.Drawing.Point(320, 10);
            this.labelDetectedFace.Size = new System.Drawing.Size(300, 25);

            // pictureBoxFace
            this.pictureBoxFace.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxFace.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxFace.BackColor = System.Drawing.Color.Black;
            this.pictureBoxFace.Location = new System.Drawing.Point(320, 35);
            this.pictureBoxFace.Size = new System.Drawing.Size(300, 280);

            // ========== richTextBoxLog ==========
            this.richTextBoxLog.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.richTextBoxLog.Height = 150;
            this.richTextBoxLog.BackColor = System.Drawing.Color.FromArgb(44, 62, 80); // Dark #2C3E50
            this.richTextBoxLog.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113); // Green text #2ECC71
            this.richTextBoxLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.richTextBoxLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBoxLog.ReadOnly = true;
            this.richTextBoxLog.Margin = new System.Windows.Forms.Padding(0);

            // ========== Form1 ==========
            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.Controls.Add(this.panelImages);
            this.Controls.Add(this.richTextBoxLog);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelHeader);
            this.Text = "FaceAuth Server";
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);

            this.panelHeader.ResumeLayout(false);
            this.panelControls.ResumeLayout(false);
            this.panelImages.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFull)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFace)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
