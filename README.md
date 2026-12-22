# Soru-Cevap Portalı

ASP.NET Core MVC ile geliştirilmiş, Türkçe arayüzlü bir soru-cevap platformu. Kullanıcılar soru sorar, cevap yazar, faydalı bulduğu cevaplara oy verir; soru sahibi en iyi cevabı seçer. Yöneticiler ayrı bir panelden içerik, kullanıcı ve rol yönetimi yapar, sitedeki hareketleri canlı olarak takip eder.

## Özellikler

**Kullanıcılar için**
- Üye olma, giriş / çıkış (hatalı girişlerde geçici hesap kilitleme)
- Kategorilere göre soru listeleme
- Soru sorma ve kendi sorularını takip etme
- Sayfa yenilenmeden cevap yazma (AJAX)
- Cevaplara oy verme / oyu geri alma (AJAX)
- Soru sahibinin "en iyi cevap" seçmesi
- Soruların görüntülenme sayısı

**Yöneticiler için**
- Canlı güncellenen gösterge paneli (SignalR): yeni soru, cevap ve üye kayıtları anında görünür
- Kategori ekleme, düzenleme, silme
- Soruları düzenleme, yayından kaldırma, silme
- Cevapları silme
- Kullanıcı yönetimi ve kullanıcılara rol atama
- Rol ekleme / silme

## Kullanılan Teknolojiler

| Alan | Teknoloji |
|---|---|
| Uygulama | ASP.NET Core MVC (.NET 8) |
| Veritabanı | SQL Server, Entity Framework Core (Code-First) |
| Üyelik ve yetkilendirme | ASP.NET Core Identity, rol tabanlı yetkilendirme |
| Veri erişimi | Generic Repository |
| Nesne dönüşümü | AutoMapper |
| Canlı bildirim | SignalR |
| Arayüz | Bootstrap 5, SB Admin 2, jQuery (AJAX), Font Awesome |
| Bildirimler | AspNetCoreHero.ToastNotification (Notyf) |

## Kurulum

### Gereksinimler
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Express veya Developer sürümü yeterli)
- Visual Studio 2022 veya üzeri (isteğe bağlı)

### Adımlar
1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADINIZ/SoruCevapPortali.git
   ```
2. `SoruCevapPortali/appsettings.json` dosyasındaki bağlantı cümlesini kendi SQL Server'ınıza göre düzenleyin:
   ```json
   "ConnectionStrings": {
     "sqlCon": "Data Source=.;Initial Catalog=SoruCevapDB;Integrated Security=True;TrustServerCertificate=True"
   }
   ```
3. Veritabanını oluşturun.
   - **Visual Studio:** Tools → NuGet Package Manager → Package Manager Console
     ```
     Update-Database
     ```
   - **Komut satırı:**
     ```bash
     dotnet tool install --global dotnet-ef
     cd SoruCevapPortali
     dotnet ef database update
     ```
4. Uygulamayı çalıştırın (Visual Studio'da F5 veya `dotnet run`).

İlk çalıştırmada roller, varsayılan yönetici hesabı, örnek kategoriler ve örnek sorular otomatik olarak eklenir.

### Varsayılan hesaplar

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `Admin123!` |
| Üye | `rozerly` | `Rozerly123!` |

> Uygulamayı yayına almadan önce bu parolaları değiştirin.

## Proje Yapısı

```
SoruCevapPortali/
├── Controllers/     İstekleri karşılayan controller'lar (Site, Home, Admin, Category, Question, Answer, User, Role)
├── Models/          Veritabanı varlıkları, AppDbContext ve başlangıç verileri
├── ViewModels/      Görünümlere taşınan modeller
├── Repositories/    Generic repository ve varlık repository'leri
├── Mapping/         AutoMapper profili
├── Hubs/            SignalR hub'ı
├── Localisation/    Identity hata mesajlarının Türkçesi
├── Migrations/      EF Core migration dosyaları
├── Views/           Razor görünümleri
└── wwwroot/         CSS, JavaScript ve arayüz kütüphaneleri
```

## Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.
