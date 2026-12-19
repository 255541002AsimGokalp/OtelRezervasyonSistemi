# Otel Rezervasyon ve Yönetim Sistemi

C# (.NET Windows Forms), **DevExpress**, **Entity Framework Core (SQLite)** ve **Google Gemini AI** kullanılarak katmanlı mimariyle geliştirilmiş modern masaüstü otel yönetim ve rezervasyon uygulaması.

## Özellikler
- **Modern Arayüz:** DevExpress `WXI` teması, sol yan menü (Sidebar) ve sekmeli MDI (`XtraTabbedMdiManager`) yapısı.
- **Katmanlı Mimari:** `Entities`, `DataAccess`, `Business` ve `Forms` katmanları ile sürdürülebilir yapı.
- **Temel Modüller:** Oda Yönetimi, Müşteri Yönetimi ve Rezervasyon İşlemleri (CRUD).
- **Akıllı Oda Öneri Asistanı (Gemini AI):** Müşteri ihtiyacına ve tarih aralığına göre müsait odaları analiz edip önerir (API erişilemezse kural tabanlı yedek motor devreye girer).
- **AI Otel Sohbet Botu:** Veritabanındaki güncel oda, müşteri ve rezervasyon durumuna göre doğal dilde soruları yanıtlar.

## Ekran Görüntüleri

### Akıllı Oda Öneri Asistanı
![AI Oda Öneri](screenshots/ai-oda-oneri.png)

### AI Otel Sohbet Botu
![AI Sohbet Botu](screenshots/ai-sohbet.png)

### Modern Yönetim Paneli
![Modern Yönetim](screenshots/modern-yonetim.png)

## Kurulum ve Çalıştırma
1. Projeyi klonlayın ve Visual Studio ile `OtelRezervasyonSistemi.csproj` dosyasını açın.
2. Proje kök dizininde `appsettings.json` dosyası oluşturup kendi Gemini API anahtarınızı ekleyin (`.gitignore` ile gizlenmiştir):
   ```json
   {
     "GeminiApiKey": "BURAYA_GEMINI_API_ANAHTARINIZ"
   }
   ```
3. Visual Studio'da `appsettings.json` için **Çıkış Dizinine Kopyala -> Her zaman kopyala** ayarını seçin ve **F5** ile çalıştırın.