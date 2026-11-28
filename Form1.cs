using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using YMH219_ChatApp.Models;
using YMH219_ChatApp.Services;

namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        private readonly ChatServer _server;
        private readonly ChatClient _client;
        private readonly List<ChatMessage> _chatHistory = new List<ChatMessage>();

        public Form1()
        {
            InitializeComponent();

            _server = new ChatServer();
            _server.OnLog += Server_OnLog;
            _server.OnClientConnected += Server_OnClientChanged;
            _server.OnClientDisconnected += Server_OnClientChanged;

            _client = new ChatClient();
            _client.OnMessageReceived += Client_OnMessageReceived;
            _client.OnStatusChanged += Client_OnStatusChanged;
            _client.OnUserListUpdated += Client_OnUserListUpdated;
            _client.OnError += Client_OnError;
        }

        #region İstemci (Client) Olayları

        private async void BtnConnect_Click(object? sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            int port = (int)numPort.Value;
            string user = txtUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Lütfen bir kullanıcı adı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            txtHost.Enabled = false;
            numPort.Enabled = false;
            txtUsername.Enabled = false;

            await _client.ConnectAsync(host, port, user);

            if (_client.IsConnected)
            {
                btnDisconnect.Enabled = true;
                lblClientStatus.Text = "BAĞLANDI";
                lblClientStatus.BackColor = Color.FromArgb(40, 167, 69);
            }
            else
            {
                btnConnect.Enabled = true;
                txtHost.Enabled = true;
                numPort.Enabled = true;
                txtUsername.Enabled = true;
            }
        }

        private void BtnDisconnect_Click(object? sender, EventArgs e)
        {
            _client.Disconnect();
            ResetClientUi();
        }

        private void ResetClientUi()
        {
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            txtHost.Enabled = true;
            numPort.Enabled = true;
            txtUsername.Enabled = true;
            lblClientStatus.Text = "BAĞLI DEĞİL";
            lblClientStatus.BackColor = Color.FromArgb(220, 53, 69);
            lbOnlineUsers.Items.Clear();
        }

        private async void BtnSend_Click(object? sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(text)) return;

            if (text.StartsWith("/msg ", StringComparison.OrdinalIgnoreCase))
            {
                var parts = text.Split(' ', 3);
                if (parts.Length >= 3)
                {
                    string target = parts[1];
                    string msg = parts[2];
                    await _client.SendMessageAsync(msg, target);
                    txtMessage.Clear();
                    return;
                }
            }

            await _client.SendMessageAsync(text);
            txtMessage.Clear();
        }

        private void TxtMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnSend_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void LbOnlineUsers_DoubleClick(object? sender, EventArgs e)
        {
            if (lbOnlineUsers.SelectedItem is string selectedUser)
            {
                if (!selectedUser.Equals(_client.Username, StringComparison.OrdinalIgnoreCase))
                {
                    txtMessage.Text = $"/msg {selectedUser} ";
                    txtMessage.SelectionStart = txtMessage.Text.Length;
                    txtMessage.Focus();
                }
            }
        }

        private void BtnSaveHistory_Click(object? sender, EventArgs e)
        {
            if (_chatHistory.Count == 0)
            {
                MessageBox.Show("Kaydedilecek sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"ChatHistory_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                sfd.Title = "Sohbet Geçmişini Kaydet";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ChatHistoryLogger.SaveHistory(sfd.FileName, _chatHistory, _client.Username);
                        MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya yazılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Client_OnMessageReceived(ChatMessage msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<ChatMessage>(Client_OnMessageReceived), msg);
                return;
            }

            _chatHistory.Add(msg);
            AppendChatMessage(msg);
        }

        private void AppendChatMessage(ChatMessage msg)
        {
            string timeStr = $"[{msg.Timestamp:HH:mm:ss}] ";

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = Color.Gray;
            rtbChat.AppendText(timeStr);

            switch (msg.Type)
            {
                case MessageType.System:
                    rtbChat.SelectionColor = Color.DarkOrange;
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Italic);
                    rtbChat.AppendText($"[SİSTEM] {msg.Content}\n");
                    break;

                case MessageType.Private:
                    rtbChat.SelectionColor = Color.Purple;
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"[ÖZEL] {msg.Sender} -> {msg.Recipient}: ");
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
                    rtbChat.AppendText($"{msg.Content}\n");
                    break;

                default:
                    bool isMe = msg.Sender.Equals(_client.Username, StringComparison.OrdinalIgnoreCase);
                    rtbChat.SelectionColor = isMe ? Color.FromArgb(0, 102, 204) : Color.FromArgb(40, 167, 69);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"{msg.Sender}: ");
                    rtbChat.SelectionColor = Color.Black;
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
                    rtbChat.AppendText($"{msg.Content}\n");
                    break;
            }

            rtbChat.ScrollToCaret();
        }

        private void Client_OnStatusChanged(string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(Client_OnStatusChanged), status);
                return;
            }
            statusText.Text = status;
        }

        private void Client_OnUserListUpdated(List<string> users)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<string>>(Client_OnUserListUpdated), users);
                return;
            }

            lbOnlineUsers.Items.Clear();
            foreach (var u in users)
            {
                lbOnlineUsers.Items.Add(u.Equals(_client.Username, StringComparison.OrdinalIgnoreCase) ? $"{u} (Ben)" : u);
            }
        }

        private void Client_OnError(string err)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(Client_OnError), err);
                return;
            }
            statusText.Text = err;
            ResetClientUi();
        }

        #endregion

        #region Sunucu (Server) Olayları

        private async void BtnStartServer_Click(object? sender, EventArgs e)
        {
            int port = (int)numServerPort.Value;
            await _server.StartAsync(port);

            btnStartServer.Enabled = false;
            btnStopServer.Enabled = true;
            numServerPort.Enabled = false;
            lblServerStatus.Text = "SUNUCU AÇIK";
            lblServerStatus.BackColor = Color.FromArgb(40, 167, 69);
        }

        private void BtnStopServer_Click(object? sender, EventArgs e)
        {
            _server.Stop();
            btnStartServer.Enabled = true;
            btnStopServer.Enabled = false;
            numServerPort.Enabled = true;
            lblServerStatus.Text = "SUNUCU KAPALI";
            lblServerStatus.BackColor = Color.FromArgb(220, 53, 69);
            lvConnectedClients.Items.Clear();
        }

        private void Server_OnLog(string log)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(Server_OnLog), log);
                return;
            }
            lbServerLogs.Items.Add(log);
            lbServerLogs.TopIndex = lbServerLogs.Items.Count - 1;
        }

        private void Server_OnClientChanged(ClientSession session)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<ClientSession>(Server_OnClientChanged), session);
                return;
            }

            lvConnectedClients.Items.Clear();
            foreach (var client in _server.ActiveClients)
            {
                var item = new ListViewItem(client.Username);
                item.SubItems.Add(client.RemoteEndPoint);
                item.SubItems.Add(client.ConnectedAt.ToString("HH:mm:ss"));
                lvConnectedClients.Items.Add(item);
            }
        }

        #endregion

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _client.Disconnect();
            _server.Stop();
        }
    }
}
