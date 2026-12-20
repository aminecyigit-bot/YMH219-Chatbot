using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services
{
    public class ChatServisi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;
        private readonly List<Mesaj> _gecmis;

        // İsteğe bağlı sistem talimatı (rol)
        public string SistemTalimati { get; set; } = "Sen yardımsever, nazik ve net cevaplar veren bir Türkçe sohbet asistanısın.";

        public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

        public ChatServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _gecmis = new List<Mesaj>();

            // appsettings.json dosyasından API anahtarı ve model adını oku
            var ayarlar = AyarlariYukle();
            _apiKey = ayarlar.ApiKey;
            _model = ayarlar.Model;
        }

        private (string ApiKey, string Model) AyarlariYukle()
        {
            string dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

            if (!File.Exists(dosyaYolu))
            {
                throw new FileNotFoundException(
                    "appsettings.json dosyası bulunamadı! Lütfen appsettings.example.json dosyasını kopyalayıp API anahtarınızı girin.");
            }

            string json = File.ReadAllText(dosyaYolu);
            using JsonDocument doc = JsonDocument.Parse(json);

            JsonElement geminiBolumu = doc.RootElement.GetProperty("Gemini");
            string apiKey = geminiBolumu.GetProperty("ApiKey").GetString() ?? "";
            string model = geminiBolumu.TryGetProperty("Model", out var modelProp)
                ? modelProp.GetString() ?? "gemini-2.5-flash"
                : "gemini-2.5-flash";

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Contains("BURAYA_"))
            {
                throw new InvalidOperationException(
                    "Geçerli bir Gemini API anahtarı tanımlanmamış. Lütfen appsettings.json dosyasını düzenleyin.");
            }

            return (apiKey, model);
        }

        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                throw new ArgumentException("Mesaj boş olamaz.");

            // Kullanıcı mesajını geçmişe ekle (bağlam koruması için)
            _gecmis.Add(new Mesaj { Rol = "user", Icerik = kullaniciMesaji });

            try
            {
                // Tüm geçmişi Gemini'nin beklediği "contents" formatına dönüştür
                var contents = _gecmis.Select(m => new
                {
                    role = m.Rol,
                    parts = new[] { new { text = m.Icerik } }
                }).ToList();

                var istekGovdesi = new
                {
                    system_instruction = new
                    {
                        parts = new[] { new { text = SistemTalimati } }
                    },
                    contents = contents
                };

                string jsonBody = JsonSerializer.Serialize(istekGovdesi);
                using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                string yanitMetni = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // Hata durumunda son kullanıcı mesajını geçmişten geri al
                    _gecmis.RemoveAt(_gecmis.Count - 1);
                    throw new HttpRequestException($"API Hatası ({(int)response.StatusCode}): {yanitMetni}");
                }

                using JsonDocument doc = JsonDocument.Parse(yanitMetni);
                string botCevabi = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? "Yanıt alınamadı.";

                // Botun cevabını da geçmişe ekle
                _gecmis.Add(new Mesaj { Rol = "model", Icerik = botCevabi });

                return botCevabi;
            }
            catch
            {
                // Ağ/zaman aşımı gibi hatalarda son kullanıcı mesajını geçmişte tutma
                if (_gecmis.Count > 0 && _gecmis[^1].Rol == "user" && _gecmis[^1].Icerik == kullaniciMesaji)
                {
                    _gecmis.RemoveAt(_gecmis.Count - 1);
                }
                throw;
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }
    }
}