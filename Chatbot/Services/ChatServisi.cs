using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
        /// Hata durumunda anlaşılır mesajlı bir ChatServisiException fırlatır.
        /// </summary>
        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            {
                throw new ChatServisiException("Boş mesaj gönderilemez.");
            }

            var mesaj = new Mesaj("user", kullaniciMesaji.Trim());
            _gecmis.Add(mesaj);

            try
            {
                var istek = new OllamaIstek
                {
                    Model = ModelAdi,
                    Mesajlar = _gecmis,
                    Akis = false
                };

                // İstek gövdesi System.Text.Json ile JSON'a çevrilir ve POST edilir.
                HttpResponseMessage cevap = await _httpClient.PostAsJsonAsync(OllamaAdresi, istek);

                if (cevap.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new ChatServisiException(
                        $"\"{ModelAdi}\" modeli bulunamadı. Komut isteminde 'ollama pull {ModelAdi}' komutunu çalıştırıp tekrar deneyin.");
                }

                if (!cevap.IsSuccessStatusCode)
                {
                    throw new ChatServisiException(
                        $"Servis bir hata döndürdü (HTTP {(int)cevap.StatusCode}). Lütfen daha sonra tekrar deneyin.");
                }

                // Gelen JSON yanıt OllamaYanit nesnesine çözümlenir.
                OllamaYanit yanit = await cevap.Content.ReadFromJsonAsync<OllamaYanit>();

                if (yanit?.Mesaj == null || string.IsNullOrWhiteSpace(yanit.Mesaj.Icerik))
                {
                    throw new ChatServisiException("Servisten boş veya geçersiz bir yanıt geldi.");
                }

                string botMesaji = yanit.Mesaj.Icerik;
                _gecmis.Add(new Mesaj("assistant", botMesaji));
                return botMesaji;
            }
            catch (ChatServisiException)
            {
                // Başarısız olan mesaj geçmişten çıkarılır; geçmiş tutarlı kalır.
                _gecmis.Remove(mesaj);
                throw;
            }
            catch (HttpRequestException ex)
            {
                _gecmis.Remove(mesaj);
                throw new ChatServisiException(
                    "Ollama servisine bağlanılamadı. Ollama'nın kurulu ve çalışır durumda olduğundan emin olun.", ex);
            }
            catch (TaskCanceledException ex)
            {
                _gecmis.Remove(mesaj);
                throw new ChatServisiException(
                    "Servis zamanında yanıt vermedi (zaman aşımı). Lütfen tekrar deneyin.", ex);
            }
            catch (JsonException ex)
            {
                _gecmis.Remove(mesaj);
                throw new ChatServisiException("Servisten gelen yanıt okunamadı (geçersiz JSON).", ex);
            }
        }
    }
}
