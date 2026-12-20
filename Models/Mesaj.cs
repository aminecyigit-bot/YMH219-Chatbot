namespace YMH219_Chatbot.Models
{
    public class Mesaj
    {
        // Gemini API'nin beklediği roller: "user" veya "model"
        public string Rol { get; set; } = "user";
        public string Icerik { get; set; } = string.Empty;
        public DateTime Zaman { get; set; } = DateTime.Now;
    }
}