using System;
using System.IO;
using System.Net.Sockets;

namespace YMH219_ChatApp.Models
{
    /// <summary>
    /// Sunucu tarafında bağlı her bir istemcinin oturum bilgilerini tutar.
    /// </summary>
    public class ClientSession
    {
        public string Id { get; } = Guid.NewGuid().ToString("N");
        public string Username { get; set; } = "Bilinmeyen";
        public string RemoteEndPoint { get; }
        public TcpClient Client { get; }
        public StreamReader Reader { get; }
        public StreamWriter Writer { get; }
        public DateTime ConnectedAt { get; } = DateTime.Now;

        public ClientSession(TcpClient client)
        {
            Client = client;
            RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "Bilinmiyor";
            var stream = client.GetStream();
            Reader = new StreamReader(stream, System.Text.Encoding.UTF8);
            Writer = new StreamWriter(stream, System.Text.Encoding.UTF8) { AutoFlush = true };
        }

        public void Close()
        {
            try { Reader.Dispose(); } catch { }
            try { Writer.Dispose(); } catch { }
            try { Client.Close(); } catch { }
        }
    }
}
