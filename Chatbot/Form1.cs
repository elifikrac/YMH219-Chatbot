using Chatbot.Services;

namespace Chatbot
{
    public partial class Form1 : Form
    {
        // Sohbet mantığı servis sınıfındadır; form yalnızca arayüzle ilgilenir.
        private readonly ChatServisi _chatServisi = new ChatServisi();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            lblDurum.Text = $"Hazır  |  Model: {_chatServisi.ModelAdi} (Ollama)";
            txtMesaj.Focus();
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            await MesajGonderAsync();
        }

        private async void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter: gönder, Shift+Enter: yeni satır.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            }
        }

        private async Task MesajGonderAsync()
        {
            string mesaj = txtMesaj.Text.Trim();

            if (string.IsNullOrWhiteSpace(mesaj))
            {
                lblDurum.Text = "Lütfen bir mesaj yazın.";
                txtMesaj.Focus();
                return;
            }

            SohbeteEkle("Siz", mesaj, Color.SteelBlue);
            txtMesaj.Clear();
            ArayuzuKilitle(true);
            lblDurum.Text = "Bot yanıt yazıyor...";

            try
            {
                string yanit = await _chatServisi.MesajGonderAsync(mesaj);
                SohbeteEkle("Bot", yanit, Color.SeaGreen);
                lblDurum.Text = $"Hazır  |  Model: {_chatServisi.ModelAdi} (Ollama)";
            }
            catch (ChatServisiException ex)
            {
                // Servis hatası: uygulama çökmez, kullanıcıya anlaşılır mesaj gösterilir.
                SohbeteEkle("Hata", ex.Message, Color.Firebrick);
                lblDurum.Text = "Mesaj gönderilemedi.";
                MessageBox.Show(ex.Message, "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SohbeteEkle("Hata", "Beklenmeyen bir hata oluştu: " + ex.Message, Color.Firebrick);
                lblDurum.Text = "Mesaj gönderilemedi.";
                MessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ArayuzuKilitle(false);
                txtMesaj.Focus();
            }
        }

        // İstek sürerken tekrar gönderimi engeller.
        private void ArayuzuKilitle(bool kilitli)
        {
            btnGonder.Enabled = !kilitli;
            txtMesaj.ReadOnly = kilitli;
            UseWaitCursor = kilitli;
        }

        // Mesajı gönderen adı kalın ve renkli olacak şekilde sohbet kutusuna ekler.
        private void SohbeteEkle(string gonderen, string metin, Color renk)
        {
            txtSohbet.SelectionStart = txtSohbet.TextLength;
            txtSohbet.SelectionLength = 0;

            txtSohbet.SelectionFont = new Font(txtSohbet.Font, FontStyle.Bold);
            txtSohbet.SelectionColor = renk;
            txtSohbet.AppendText(gonderen + ":" + Environment.NewLine);

            txtSohbet.SelectionFont = txtSohbet.Font;
            txtSohbet.SelectionColor = Color.Black;
            txtSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);

            txtSohbet.ScrollToCaret();
        }
    }
}
