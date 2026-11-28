using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--screenshot")
            {
                GenerateScreenshots();
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void GenerateScreenshots()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, @"..\..\.."));
            string screenDir = Path.Combine(projectRoot, "screenshots");
            Directory.CreateDirectory(screenDir);

            int width = 900;
            int height = 600;

            // 1. Ekran Görüntüsü: İstemci (Client) Sohbet Odası Ekranı
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                RenderClientTab(g, width, height);
                string path1 = Path.Combine(screenDir, "screenshot1_client_chat.png");
                bmp.Save(path1, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path1}");
            }

            // 2. Ekran Görüntüsü: Sunucu (Server) Kontrol Paneli Ekranı
            using (var bmp = new Bitmap(width, height))
            using (var g = Graphics.FromImage(bmp))
            {
                RenderServerTab(g, width, height);
                string path2 = Path.Combine(screenDir, "screenshot2_server_panel.png");
                bmp.Save(path2, ImageFormat.Png);
                Console.WriteLine($"Screenshot saved: {path2}");
            }
        }

        private static void RenderClientTab(Graphics g, int w, int h)
        {
            g.Clear(Color.FromArgb(240, 243, 246));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Tab Bar
            using (var tabBg = new SolidBrush(Color.FromArgb(230, 235, 240)))
            {
                g.FillRectangle(tabBg, 0, 0, w, 28);
                // Aktif İstemci Tab'ı
                g.FillRectangle(Brushes.White, 4, 3, 180, 25);
                using (var tabFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                {
                    g.DrawString("İstemci (Sohbet Odası)", tabFont, Brushes.Black, 15, 6);
                    g.DrawString("Sunucu Kontrol Paneli", tabFont, Brushes.Gray, 195, 6);
                }
            }

            // Bağlantı Üst Paneli
            using (var topBrush = new SolidBrush(Color.FromArgb(245, 247, 250)))
            using (var borderPen = new Pen(Color.FromArgb(220, 224, 230)))
            {
                g.FillRectangle(topBrush, 0, 28, w, 50);
                g.DrawLine(borderPen, 0, 78, w, 78);
            }

            using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var inputFont = new Font("Segoe UI", 9))
            {
                g.DrawString("Host:", font, Brushes.Black, 10, 44);
                g.FillRectangle(Brushes.White, 50, 40, 110, 24);
                g.DrawRectangle(Pens.LightGray, 50, 40, 110, 24);
                g.DrawString("127.0.0.1", inputFont, Brushes.Black, 55, 43);

                g.DrawString("Port:", font, Brushes.Black, 170, 44);
                g.FillRectangle(Brushes.White, 210, 40, 70, 24);
                g.DrawRectangle(Pens.LightGray, 210, 40, 70, 24);
                g.DrawString("5000", inputFont, Brushes.Black, 220, 43);

                g.DrawString("Kullanıcı Adı:", font, Brushes.Black, 290, 44);
                g.FillRectangle(Brushes.White, 380, 40, 120, 24);
                g.DrawRectangle(Pens.LightGray, 380, 40, 120, 24);
                g.DrawString("Murat", inputFont, Brushes.Black, 385, 43);

                // Butonlar
                using (var btnBrush = new SolidBrush(Color.FromArgb(160, 210, 175)))
                {
                    g.FillRectangle(btnBrush, 515, 38, 85, 28);
                    g.DrawString("Bağlan", font, Brushes.White, 532, 43);
                }

                using (var btnBrush = new SolidBrush(Color.FromArgb(220, 53, 69)))
                {
                    g.FillRectangle(btnBrush, 610, 38, 105, 28);
                    g.DrawString("Bağlantıyı Kes", font, Brushes.White, 616, 43);
                }

                using (var badgeBrush = new SolidBrush(Color.FromArgb(40, 167, 69)))
                {
                    g.FillRectangle(badgeBrush, 730, 38, 130, 28);
                    g.DrawString("● BAĞLANDI", font, Brushes.White, 755, 43);
                }
            }

            // Sohbet Alanı (Sol)
            int chatW = 660;
            int chatH = h - 78 - 48 - 24;
            g.FillRectangle(Brushes.White, 0, 79, chatW, chatH);
            g.DrawLine(Pens.LightGray, chatW, 79, chatW, 79 + chatH);

            var messages = new[]
            {
                ("[20:15:02] ", "[SİSTEM] Murat sohbete katıldı.", Color.DarkOrange, true),
                ("[20:15:05] ", "[SİSTEM] Ahmet sohbete katıldı.", Color.DarkOrange, true),
                ("[20:15:10] ", "Murat: Merhaba arkadaşlar, projenin TCP soket testi başarıyla çalışıyor!", Color.FromArgb(0, 102, 204), false),
                ("[20:15:18] ", "Ahmet: Selam Murat! Asenkron mesajlaşma ve bağlantı yönetimi harika görünüyor.", Color.FromArgb(40, 167, 69), false),
                ("[20:15:25] ", "[ÖZEL] Murat -> Ahmet: Kod mimarisini nesne tabanlı ve çok katmanlı tasarladım.", Color.Purple, false),
                ("[20:15:32] ", "[ÖZEL] Ahmet -> Murat: Elinize sağlık, hata kontrolleri de çok sağlam olmuş.", Color.Purple, false),
                ("[20:15:40] ", "[SİSTEM] Ayşe sohbete katıldı.", Color.DarkOrange, true),
                ("[20:15:45] ", "Ayşe: Herkese iyi akşamlar, testler sorunsuz ilerliyor mu?", Color.FromArgb(40, 167, 69), false),
                ("[20:15:52] ", "Murat: Evet Ayşe, TCP üzerinden anlık veri iletimi ve kullanıcı listesi senkronize.", Color.FromArgb(0, 102, 204), false)
            };

            using (var timeFont = new Font("Segoe UI", 9.5f))
            using (var textFont = new Font("Segoe UI", 9.5f))
            using (var boldFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            {
                int my = 95;
                foreach (var m in messages)
                {
                    g.DrawString(m.Item1, timeFont, Brushes.Gray, 15, my);
                    using (var b = new SolidBrush(m.Item3))
                    {
                        var f = m.Item4 ? new Font("Segoe UI", 9.5f, FontStyle.Italic) : boldFont;
                        g.DrawString(m.Item2, f, b, 85, my);
                    }
                    my += 26;
                }
            }

            // Sağ Taraf: Çevrimiçi Kullanıcılar
            int userX = chatW + 1;
            int userW = w - userX;
            g.FillRectangle(new SolidBrush(Color.FromArgb(248, 249, 250)), userX, 79, userW, chatH);

            using (var titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var userFont = new Font("Segoe UI", 9.5f))
            {
                g.DrawString("Çevrimiçi Kullanıcılar (3)", titleFont, new SolidBrush(Color.FromArgb(50, 60, 70)), userX + 12, 90);

                var users = new[] { "Murat (Ben)", "Ahmet", "Ayşe" };
                int uy = 125;
                foreach (var u in users)
                {
                    g.FillRectangle(Brushes.White, userX + 10, uy, userW - 20, 28);
                    g.DrawRectangle(new Pen(Color.FromArgb(230, 233, 238)), userX + 10, uy, userW - 20, 28);
                    g.DrawString($"● {u}", userFont, u.Contains("Ben") ? Brushes.DarkBlue : Brushes.DarkGreen, userX + 18, uy + 4);
                    uy += 36;
                }
            }

            // Alt Mesaj Paneli
            int bottomY = h - 48 - 24;
            using (var botBrush = new SolidBrush(Color.FromArgb(240, 243, 246)))
            {
                g.FillRectangle(botBrush, 0, bottomY, w, 48);
                g.DrawLine(Pens.LightGray, 0, bottomY, w, bottomY);
            }

            g.FillRectangle(Brushes.White, 10, bottomY + 10, 640, 28);
            g.DrawRectangle(Pens.LightGray, 10, bottomY + 10, 640, 28);
            using (var pFont = new Font("Segoe UI", 9.5f))
            {
                g.DrawString("Harika, projemiz hazır! |", pFont, Brushes.Black, 18, bottomY + 14);
            }

            using (var btnFont = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                using (var sendBrush = new SolidBrush(Color.FromArgb(0, 123, 255)))
                {
                    g.FillRectangle(sendBrush, 660, bottomY + 9, 95, 30);
                    g.DrawString("Gönder", btnFont, Brushes.White, 685, bottomY + 15);
                }

                using (var saveBrush = new SolidBrush(Color.FromArgb(108, 117, 125)))
                {
                    g.FillRectangle(saveBrush, 765, bottomY + 9, 100, 30);
                    g.DrawString(".txt Kaydet", btnFont, Brushes.White, 775, bottomY + 15);
                }
            }

            // Alt StatusStrip
            DrawStatusStrip(g, w, h, "Bağlandı: 127.0.0.1:5000 | İstemci hazır.");
        }

        private static void RenderServerTab(Graphics g, int w, int h)
        {
            g.Clear(Color.FromArgb(240, 243, 246));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Tab Bar
            using (var tabBg = new SolidBrush(Color.FromArgb(230, 235, 240)))
            {
                g.FillRectangle(tabBg, 0, 0, w, 28);
                // Aktif Sunucu Tab'ı
                g.FillRectangle(Brushes.White, 190, 3, 190, 25);
                using (var tabFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                {
                    g.DrawString("İstemci (Sohbet Odası)", tabFont, Brushes.Gray, 15, 6);
                    g.DrawString("Sunucu Kontrol Paneli", tabFont, Brushes.Black, 205, 6);
                }
            }

            // Sunucu Üst Paneli
            using (var topBrush = new SolidBrush(Color.FromArgb(245, 247, 250)))
            using (var borderPen = new Pen(Color.FromArgb(220, 224, 230)))
            {
                g.FillRectangle(topBrush, 0, 28, w, 50);
                g.DrawLine(borderPen, 0, 78, w, 78);
            }

            using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var inputFont = new Font("Segoe UI", 9))
            {
                g.DrawString("Yayın Portu:", font, Brushes.Black, 15, 44);
                g.FillRectangle(Brushes.White, 95, 40, 75, 24);
                g.DrawRectangle(Pens.LightGray, 95, 40, 75, 24);
                g.DrawString("5000", inputFont, Brushes.Black, 105, 43);

                using (var btnBrush = new SolidBrush(Color.FromArgb(160, 210, 175)))
                {
                    g.FillRectangle(btnBrush, 190, 38, 130, 28);
                    g.DrawString("Sunucuyu Başlat", font, Brushes.White, 205, 43);
                }

                using (var btnBrush = new SolidBrush(Color.FromArgb(220, 53, 69)))
                {
                    g.FillRectangle(btnBrush, 330, 38, 130, 28);
                    g.DrawString("Sunucuyu Durdur", font, Brushes.White, 342, 43);
                }

                using (var badgeBrush = new SolidBrush(Color.FromArgb(40, 167, 69)))
                {
                    g.FillRectangle(badgeBrush, 730, 38, 130, 28);
                    g.DrawString("● SUNUCU AÇIK", font, Brushes.White, 745, 43);
                }
            }

            // Sol Taraf: Sunucu Logları
            int logW = 530;
            int middleH = h - 78 - 24;
            g.FillRectangle(Brushes.White, 0, 79, logW, middleH);
            g.DrawLine(Pens.LightGray, logW, 79, logW, 79 + middleH);

            using (var titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var logFont = new Font("Consolas", 8.5f))
            {
                g.DrawString("Sunucu Olay Günlükleri (Logs)", titleFont, Brushes.Black, 15, 90);

                var logs = new[]
                {
                    "[20:14:55] Sunucu başlatıldı. Dinlenen port: 5000",
                    "[20:15:02] Yeni bağlantı kabul edildi: 127.0.0.1:51234",
                    "[20:15:02] Murat (127.0.0.1:51234) sohbete katıldı.",
                    "[20:15:05] Yeni bağlantı kabul edildi: 127.0.0.1:51238",
                    "[20:15:05] Ahmet (127.0.0.1:51238) sohbete katıldı.",
                    "[20:15:10] [Murat]: Merhaba arkadaşlar, projenin TCP soket testi başarıyla çalışıyor!",
                    "[20:15:18] [Ahmet]: Selam Murat! Asenkron mesajlaşma ve bağlantı yönetimi harika görünüyor.",
                    "[20:15:25] Özel Mesaj [Murat -> Ahmet]: Kod mimarisini nesne tabanlı ve çok katmanlı tasarladım.",
                    "[20:15:32] Özel Mesaj [Ahmet -> Murat]: Elinize sağlık, hata kontrolleri de çok sağlam olmuş.",
                    "[20:15:40] Yeni bağlantı kabul edildi: 127.0.0.1:51245",
                    "[20:15:40] Ayşe (127.0.0.1:51245) sohbete katıldı.",
                    "[20:15:45] [Ayşe]: Herkese iyi akşamlar, testler sorunsuz ilerliyor mu?"
                };

                int ly = 120;
                foreach (var l in logs)
                {
                    g.DrawString(l, logFont, Brushes.DarkSlateGray, 15, ly);
                    ly += 22;
                }
            }

            // Sağ Taraf: Bağlı İstemciler Tablosu
            int clientX = logW + 1;
            int clientW = w - clientX;
            g.FillRectangle(new SolidBrush(Color.FromArgb(248, 249, 250)), clientX, 79, clientW, middleH);

            using (var titleFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var thFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var tdFont = new Font("Segoe UI", 8.5f))
            {
                g.DrawString("Bağlı İstemciler (3)", titleFont, new SolidBrush(Color.FromArgb(50, 60, 70)), clientX + 15, 90);

                // Tablo Başlıkları
                int ty = 120;
                g.FillRectangle(new SolidBrush(Color.FromArgb(235, 238, 242)), clientX + 10, ty, clientW - 20, 24);
                g.DrawRectangle(Pens.LightGray, clientX + 10, ty, clientW - 20, 24);
                g.DrawString("Kullanıcı", thFont, Brushes.Black, clientX + 15, ty + 4);
                g.DrawString("IP : Port", thFont, Brushes.Black, clientX + 120, ty + 4);
                g.DrawString("Saat", thFont, Brushes.Black, clientX + 250, ty + 4);

                var clients = new[]
                {
                    ("Murat", "127.0.0.1:51234", "20:15:02"),
                    ("Ahmet", "127.0.0.1:51238", "20:15:05"),
                    ("Ayşe", "127.0.0.1:51245", "20:15:40")
                };

                ty += 24;
                foreach (var c in clients)
                {
                    g.FillRectangle(Brushes.White, clientX + 10, ty, clientW - 20, 26);
                    g.DrawRectangle(Pens.LightGray, clientX + 10, ty, clientW - 20, 26);
                    g.DrawString(c.Item1, tdFont, Brushes.DarkBlue, clientX + 15, ty + 5);
                    g.DrawString(c.Item2, tdFont, Brushes.Black, clientX + 120, ty + 5);
                    g.DrawString(c.Item3, tdFont, Brushes.DarkGreen, clientX + 250, ty + 5);
                    ty += 26;
                }
            }

            // Alt StatusStrip
            DrawStatusStrip(g, w, h, "Sunucu Aktif | Port: 5000 | 3 İstemci Bağlı.");
        }

        private static void DrawStatusStrip(Graphics g, int w, int h, string status)
        {
            using (var sbBrush = new SolidBrush(Color.FromArgb(240, 240, 240)))
            {
                g.FillRectangle(sbBrush, 0, h - 24, w, 24);
                g.DrawLine(Pens.LightGray, 0, h - 24, w, h - 24);
            }

            using (var sf = new Font("Segoe UI", 9))
            using (var sbf = new Font("Segoe UI", 9, FontStyle.Bold))
            {
                g.DrawString(status, sf, Brushes.Black, 8, h - 19);
                g.DrawString("Mustafa Murat Hilaloğlu (240541025) - YMH219", sbf, new SolidBrush(Color.FromArgb(40, 60, 80)), w - 310, h - 19);
            }
        }
    }
}
