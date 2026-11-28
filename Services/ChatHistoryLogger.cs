using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using YMH219_ChatApp.Models;

namespace YMH219_ChatApp.Services
{
    /// <summary>
    /// Sohbet mesaj geçmişini yerel metin dosyasına (.txt) kaydeden servis.
    /// </summary>
    public static class ChatHistoryLogger
    {
        public static void SaveHistory(string filePath, IReadOnlyList<ChatMessage> messages, string currentUsername)
        {
            var sb = new StringBuilder();
            sb.AppendLine("================================================================================");
            sb.AppendLine("                       YMH219 - CHAT SOHBET GEÇMİŞİ KAYDI                       ");
            sb.AppendLine("================================================================================");
            sb.AppendLine($"Öğrenci:   Mustafa Murat Hilaloğlu (240541025)");
            sb.AppendLine($"Ders:      Nesne Tabanlı Programlama (YMH 219)");
            sb.AppendLine($"Kullanıcı: {currentUsername}");
            sb.AppendLine($"Tarih:     {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Mesaj Sayısı: {messages.Count}");
            sb.AppendLine("--------------------------------------------------------------------------------");

            foreach (var m in messages)
            {
                if (m.Type == MessageType.Private)
                {
                    sb.AppendLine($"[{m.Timestamp:yyyy-MM-dd HH:mm:ss}] [ÖZEL] {m.Sender} -> {m.Recipient}: {m.Content}");
                }
                else if (m.Type == MessageType.System)
                {
                    sb.AppendLine($"[{m.Timestamp:yyyy-MM-dd HH:mm:ss}] [SİSTEM] {m.Content}");
                }
                else
                {
                    sb.AppendLine($"[{m.Timestamp:yyyy-MM-dd HH:mm:ss}] {m.Sender}: {m.Content}");
                }
            }

            sb.AppendLine("================================================================================");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}
