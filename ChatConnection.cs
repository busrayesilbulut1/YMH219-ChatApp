using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp
{
    public class ChatConnection : IDisposable
    {
        public TcpClient Client { get; }
        public StreamReader Reader { get; }
        public StreamWriter Writer { get; }
        public string RemoteEndPoint { get; }
        public DateTime ConnectedAt { get; }
        public string Username { get; set; } = string.Empty;

        public ChatConnection(TcpClient client)
        {
            Client = client;
            RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Bilinmiyor";
            ConnectedAt = DateTime.Now;

            var stream = client.GetStream();
            Reader = new StreamReader(stream, Encoding.UTF8);
            Writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
        }

        public async Task SendLineAsync(string line)
        {
            await Writer.WriteLineAsync(line);
        }

        public async Task<string?> ReadLineAsync()
        {
            return await Reader.ReadLineAsync();
        }

        public void Dispose()
        {
            try { Reader.Dispose(); } catch { }
            try { Writer.Dispose(); } catch { }
            try { Client.Close(); } catch { }
        }
    }
}