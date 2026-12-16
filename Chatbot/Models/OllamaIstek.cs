using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    /// <summary>
    /// Ollama /api/chat adresine gönderilen POST isteğinin JSON gövdesi.
    /// </summary>
    public class OllamaIstek
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        // Bağlamın korunması için konuşma geçmişinin tamamı gönderilir.
        [JsonPropertyName("messages")]
        public List<Mesaj> Mesajlar { get; set; }

        // false: yanıt parça parça değil, tek seferde gelir.
        [JsonPropertyName("stream")]
        public bool Akis { get; set; }
    }
}
