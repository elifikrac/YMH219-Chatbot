namespace Chatbot.Services
{
    /// <summary>
    /// Sohbet servisinde oluşan hataları, kullanıcıya gösterilebilecek
    /// anlaşılır bir mesajla taşıyan özel istisna sınıfı.
    /// </summary>
    public class ChatServisiException : Exception
    {
        public ChatServisiException(string mesaj) : base(mesaj)
        {
        }

        public ChatServisiException(string mesaj, Exception icHata) : base(mesaj, icHata)
        {
        }
    }
}
