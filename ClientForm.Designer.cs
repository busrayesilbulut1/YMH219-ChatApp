namespace YMH219_ChatApp
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblIp = new Label();
            txtIp = new TextBox();
            lblPort = new Label();
            txtPort = new TextBox();
            lblUser = new Label();
            txtUsername = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            lstMessages = new ListBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            SuspendLayout();

            lblIp.AutoSize = true;
            lblIp.Location = new Point(12, 16);
            lblIp.Text = "IP:";

            txtIp.Location = new Point(35, 13);
            txtIp.Size = new Size(95, 23);
            txtIp.Text = "127.0.0.1";

            lblPort.AutoSize = true;
            lblPort.Location = new Point(138, 16);
            lblPort.Text = "Port:";

            txtPort.Location = new Point(172, 13);
            txtPort.Size = new Size(50, 23);
            txtPort.Text = "5000";

            lblUser.AutoSize = true;
            lblUser.Location = new Point(230, 16);
            lblUser.Text = "Ad:";

            txtUsername.Location = new Point(256, 13);
            txtUsername.Size = new Size(100, 23);
            txtUsername.Text = "Kullanici1";

            btnConnect.Location = new Point(365, 11);
            btnConnect.Size = new Size(80, 27);
            btnConnect.Text = "Bağlan";
            btnConnect.Click += btnConnect_Click;

            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(451, 11);
            btnDisconnect.Size = new Size(95, 27);
            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.Click += btnDisconnect_Click;

            lstMessages.Font = new Font("Segoe UI", 9.5F);
            lstMessages.Location = new Point(12, 48);
            lstMessages.Size = new Size(534, 285);

            txtMessage.Enabled = false;
            txtMessage.Location = new Point(12, 342);
            txtMessage.Size = new Size(445, 23);
            txtMessage.KeyDown += txtMessage_KeyDown;

            btnSend.Enabled = false;
            btnSend.Location = new Point(465, 340);
            btnSend.Size = new Size(81, 27);
            btnSend.Text = "Gönder";
            btnSend.Click += btnSend_Click;

            ClientSize = new Size(560, 380);
            Controls.Add(lblIp);
            Controls.Add(txtIp);
            Controls.Add(lblPort);
            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(btnConnect);
            Controls.Add(btnDisconnect);
            Controls.Add(lstMessages);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Chat İstemcisi";
            FormClosing += ClientForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblIp, lblPort, lblUser;
        private TextBox txtIp, txtPort, txtUsername, txtMessage;
        private Button btnConnect, btnDisconnect, btnSend;
        private ListBox lstMessages;
    }
}