# Soru-Cevap Portalı

İnternet Programcılığı I dersi proje ödevi. **ASP.NET Core MVC (.NET 8)**, **SQL Server**, **Entity Framework Core (Code-First)** ve **Repository deseni** ile geliştirilmiştir.

## Özellikler (Ara Sınav)

| İş paketi | Projedeki karşılığı |
|---|---|
| Veritabanının tasarımı | `Users`, `Categories`, `Questions`, `Answers`, `AnswerVotes` tabloları |
| Model ve ViewModel'ler | `Models/` ve `ViewModels/` klasörleri |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Data/AppDbContext.cs`, `Migrations/` |
| Repository yapısı | `Repositories/` (Generic `Repository<T>` + `QuestionRepository`, `AnswerRepository`) |
| Yönetici paneli tasarımı ve sayfaları | `Areas/Admin/` (Dashboard, Kategori, Soru, Cevap, Kullanıcı yönetimi) |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (AddCookie), `AccountController`, `[Authorize(Roles = "Admin")]` |
| AJAX kullanımı | Cevaba oy verme, kategori/cevap silme, soru ve kullanıcı aktif/pasif yapma |

## Kurulum (Visual Studio 2022)

1. `SoruCevapPortali.sln` dosyasını Visual Studio 2022 ile açın. (NuGet paketleri otomatik yüklenir.)
2. **Tools > NuGet Package Manager > Package Manager Console** açın ve sırayla çalıştırın:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
   - `Add-Migration`: Model sınıflarına bakarak `Migrations/` klasöründe veritabanını oluşturacak C# kodunu üretir.
   - `Update-Database`: Bu kodu çalıştırıp SQL Server'da `SoruCevapPortaliDb` veritabanını ve tabloları oluşturur.
3. **F5** ile çalıştırın. İlk açılışta örnek veriler (kullanıcılar, kategoriler, sorular) otomatik eklenir.

> Veritabanı olarak Visual Studio ile gelen **LocalDB** kullanılır. Tam SQL Server kullanmak isterseniz `appsettings.json` içindeki bağlantıyı şöyle değiştirin:
> `Server=.;Database=SoruCevapPortaliDb;Trusted_Connection=True;TrustServerCertificate=True`

> Bootstrap, jQuery ve ikonlar CDN üzerinden yüklendiği için sayfaların doğru görünmesi için **internet bağlantısı** gerekir.

## Hazır Hesaplar

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Admin | `admin` | `Admin123!` |
| Kullanıcı | `ahmet` | `User123!` |
| Kullanıcı | `ayse` | `User123!` |

Admin ile giriş yapınca doğrudan `/Admin` paneline yönlendirilirsiniz.

## Klasör Yapısı

```
SoruCevapPortali/
├── Areas/Admin/            -> Yönetim paneli (ayrı Controller ve View'lar, ayrı layout)
├── Controllers/            -> Genel site: Home, Question, Account
├── Data/                   -> AppDbContext (veritabanı köprüsü) ve DbSeeder (örnek veri)
├── Models/                 -> Veritabanı tabloları (Entity sınıfları)
├── Repositories/           -> Veri erişim katmanı (Repository deseni)
├── ViewModels/             -> Formlar ve sayfalar için veri taşıyıcı sınıflar
├── Views/                  -> Genel site sayfaları (Razor .cshtml)
├── wwwroot/                -> CSS ve statik dosyalar
├── appsettings.json        -> Bağlantı cümlesi (connection string)
└── Program.cs              -> Uygulamanın başlangıcı: servisler, cookie ayarları, rotalar
```

Ayrıntılı açıklama ve sunum rehberi için: [PROJE_ANLATIMI.md](PROJE_ANLATIMI.md)
