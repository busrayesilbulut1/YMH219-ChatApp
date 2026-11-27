namespace YMH219_ChatApp
{
    partial class StartForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblPort = new Label();
            txtPort = new TextBox();
            btnStartServer = new Button();
            btnOpenClient = new Button();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(55, 20);
            lblTitle.Text = "YMH219 - TCP Sohbet Uygulaması";

            lblPort.AutoSize = true;
            lblPort.Location = new Point(85, 65);
            lblPort.Text = "Sunucu Portu:";

            txtPort.Location = new Point(175, 62);
            txtPort.Size = new Size(100, 23);
            txtPort.Text = "5000";

            btnStartServer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnStartServer.Location = new Point(55, 105);
            btnStartServer.Size = new Size(125, 45);
            btnStartServer.Text = "Sunucu Başlat";
            btnStartServer.Click += btnStartServer_Click;

            btnOpenClient.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenClient.Location = new Point(195, 105);
            btnOpenClient.Size = new Size(125, 45);
            btnOpenClient.Text = "İstemci Aç";
            btnOpenClient.Click += btnOpenClient_Click;

            ClientSize = new Size(375, 180);
            Controls.Add(lblTitle);
            Controls.Add(lblPort);
            Controls.Add(txtPort);
            Controls.Add(btnStartServer);
            Controls.Add(btnOpenClient);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Chat Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle, lblPort;
        private TextBox txtPort;
        private Button btnStartServer, btnOpenClient;
    }
}