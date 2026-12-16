# YMH219 - LLM ile Sohbet Botu (Chatbot)

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen Windows Forms uygulaması. Uygulama, bilgisayarda yerel olarak çalışan bir büyük dil modeline (LLM) **Ollama** üzerinden bağlanır ve kullanıcıyla sohbet eder. Konuşma geçmişi tutulduğu için bot önceki mesajların bağlamını korur. Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir.

## Model Tercihi
Bu projede **yerel model** kullanılmıştır: **Ollama** + **llama3.2** modeli.
- Ücretsizdir, internet bağlantısı olmadan (model indirildikten sonra) çalışır.
- API anahtarı gerektirmez; bu nedenle depoda herhangi bir gizli anahtar bulunmaz.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 10, Windows Forms (RichTextBox, TextBox, Button, StatusStrip)
- **HttpClient** (`System.Net.Http`): Ollama'ya POST isteği gönderme
- **System.Text.Json** (`System.Net.Http.Json` üzerinden `PostAsJsonAsync` / `ReadFromJsonAsync`): JSON serileştirme ve çözümleme
- **async/await**: istek sürerken arayüzün donmaması
- **Ollama** (yerel LLM sunucusu) ve **llama3.2** modeli
- Ek NuGet paketi kullanılmamıştır; kullanılan kütüphanelerin tümü .NET ile birlikte gelir.
- Visual Studio

## Kurulum ve Çalıştırma
1. **Ollama'yı kurun:** https://ollama.com/download adresinden Windows sürümünü indirip kurun. Kurulumdan sonra Ollama arka planda çalışır.
2. **Modeli indirin:** PowerShell veya Komut İstemi'nde şu komutu çalıştırın:
   ```
   ollama pull llama3.2
   ```
3. **Depoyu indirin:**
   ```
   git clone https://github.com/elifikrac/YMH219-Chatbot.git
   ```
4. `Chatbot.slnx` dosyasını Visual Studio ile açın.
5. **F5** ile uygulamayı çalıştırın.
6. Alttaki kutuya mesajınızı yazıp **Enter**'a veya **Gönder** butonuna basın.

## Temel Özellikler
- Kullanıcı mesaj yazıp gönderir; kullanıcının ve botun mesajları sohbet alanında farklı renklerle gösterilir.
- Konuşma geçmişi bir `List<Mesaj>` koleksiyonunda tutulur ve her istekte tamamı modele gönderilir; böylece bot önceki mesajların bağlamını korur.
- İstekler asenkron (async/await) gönderilir; yanıt beklenirken arayüz donmaz, durum çubuğunda "Bot yanıt yazıyor..." yazar ve tekrar gönderimi önlemek için Gönder butonu devre dışı kalır.
- **Enter** ile gönderme, **Shift+Enter** ile yeni satır.
- Hata yönetimi: aşağıdaki durumlarda uygulama çökmez, kullanıcıya anlaşılır bir hata mesajı gösterilir:
  - Ollama çalışmıyor / servise erişilemiyor
  - Model indirilmemiş (HTTP 404)
  - Servis başka bir HTTP hatası döndürdü
  - Zaman aşımı (2 dakika)
  - Geçersiz veya boş yanıt
  - Boş mesaj gönderilmeye çalışıldı
- Başarısız bir istekte gönderilen mesaj geçmişten çıkarılır; böylece konuşma geçmişi tutarlı kalır.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `Mesaj` | Konuşmadaki tek bir mesaj: rol (`user` / `assistant`) ve içerik |
| `OllamaIstek` | Ollama `/api/chat` adresine gönderilen isteğin JSON gövdesi (model, mesajlar, stream) |
| `OllamaYanit` | Ollama'dan dönen JSON yanıtı (botun mesajı) |
| `ChatServisi` | Sohbet mantığı: HttpClient ile istek gönderme, konuşma geçmişini tutma, hata yönetimi |
| `ChatServisiException` | Servis hatalarını kullanıcıya gösterilecek anlaşılır mesajla taşıyan özel istisna |
| `Form1` | Arayüz: mesaj gönderme, sohbetin gösterimi, hata mesajları |

## Ekran Görüntüleri
**Sohbet: bot önceki mesajdaki adı hatırlıyor (bağlam korunuyor)**

![Sohbet](screenshots/sohbet.png)

**Servis zamanında yanıt vermediğinde gösterilen hata mesajı**

![Hata](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulamanın çalışması için Ollama'nın kurulu ve çalışıyor olması, `llama3.2` modelinin indirilmiş olması gerekir.
- Model bilgisayarın kendi donanımında çalıştığı için yanıt süresi donanıma bağlıdır. Özellikle ilk mesajda model belleğe yüklendiği için yanıt gecikebilir; bu süre 2 dakikayı aşarsa zaman aşımı hatası gösterilir. Bu durumda mesajı tekrar göndermek yeterlidir.
- Ollama bir süre kullanılmayan modeli bellekten çıkarır; sonraki ilk mesajda yine gecikme olabilir.
- llama3.2 küçük bir model olduğu için Türkçe yanıtlarda dil hataları yapabilir ve Türkçe soruları bazen yanlış anlayabilir; İngilizcede daha tutarlıdır.
- Yanıt parça parça (stream) değil, tamamlandıktan sonra tek seferde gösterilir.
- Konuşma geçmişi yalnızca uygulama açıkken bellekte tutulur; uygulama kapatılınca silinir.
- Model adı (`llama3.2`) ve Ollama adresi (`http://localhost:11434`) `ChatServisi` sınıfında sabit olarak tanımlıdır.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra ÇAKMAK
- **Öğrenci No:** 250541010
