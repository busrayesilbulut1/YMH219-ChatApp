namespace YMH219_ChatApp
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void btnStartServer_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Lütfen 1024-65535 arasında geçerli bir port girin.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var serverForm = new ServerForm(port);
            serverForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            serverForm.Show();
        }

        private void btnOpenClient_Click(object? sender, EventArgs e)
        {
            var clientForm = new ClientForm();
            clientForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            clientForm.Show();
        }
    }
}