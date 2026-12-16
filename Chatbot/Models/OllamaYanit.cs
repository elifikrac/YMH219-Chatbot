using System.Text.Json.Serialization;

namespace Chatbot.Models
{
    /// <summary>
    /// Ollama /api/chat adresinden dönen JSON yanıtı.
    /// </summary>
    public class OllamaYanit
    {
        [JsonPropertyName("model")]
        public string Model { get; set; }

        // Botun ürettiği mesaj.
        [JsonPropertyName("message")]
        public Mesaj Mesaj { get; set; }

        [JsonPropertyName("done")]
        public bool Tamamlandi { get; set; }
    }
}
