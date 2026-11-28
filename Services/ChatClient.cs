using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using YMH219_ChatApp.Models;

namespace YMH219_ChatApp.Services
{
    /// <summary>
    /// TCP tabanlı asenkron sohbet istemcisi.
    /// Sunucuya bağlanır, mesaj gönderir ve arka planda gelen mesajları dinler.
    /// </summary>
    public class ChatClient
    {
        private TcpClient? _tcpClient;
        private StreamReader? _reader;
        private StreamWriter? _writer;
        private CancellationTokenSource? _cts;

        public bool IsConnected => _tcpClient != null && _tcpClient.Connected;
        public string Username { get; private set; } = string.Empty;
        public string Host { get; private set; } = "127.0.0.1";
        public int Port { get; private set; } = 5000;

        public event Action<ChatMessage>? OnMessageReceived;
        public event Action<string>? OnStatusChanged;
        public event Action<List<string>>? OnUserListUpdated;
        public event Action<string>? OnError;

        public async Task ConnectAsync(string host, int port, string username)
        {
            if (IsConnected) return;

            Host = host;
            Port = port;
            Username = string.IsNullOrWhiteSpace(username) ? "Misafir" : username.Trim();

            try
            {
                OnStatusChanged?.Invoke("Sunucuya bağlanılıyor...");
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(Host, Port);

                var stream = _tcpClient.GetStream();
                _reader = new StreamReader(stream, System.Text.Encoding.UTF8);
                _writer = new StreamWriter(stream, System.Text.Encoding.UTF8) { AutoFlush = true };
                _cts = new CancellationTokenSource();

                // Katılma mesajı gönder
                var joinMsg = new ChatMessage(MessageType.Join, Username, $"{Username} katıldı.");
                await _writer.WriteLineAsync(joinMsg.ToJson());

                OnStatusChanged?.Invoke($"Bağlandı: {Host}:{Port}");

                // Dinleme döngüsünü başlat
                _ = ReceiveLoopAsync(_cts.Token);
            }
            catch (Exception ex)
            {
                Disconnect();
                OnError?.Invoke($"Bağlantı kurulamadı: {ex.Message}");
            }
        }

        public async Task SendMessageAsync(string content, string? recipient = null)
        {
            if (!IsConnected || _writer == null)
            {
                OnError?.Invoke("Sunucuya bağlı değilsiniz.");
                return;
            }

            try
            {
                var msgType = string.IsNullOrWhiteSpace(recipient) ? MessageType.Chat : MessageType.Private;
                var msg = new ChatMessage(msgType, Username, content, recipient);
                await _writer.WriteLineAsync(msg.ToJson());
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Mesaj gönderilemedi: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            if (!IsConnected && _tcpClient == null) return;

            try
            {
                if (IsConnected && _writer != null)
                {
                    var leaveMsg = new ChatMessage(MessageType.Leave, Username, $"{Username} ayrılıyor.");
                    _writer.WriteLine(leaveMsg.ToJson());
                }
            }
            catch { }

            _cts?.Cancel();
            try { _reader?.Dispose(); } catch { }
            try { _writer?.Dispose(); } catch { }
            try { _tcpClient?.Close(); } catch { }

            _tcpClient = null;
            _reader = null;
            _writer = null;

            OnStatusChanged?.Invoke("Bağlantı kesildi.");
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && _reader != null)
                {
                    string? line = await _reader.ReadLineAsync(token);
                    if (line == null) break;

                    var msg = ChatMessage.FromJson(line);
                    if (msg == null) continue;

                    if (msg.Type == MessageType.UserList)
                    {
                        var users = msg.Content.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                        OnUserListUpdated?.Invoke(users);
                    }
                    else
                    {
                        OnMessageReceived?.Invoke(msg);
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                OnError?.Invoke($"Bağlantı koptu: {ex.Message}");
            }
            finally
            {
                Disconnect();
            }
        }
    }
}
