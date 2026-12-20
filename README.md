# YMH219-Chatbot

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilen, Google Gemini API tabanlı ve konuşma geçmişini (bağlamı) koruyabilen Windows Forms sohbet botu uygulaması.

## Kullanılan Teknolojiler ve API
* C# / .NET Windows Forms
* Google Gemini API (`gemini-2.5-flash`)
* `HttpClient` ve asenkron programlama (`async`/`await`)
* `System.Text.Json` (JSON serileştirme / çözümleme)

## Kurulum ve Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin.
2. Proje ana dizinindeki `appsettings.example.json` dosyasını kopyalayın ve adını `appsettings.json` olarak değiştirin.
3. `appsettings.json` dosyasını açıp `ApiKey` alanına kendi Google Gemini API anahtarınızı yazın:
   ```json
   {
     "Gemini": {
       "ApiKey": "BURAYA_KENDI_API_ANAHTARINI_YAZ",
       "Model": "gemini-2.5-flash"
     }
   }