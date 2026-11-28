using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using YMH219_ChatApp.Models;

namespace YMH219_ChatApp.Services
{
    /// <summary>
    /// TCP tabanlı asenkron sohbet sunucusu.
    /// Bağlantıları kabul eder, gelen mesajları tüm istemcilere veya özele yönlendirir.
    /// </summary>
    public class ChatServer
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly ConcurrentDictionary<string, ClientSession> _clients = new ConcurrentDictionary<string, ClientSession>();

        public bool IsRunning { get; private set; } = false;
        public int Port { get; private set; } = 5000;
        public IReadOnlyCollection<ClientSession> ActiveClients => _clients.Values.ToList().AsReadOnly();

        public event Action<string>? OnLog;
        public event Action<ClientSession>? OnClientConnected;
        public event Action<ClientSession>? OnClientDisconnected;
        public event Action<List<string>>? OnUserListUpdated;

        public async Task StartAsync(int port = 5000)
        {
            if (IsRunning) return;

            Port = port;
            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            IsRunning = true;

            Log($"Sunucu başlatıldı. Dinlenen port: {Port}");

            _ = AcceptClientsAsync(_cts.Token);
            await Task.CompletedTask;
        }

        public void Stop()
        {
            if (!IsRunning) return;

            IsRunning = false;
            _cts?.Cancel();

            foreach (var client in _clients.Values)
            {
                try
                {
                    var msg = new ChatMessage(MessageType.System, "Sunucu", "Sunucu kapatıldı.");
                    client.Writer.WriteLine(msg.ToJson());
                    client.Close();
                }
                catch { }
            }

            _clients.Clear();
            _listener?.Stop();
            Log("Sunucu durduruldu.");
        }

        private async Task AcceptClientsAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested && IsRunning)
            {
                try
                {
                    if (_listener == null) break;
                    var tcpClient = await _listener.AcceptTcpClientAsync(token);
                    var session = new ClientSession(tcpClient);

                    _clients[session.Id] = session;
                    Log($"Yeni bağlantı kabul edildi: {session.RemoteEndPoint}");

                    _ = HandleClientAsync(session, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    if (IsRunning)
                    {
                        Log($"Bağlantı kabul hatası: {ex.Message}");
                    }
                }
            }
        }

        private async Task HandleClientAsync(ClientSession session, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && IsRunning && session.Client.Connected)
                {
                    string? line = await session.Reader.ReadLineAsync(token);
                    if (line == null) break; // İstemci bağlantıyı kapattı

                    var msg = ChatMessage.FromJson(line);
                    if (msg == null) continue;

                    await ProcessMessageAsync(session, msg);
                }
            }
            catch (Exception ex)
            {
                Log($"İstemci oturum hatası ({session.Username}): {ex.Message}");
            }
            finally
            {
                RemoveClient(session);
            }
        }

        private async Task ProcessMessageAsync(ClientSession session, ChatMessage msg)
        {
            switch (msg.Type)
            {
                case MessageType.Join:
                    session.Username = string.IsNullOrWhiteSpace(msg.Sender) ? $"Kullanıcı_{session.Id[..4]}" : msg.Sender;
                    Log($"{session.Username} ({session.RemoteEndPoint}) sohbete katıldı.");
                    OnClientConnected?.Invoke(session);

                    // Diğerlerine katıldı bildirimi
                    await BroadcastAsync(new ChatMessage(MessageType.System, "Sunucu", $"{session.Username} sohbete katıldı."));
                    await BroadcastUserListAsync();
                    break;

                case MessageType.Chat:
                    Log($"[{session.Username}]: {msg.Content}");
                    await BroadcastAsync(msg);
                    break;

                case MessageType.Private:
                    await SendPrivateMessageAsync(session, msg);
                    break;

                case MessageType.Leave:
                    RemoveClient(session);
                    break;
            }
        }

        public async Task BroadcastAsync(ChatMessage msg)
        {
            string json = msg.ToJson();
            foreach (var client in _clients.Values)
            {
                try
                {
                    await client.Writer.WriteLineAsync(json);
                }
                catch
                {
                    // Gönderim hatası olan istemci daha sonra temizlenecektir
                }
            }
        }

        private async Task SendPrivateMessageAsync(ClientSession senderSession, ChatMessage msg)
        {
            if (string.IsNullOrWhiteSpace(msg.Recipient)) return;

            var target = _clients.Values.FirstOrDefault(c => c.Username.Equals(msg.Recipient, StringComparison.OrdinalIgnoreCase));
            if (target != null)
            {
                string json = msg.ToJson();
                await target.Writer.WriteLineAsync(json);
                // Gönderene de kendi kopyasını ilet
                await senderSession.Writer.WriteLineAsync(json);
                Log($"Özel Mesaj [{senderSession.Username} -> {target.Username}]: {msg.Content}");
            }
            else
            {
                var notFound = new ChatMessage(MessageType.System, "Sunucu", $"Hedef kullanıcı '{msg.Recipient}' bulunamadı.");
                await senderSession.Writer.WriteLineAsync(notFound.ToJson());
            }
        }

        private async Task BroadcastUserListAsync()
        {
            var users = _clients.Values.Select(c => c.Username).Where(u => !string.IsNullOrEmpty(u)).ToList();
            var msg = new ChatMessage(MessageType.UserList, "Sunucu", string.Join(",", users));
            await BroadcastAsync(msg);
            OnUserListUpdated?.Invoke(users);
        }

        private void RemoveClient(ClientSession session)
        {
            if (_clients.TryRemove(session.Id, out _))
            {
                session.Close();
                Log($"{session.Username} ayrıldı.");
                OnClientDisconnected?.Invoke(session);

                _ = BroadcastAsync(new ChatMessage(MessageType.System, "Sunucu", $"{session.Username} sohbetten ayrıldı."));
                _ = BroadcastUserListAsync();
            }
        }

        private void Log(string message)
        {
            OnLog?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
        }
    }
}
