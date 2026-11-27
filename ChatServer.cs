using System.Net;
using System.Net.Sockets;

namespace YMH219_ChatApp
{
    public class ChatServer
    {
        private TcpListener? _listener;
        private readonly List<ChatConnection> _clients = new();
        private readonly object _lock = new();
        private bool _isRunning;

        public event Action<string>? OnLog;
        public event Action? OnClientsChanged;

        public IReadOnlyList<ChatConnection> GetClientsSnapshot()
        {
            lock (_lock)
            {
                return _clients.ToList();
            }
        }

        public void Start(int port)
        {
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _isRunning = true;
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] Sunucu {port} portunda başlatıldı.");
            _ = AcceptLoopAsync();
        }

        public void Stop()
        {
            _isRunning = false;
            try { _listener?.Stop(); } catch { }

            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    c.Dispose();
                }
                _clients.Clear();
            }
            OnClientsChanged?.Invoke();
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] Sunucu durduruldu.");
        }

        private async Task AcceptLoopAsync()
        {
            while (_isRunning && _listener != null)
            {
                try
                {
                    TcpClient tcpClient = await _listener.AcceptTcpClientAsync();
                    var conn = new ChatConnection(tcpClient);
                    _ = HandleClientAsync(conn);
                }
                catch
                {
                    if (_isRunning)
                    {
                        OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] Bağlantı kabul hatası oluştu.");
                    }
                }
            }
        }

        private async Task HandleClientAsync(ChatConnection conn)
        {
            try
            {
                string? requestedName = await conn.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(requestedName))
                {
                    await conn.SendLineAsync("ERR Kullanıcı adı boş olamaz.");
                    conn.Dispose();
                    return;
                }

                requestedName = requestedName.Trim();

                lock (_lock)
                {
                    if (_clients.Any(c => c.Username.Equals(requestedName, StringComparison.OrdinalIgnoreCase)))
                    {
                        _ = conn.SendLineAsync("ERR Bu kullanıcı adı zaten kullanımda.");
                        conn.Dispose();
                        return;
                    }
                    conn.Username = requestedName;
                    _clients.Add(conn);
                }

                await conn.SendLineAsync("OK");
                OnClientsChanged?.Invoke();
                string joinMsg = $"[{DateTime.Now:HH:mm:ss}] * {conn.Username} sohbete katıldı.";
                OnLog?.Invoke(joinMsg);
                await BroadcastAsync(joinMsg);

                while (_isRunning)
                {
                    string? line = await conn.ReadLineAsync();
                    if (line == null) break;

                    string formatted = $"[{DateTime.Now:HH:mm:ss}] {conn.Username}: {line}";
                    OnLog?.Invoke(formatted);
                    await BroadcastAsync(formatted);
                }
            }
            catch { }
            finally
            {
                bool removed;
                lock (_lock)
                {
                    removed = _clients.Remove(conn);
                }

                if (removed)
                {
                    OnClientsChanged?.Invoke();
                    string leaveMsg = $"[{DateTime.Now:HH:mm:ss}] * {conn.Username} sohbetten ayrıldı.";
                    OnLog?.Invoke(leaveMsg);
                    await BroadcastAsync(leaveMsg);
                }
                conn.Dispose();
            }
        }

        private async Task BroadcastAsync(string message)
        {
            foreach (var client in GetClientsSnapshot())
            {
                try
                {
                    await client.SendLineAsync(message);
                }
                catch { }
            }
        }
    }
}