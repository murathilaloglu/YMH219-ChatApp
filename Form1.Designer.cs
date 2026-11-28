using System.Windows.Forms;

namespace YMH219_ChatApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        public TabControl tabControl;
        public TabPage tabClient, tabServer;
        public TextBox txtHost, txtUsername, txtMessage;
        public NumericUpDown numPort, numServerPort;
        public Button btnConnect, btnDisconnect, btnSend, btnSaveHistory;
        public Button btnStartServer, btnStopServer;
        public Label lblClientStatus, lblServerStatus;
        public RichTextBox rtbChat;
        public ListBox lbOnlineUsers, lbServerLogs;
        public ListView lvConnectedClients;
        public StatusStrip statusStrip;
        public ToolStripStatusLabel statusText, statusStudent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl = new TabControl();
            this.tabClient = new TabPage();
            this.tabServer = new TabPage();
            this.statusStrip = new StatusStrip();
            this.statusText = new ToolStripStatusLabel();
            this.statusStudent = new ToolStripStatusLabel();

            BuildClientTab();
            BuildServerTab();

            this.tabControl.Controls.Add(this.tabClient);
            this.tabControl.Controls.Add(this.tabServer);
            this.tabControl.Dock = DockStyle.Fill;

            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.statusText, this.statusStudent });
            this.statusText.Spring = true;
            this.statusText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusText.Text = "Hazır | Sunucu başlatabilir veya bağlanabilirsiniz.";
            this.statusStudent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.statusStudent.Text = "Mustafa Murat Hilaloğlu (240541025) - YMH219";

            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(780, 480);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "YMH219 - İstemci-Sunucu Chat Uygulaması (Mustafa Murat Hilaloğlu)";
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
        }
    }
}
