using System.Net.Http.Json;
using Chatbot.Models;

namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet mantığını kapsülleyen servis sınıfı.
    /// Ollama'ya istek gönderir ve konuşma geçmişini tutarak bağlamı korur.
    /// </summary>
    public class ChatServisi
    {
        private const string OllamaAdresi = "http://localhost:11434/api/chat";
        private const string VarsayilanModel = "llama3.2";

        private readonly HttpClient _httpClient;

        // Konuşma geçmişi: her istekte tamamı gönderildiği için bot önceki mesajları hatırlar.
        private readonly List<Mesaj> _gecmis = new List<Mesaj>();

        public string ModelAdi { get; }

        // Geçmiş dışarıdan yalnızca okunabilir.
        public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi() : this(VarsayilanModel)
        {
        }

        public ChatServisi(string modelAdi)
        {
            ModelAdi = modelAdi;
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(2);
        }

        /// <summary>
        /// Kullanıcı mesajını geçmişe ekler, geçmişin tamamını modele gönderir
        /// ve botun yanıtını döndürür.
        /// </summary>
        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            _gecmis.Add(new Mesaj("user", kullaniciMesaji));

            var istek = new OllamaIstek
            {
                Model = ModelAdi,
                Mesajlar = _gecmis,
                Akis = false
            };

            // İstek gövdesi System.Text.Json ile JSON'a çevrilir ve POST edilir.
            HttpResponseMessage cevap = await _httpClient.PostAsJsonAsync(OllamaAdresi, istek);
            cevap.EnsureSuccessStatusCode();

            // Gelen JSON yanıt OllamaYanit nesnesine çözümlenir.
            OllamaYanit yanit = await cevap.Content.ReadFromJsonAsync<OllamaYanit>();
            string botMesaji = yanit.Mesaj.Icerik;

            _gecmis.Add(new Mesaj("assistant", botMesaji));
            return botMesaji;
        }
    }
}
