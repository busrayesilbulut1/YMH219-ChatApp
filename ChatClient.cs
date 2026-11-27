using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public class ChatClient
    {
        private ChatConnection? _connection;
        private bool _isConnected;

        public bool IsConnected => _isConnected;
        public event Action<string>? OnMessageReceived;
        public event Action<string>? OnDisconnected;

        public async Task<(bool Success, string ErrorMessage)> ConnectAsync(string host, int port, string username)
        {
            try
            {
                var tcp = new TcpClient();
                await tcp.ConnectAsync(host, port);
                var conn = new ChatConnection(tcp);

                await conn.SendLineAsync(username);
                string? response = await conn.ReadLineAsync();

                if (response == null || !response.StartsWith("OK"))
                {
                    string err = response != null && response.StartsWith("ERR ")
                        ? response.Substring(4)
                        : "Sunucudan geçersiz yanıt alındı.";
                    conn.Dispose();
                    return (false, err);
                }

                _connection = conn;
                _isConnected = true;
                _ = ListenLoopAsync();
                return (true, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, $"Sunucuya bağlanılamadı: {ex.Message}");
            }
        }

        private async Task ListenLoopAsync()
        {
            try
            {
                while (_isConnected && _connection != null)
                {
                    string? line = await _connection.ReadLineAsync();
                    if (line == null) break;
                    OnMessageReceived?.Invoke(line);
                }
            }
            catch { }
            finally
            {
                if (_isConnected)
                {
                    _isConnected = false;
                    _connection?.Dispose();
                    OnDisconnected?.Invoke("Sunucu ile bağlantı kesildi.");
                }
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (_isConnected && _connection != null)
            {
                await _connection.SendLineAsync(message);
            }
        }

        public void Disconnect()
        {
            _isConnected = false;
            _connection?.Dispose();
            _connection = null;
        }
    }
}