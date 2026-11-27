namespace YMH219_ChatApp
{
    partial class ServerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblStatus = new Label();
            lblClients = new Label();
            lblLogs = new Label();
            lvClients = new ListView();
            colName = new ColumnHeader();
            colAddress = new ColumnHeader();
            colTime = new ColumnHeader();
            lstServerLogs = new ListBox();
            SuspendLayout();

            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Location = new Point(15, 15);
            lblStatus.Text = "● Sunucu Aktif";

            lblClients.AutoSize = true;
            lblClients.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblClients.Location = new Point(15, 45);
            lblClients.Text = "Bağlı İstemciler";

            lvClients.Columns.AddRange(new ColumnHeader[] { colName, colAddress, colTime });
            lvClients.FullRowSelect = true;
            lvClients.GridLines = true;
            lvClients.Location = new Point(15, 68);
            lvClients.Size = new Size(340, 290);
            lvClients.View = View.Details;

            colName.Text = "Kullanıcı Adı";
            colName.Width = 110;
            colAddress.Text = "IP / Port";
            colAddress.Width = 135;
            colTime.Text = "Bağlanma Saati";
            colTime.Width = 85;

            lblLogs.AutoSize = true;
            lblLogs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLogs.Location = new Point(370, 45);
            lblLogs.Text = "Sunucu Olayları ve Mesaj Akışı";

            lstServerLogs.Font = new Font("Consolas", 9F);
            lstServerLogs.Location = new Point(370, 68);
            lstServerLogs.Size = new Size(365, 290);

            ClientSize = new Size(750, 375);
            Controls.Add(lblStatus);
            Controls.Add(lblClients);
            Controls.Add(lvClients);
            Controls.Add(lblLogs);
            Controls.Add(lstServerLogs);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Chat Sunucusu";
            FormClosing += ServerForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblStatus, lblClients, lblLogs;
        private ListView lvClients;
        private ColumnHeader colName, colAddress, colTime;
        private ListBox lstServerLogs;
    }
}