using System;
using System.Text.Json;

namespace YMH219_ChatApp.Models
{
    public enum MessageType
    {
        Chat,
        Private,
        Join,
        Leave,
        UserList,
        System
    }

    /// <summary>
    /// Ağ üzerinden iletilen mesaj paketinin veri modeli.
    /// JSON formatında serileştirilir ve çözümlenir.
    /// </summary>
    public class ChatMessage
    {
        public MessageType Type { get; set; } = MessageType.Chat;
        public string Sender { get; set; } = string.Empty;
        public string? Recipient { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public ChatMessage()
        {
            Timestamp = DateTime.Now;
        }

        public ChatMessage(MessageType type, string sender, string content, string? recipient = null)
        {
            Type = type;
            Sender = sender;
            Content = content;
            Recipient = recipient;
            Timestamp = DateTime.Now;
        }

        public string ToJson()
        {
            return JsonSerializer.Serialize(this);
        }

        public static ChatMessage? FromJson(string json)
        {
            try
            {
                return JsonSerializer.Deserialize<ChatMessage>(json);
            }
            catch
            {
                return null;
            }
        }

        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss}] {Sender}: {Content}";
        }
    }
}
