# Otel Rezervasyon ve Yönetim Sistemi

**Ders:** Nesne Tabanlı Programlama (2. Sınıf Dönem Projesi)
**Öğrenci:** Asım GÖKALP
**Öğrenci No:** 255541002

## Proje Hakkında
Bir otelin oda, müşteri, rezervasyon, ödeme ve ek hizmet süreçlerini yönetmek amacıyla C# ve Windows Forms kullanılarak geliştirilen masaüstü uygulamasıdır. Uygulama; OOP ilkelerine uygun katmanlı mimari, DevExpress arayüz bileşenleri, ilişkili veritabanı yapısı ve yapay zeka destekli oda öneri asistanı içerir.

## Kullanılan Teknolojiler
- **Dil ve Platform:** C# / .NET (Windows Forms)
- **Geliştirme Ortamı:** Visual Studio
- **Arayüz Bileşenleri:** DevExpress WinForms (GridControl, RibbonForm, ChartControl)
- **Veritabanı ve ORM:** SQLite & Entity Framework Core
- **Yapay Zeka Entegrasyonu:** Google Gemini API (HttpClient)
- **Sürüm Kontrolü:** Git & GitHub

## Temel Özellikler
- Oda, müşteri, rezervasyon ve ek hizmetler için tam CRUD işlemleri
- Soyut sınıf (Oda) ve kalıtım (StandartOda, SuitOda, AileOdasi) ile dinamik fiyat hesaplama
- Generic Repository (IRepository<T>) ve katmanlı mimari (Entities, DataAccess, Business, UI)
- Yapay zeka destekli doğal dille oda öneri asistanı
- Girdi doğrulama ve merkezi hata yönetimi

## Kurulum ve Çalıştırma
1. Repoyu klonlayın: git clone https://github.com/255541002AsimGokalp/OtelRezervasyonSistemi.git
2. Visual Studio ve DevExpress WinForms bileşenlerinin kurulu olduğundan emin olun.
3. Proje dizininde appsettings.json dosyasını oluşturup kendi Gemini API anahtarınızı tanımlayın.
4. Çözüm dosyasını (.sln) Visual Studio ile açıp F5 ile çalıştırın.
