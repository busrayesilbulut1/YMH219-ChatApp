namespace YMH219_ChatApp
{
    public partial class ServerForm : Form
    {
        private readonly ChatServer _server = new();
        private readonly int _port;

        public ServerForm(int port)
        {
            _port = port;
            InitializeComponent();
            _server.OnLog += AddLog;
            _server.OnClientsChanged += RefreshClientsList;

            try
            {
                _server.Start(_port);
                lblStatus.Text = $"● Sunucu Aktif (Port: {_port})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(() => AddLog(message));
                return;
            }
            lstServerLogs.Items.Add(message);
            lstServerLogs.TopIndex = lstServerLogs.Items.Count - 1;
        }

        private void RefreshClientsList()
        {
            if (InvokeRequired)
            {
                Invoke(RefreshClientsList);
                return;
            }
            lvClients.Items.Clear();
            foreach (var c in _server.GetClientsSnapshot())
            {
                var item = new ListViewItem(c.Username);
                item.SubItems.Add(c.RemoteEndPoint);
                item.SubItems.Add(c.ConnectedAt.ToString("HH:mm:ss"));
                lvClients.Items.Add(item);
            }
        }

        private void ServerForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _server.Stop();
        }
    }
}