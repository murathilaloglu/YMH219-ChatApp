using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    partial class Form1
    {
        private void BuildClientTab()
        {
            tabClient.Text = "💬 İstemci (Sohbet Odası)";

            // Top Panel
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(245, 247, 250) };
            var lblH = new Label { Text = "Host:", Location = new Point(10, 16), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtHost = new TextBox { Text = "127.0.0.1", Location = new Point(50, 13), Width = 110 };
            var lblP = new Label { Text = "Port:", Location = new Point(170, 16), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            numPort = new NumericUpDown { Minimum = 1024, Maximum = 65535, Value = 5000, Location = new Point(210, 13), Width = 70 };
            var lblU = new Label { Text = "Kullanıcı Adı:", Location = new Point(290, 16), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtUsername = new TextBox { Text = "Murat", Location = new Point(380, 13), Width = 120 };

            btnConnect = new Button { Text = "Bağlan", Location = new Point(515, 11), Size = new Size(85, 28), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnConnect.Click += BtnConnect_Click;

            btnDisconnect = new Button { Text = "Bağlantıyı Kes", Location = new Point(610, 11), Size = new Size(105, 28), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Enabled = false };
            btnDisconnect.Click += BtnDisconnect_Click;

            lblClientStatus = new Label { Text = "BAĞLI DEĞİL", Location = new Point(730, 12), Size = new Size(130, 26), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };

            pnlTop.Controls.AddRange(new Control[] { lblH, txtHost, lblP, numPort, lblU, txtUsername, btnConnect, btnDisconnect, lblClientStatus });

            // Bottom Panel
            var pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Color.FromArgb(240, 243, 246), Padding = new Padding(8) };
            txtMessage = new TextBox { Location = new Point(10, 10), Width = 640, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, Font = new Font("Segoe UI", 10.5f), PlaceholderText = "Mesajınızı yazın... (Özel mesaj için: /msg kullanıcı metin)" };
            txtMessage.KeyDown += TxtMessage_KeyDown;

            btnSend = new Button { Text = "Gönder", Location = new Point(660, 9), Size = new Size(95, 30), BackColor = Color.FromArgb(0, 123, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnSend.Click += BtnSend_Click;

            btnSaveHistory = new Button { Text = "💾 Kaydet", Location = new Point(765, 9), Size = new Size(100, 30), BackColor = Color.FromArgb(108, 117, 125), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnSaveHistory.Click += BtnSaveHistory_Click;

            pnlBottom.Controls.AddRange(new Control[] { txtMessage, btnSend, btnSaveHistory });

            // Middle Split
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 660 };
            rtbChat = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White, Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.None };

            var pnlUsers = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 249, 250), Padding = new Padding(6) };
            var lblUsers = new Label { Text = "👥 Çevrimiçi Kullanıcılar", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            lbOnlineUsers = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f) };
            lbOnlineUsers.DoubleClick += LbOnlineUsers_DoubleClick;
            pnlUsers.Controls.Add(lbOnlineUsers);
            pnlUsers.Controls.Add(lblUsers);

            split.Panel1.Controls.Add(rtbChat);
            split.Panel2.Controls.Add(pnlUsers);

            tabClient.Controls.Add(split);
            tabClient.Controls.Add(pnlBottom);
            tabClient.Controls.Add(pnlTop);
        }

        private void BuildServerTab()
        {
            tabServer.Text = "🖥️ Sunucu Kontrol Paneli";

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(245, 247, 250) };
            var lblP = new Label { Text = "Yayın Portu:", Location = new Point(15, 16), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            numServerPort = new NumericUpDown { Minimum = 1024, Maximum = 65535, Value = 5000, Location = new Point(95, 13), Width = 75 };

            btnStartServer = new Button { Text = "Sunucuyu Başlat", Location = new Point(190, 11), Size = new Size(130, 28), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnStartServer.Click += BtnStartServer_Click;

            btnStopServer = new Button { Text = "Sunucuyu Durdur", Location = new Point(330, 11), Size = new Size(130, 28), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Enabled = false };
            btnStopServer.Click += BtnStopServer_Click;

            lblServerStatus = new Label { Text = "SUNUCU KAPALI", Location = new Point(730, 12), Size = new Size(130, 26), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) };

            pnlTop.Controls.AddRange(new Control[] { lblP, numServerPort, btnStartServer, btnStopServer, lblServerStatus });

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 530 };

            var pnlLogs = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            var lblLogs = new Label { Text = "📜 Sunucu Olay Günlükleri (Logs)", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            lbServerLogs = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 9f) };
            pnlLogs.Controls.Add(lbServerLogs);
            pnlLogs.Controls.Add(lblLogs);

            var pnlClients = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            var lblClients = new Label { Text = "🟢 Bağlı İstemciler", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            lvConnectedClients = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
            lvConnectedClients.Columns.Add("Kullanıcı Adı", 110);
            lvConnectedClients.Columns.Add("IP : Port", 120);
            lvConnectedClients.Columns.Add("Bağlantı Saati", 95);
            pnlClients.Controls.Add(lvConnectedClients);
            pnlClients.Controls.Add(lblClients);

            split.Panel1.Controls.Add(pnlLogs);
            split.Panel2.Controls.Add(pnlClients);

            tabServer.Controls.Add(split);
            tabServer.Controls.Add(pnlTop);
        }
    }
}
