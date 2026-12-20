using YMH219_Chatbot.Services;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private ChatServisi? _chatServisi;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _chatServisi = new ChatServisi();
                lblDurum.Text = "Hazır (Gemini API bağlandı)";
                SohbeteEkle("Sistem", "Merhaba! Ben yardımcı asistanınım. Bana bir soru sorabilirsin.", Color.DarkSlateGray);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Başlatma hatası!";
                MessageBox.Show(ex.Message, "Yapılandırma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnGonder.Enabled = false;
            }
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            await MesajGonderAsync();
        }

        private async void txtMesaj_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            }
        }

        private async Task MesajGonderAsync()
        {
            if (_chatServisi == null) return;

            string kullaniciMesaji = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(kullaniciMesaji))
            {
                lblDurum.Text = "Lütfen bir mesaj yazın.";
                return;
            }

            txtMesaj.Clear();
            SohbeteEkle("Sen", kullaniciMesaji, Color.RoyalBlue);

            btnGonder.Enabled = false;
            txtMesaj.Enabled = false;
            lblDurum.Text = "Yanıt bekleniyor...";

            try
            {
                string yanit = await _chatServisi.MesajGonderAsync(kullaniciMesaji);
                SohbeteEkle("Asistan", yanit, Color.DarkGreen);
                lblDurum.Text = "Hazır";
            }
            catch (Exception ex)
            {
                SohbeteEkle("Hata", "Servise ulaşılamadı: " + ex.Message, Color.Crimson);
                lblDurum.Text = "Hata oluştu.";
            }
            finally
            {
                btnGonder.Enabled = true;
                txtMesaj.Enabled = true;
                txtMesaj.Focus();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _chatServisi?.GecmisiTemizle();
            rtbSohbet.Clear();
            lblDurum.Text = "Sohbet geçmişi temizlendi.";
        }

        private void SohbeteEkle(string gonderen, string mesaj, Color renk)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;

            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
            rtbSohbet.AppendText($"[{DateTime.Now:HH:mm}] {gonderen}: ");

            rtbSohbet.SelectionColor = Color.Black;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Regular);
            rtbSohbet.AppendText(mesaj + Environment.NewLine + Environment.NewLine);

            rtbSohbet.ScrollToCaret();
        }
    }
}