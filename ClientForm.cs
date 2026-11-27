namespace YMH219_ChatApp
{
    public partial class ClientForm : Form
    {
        private readonly ChatClient _client = new();

        public ClientForm()
        {
            InitializeComponent();
            _client.OnMessageReceived += AppendMessage;
            _client.OnDisconnected += HandleDisconnected;
        }

        private void AppendMessage(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(() => AppendMessage(msg));
                return;
            }
            lstMessages.Items.Add(msg);
            lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

        private void HandleDisconnected(string reason)
        {
            if (InvokeRequired)
            {
                Invoke(() => HandleDisconnected(reason));
                return;
            }
            AppendMessage($"[Sistem] {reason}");
            SetConnectedState(false);
        }

        private void SetConnectedState(bool connected)
        {
            txtIp.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtUsername.Enabled = !connected;
            btnConnect.Enabled = !connected;

            btnDisconnect.Enabled = connected;
            txtMessage.Enabled = connected;
            btnSend.Enabled = connected;
            if (connected) txtMessage.Focus();
        }

        private async void btnConnect_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Geçersiz port numarası.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            var result = await _client.ConnectAsync(txtIp.Text.Trim(), port, txtUsername.Text.Trim());

            if (result.Success)
            {
                this.Text = $"YMH219 Chat - {txtUsername.Text.Trim()}";
                SetConnectedState(true);
            }
            else
            {
                btnConnect.Enabled = true;
                MessageBox.Show(result.ErrorMessage, "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            await SendCurrentMessageAsync();
        }

        private async void txtMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SendCurrentMessageAsync();
            }
        }

        private async Task SendCurrentMessageAsync()
        {
            string text = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            try
            {
                await _client.SendMessageAsync(text);
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mesaj gönderilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object? sender, EventArgs e)
        {
            _client.Disconnect();
            AppendMessage("[Sistem] Bağlantı kesildi.");
            SetConnectedState(false);
        }

        private void ClientForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _client.Disconnect();
        }
    }
}