# Otel Rezervasyon ve Yönetim Sistemi

**Ders:** Nesne Tabanlı Programlama (2. Sınıf Dönem Projesi)  
**Öğrenci:** Asım GÖKALP  
**Öğrenci No:** 255541002  

## Proje Hakkında
Bir otelin oda, müşteri ve rezervasyon süreçlerini yönetmek amacıyla C#, .NET Windows Forms, Entity Framework Core ve DevExpress bileşenleri kullanılarak geliştirilmiş, katmanlı mimariye sahip masaüstü uygulamasıdır.

## Özellikler
- **Ana Menü & Canlı İstatistikler:** Toplam oda, müsait oda, kayıtlı müşteri sayısı ve toplam gelir bilgilerinin anlık takibi.
- **Oda Yönetimi:** Oda ekleme, listeleme, silme ve müsaitlik durumunun takibi.
- **Müşteri Yönetimi:** Müşteri kaydı oluşturma, listeleme ve silme işlemleri.
- **Rezervasyon İşlemleri:** Yalnızca müsait odaların listelenmesi, giriş-çıkış tarihine göre otomatik toplam tutar hesaplama, rezervasyon oluşturma ve iptal edildiğinde odanın tekrar müsait duruma geçmesi.

## Kullanılan Teknolojiler
- **Dil ve Platform:** C# / .NET (Windows Forms)
- **Geliştirme Ortamı:** Visual Studio
- **Arayüz Bileşenleri:** DevExpress WinForms (`GridControl`, `LookUpEdit`, `DateEdit`, `SimpleButton`, `XtraMessageBox`)
- **Veritabanı ve ORM:** SQLite & Entity Framework Core
- **Mimari:** Katmanlı Mimari (`Entities`, `DataAccess`, `Business`, `Forms`) & Generic Repository (`IRepository<T>`)
- **Sürüm Kontrolü:** Git & GitHub

## Proje Yapısı
- `Entities/`: Veritabanı varlık sınıfları (`Oda`, `Musteri`, `Rezervasyon`, `BaseEntity`)
- `DataAccess/`: EF Core `OtelDbContext` ve Generic Repository altyapısı
- `Business/`: İş kuralları ve servis sınıfları (`OdaService`, `MusteriService`, `RezervasyonService`)
- `Forms/`: DevExpress tabanlı kullanıcı arayüzü formları

## Ekran Görüntüleri

### Ana Menü
![Ana Menü](screenshots/ana-menu.png)

### Oda Yönetimi
![Oda Yönetimi](screenshots/oda-yonetimi.png)

### Müşteri Yönetimi
![Müşteri Yönetimi](screenshots/musteri-yonetimi.png)

### Rezervasyon İşlemleri
![Rezervasyon İşlemleri](screenshots/rezervasyon.png)

## Kurulum ve Çalıştırma
1. Repoyu klonlayın:
   ```bash
   git clone [https://github.com/255541002AsimGokalp/OtelRezervasyonSistemi.git](https://github.com/255541002AsimGokalp/OtelRezervasyonSistemi.git)