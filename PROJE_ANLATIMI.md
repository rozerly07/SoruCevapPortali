# Proje Anlatım Rehberi (Hocaya Sunum İçin)

Bu dosya, projeyi yüz yüze anlatırken kullanman için hazırlandı. Her bölümde **"ne"**, **"neden"** ve **"hangi dosyada"** sorularının cevabı var.

## 0. Tek paragrafta proje (ezberle)

"Projem ASP.NET Core MVC ile yapılmış bir Soru-Cevap Portalı. Kullanıcılar kayıt olup giriş yapıyor, soru soruyor, cevap yazıyor ve cevaplara oy veriyor. Veritabanı SQL Server, Code-First yaklaşımıyla Entity Framework Core kullanarak sınıflardan oluşturuldu ve Migration ile tablolara aktarıldı. Veritabanı işlemlerini Repository deseniyle tek bir katmanda topladım. Giriş sistemi Cookie tabanlı; giriş yapınca kullanıcının Id'si, adı ve rolü cookie'ye yazılıyor. Yönetim paneli ayrı bir Admin Area'sı ve sadece rolü Admin olanlar `[Authorize(Roles = "Admin")]` sayesinde girebiliyor. Oy verme, kategori silme ve kullanıcıyı pasif yapma gibi işlemler AJAX ile sayfa yenilenmeden yapılıyor."

## 0.1 Girişte sorun olursa

- Tarayıcıda "bağlantınız gizli değil" uyarısı çıkarsa: **Gelişmiş → localhost'a ilerle**. (Visual Studio ilk çalıştırmada sertifikaya güvenmek ister mi diye sorar, "Evet" demek bu uyarıyı kaldırır.)
- Giriş formunda hata olursa artık formun üstünde kırmızı yazıyla görünür (kullanıcı adı/şifre hatalı, hesap pasif vb.).
- Şifreler büyük/küçük harfe duyarlıdır: `Admin123!`, `User123!`.

---

## 1. Projenin genel mantığı: Bir isteğin yolculuğu

Kullanıcı tarayıcıda `/Question/Detail/3` adresine girdiğinde:

```
Tarayıcı ──> Program.cs (middleware: cookie okunur, yetki kontrol edilir)
         ──> Rota: {controller=Question}/{action=Detail}/{id=3}
         ──> QuestionController.Detail(3)
         ──> IQuestionRepository.GetDetail(3)   (Repository)
         ──> AppDbContext ──> SQL Server        (EF Core SQL sorgusunu üretir)
         <── Question nesnesi
         ──> QuestionDetailViewModel doldurulur
         ──> Views/Question/Detail.cshtml       (HTML üretilir)
         <── Tarayıcıya HTML döner
```

Bu akışı anlatabiliyorsan MVC'yi anlamışsın demektir.

---

## 2. MVC nedir?

| Parça | Görevi | Projede |
|---|---|---|
| **Model** | Veriyi temsil eder (veritabanı tablosu) | `Models/Question.cs` |
| **View** | Kullanıcının gördüğü HTML sayfası | `Views/Question/Detail.cshtml` |
| **Controller** | İsteği karşılar, veriyi alır, View'a verir | `Controllers/QuestionController.cs` |

**Benzetme:** Restoran. Müşteri (tarayıcı) siparişi garsona (Controller) verir, garson mutfaktan (Model/Repository) yemeği alır, tabakta (View) sunar.

---

## 3. Veritabanı tasarımı

```
Users (1) ────< (N) Questions (N) >──── (1) Categories
  │                   │
  │ (1)               │ (1)
  └────< (N) Answers >┘
                │ (1)
                └────< (N) AnswerVotes >──── (1) Users
```

- **Users**: Id, UserName (benzersiz), Email (benzersiz), FullName, PasswordHash, Role ("Admin"/"User"), IsActive, CreatedAt
- **Categories**: Id, Name, Description, IsActive
- **Questions**: Id, Title, Content, CreatedAt, ViewCount, IsActive, **UserId (FK)**, **CategoryId (FK)**
- **Answers**: Id, Content, CreatedAt, IsAccepted, **UserId (FK)**, **QuestionId (FK)**
- **AnswerVotes**: Id, **AnswerId (FK)**, **UserId (FK)** — (AnswerId, UserId) benzersiz → bir kişi bir cevaba bir kez oy verir

**Piyasa örneği:** StackOverflow'daki "en iyi cevap" (IsAccepted), "oy" (AnswerVotes), "görüntülenme" (ViewCount) ve kategori/etiket yapısı örnek alındı.

**Sık sorulabilecek soru: "Neden şifreyi düz yazmadın?"**
Şifreler `PasswordHasher` ile hash'lenir. Hash geri çevrilemez; giriş yapılırken girilen şifre tekrar hash'lenip karşılaştırılır. Veritabanı çalınsa bile şifreler okunamaz.

**"Neden bazı ilişkilerde OnDelete(Restrict) var?"** (`Data/AppDbContext.cs`)
SQL Server, bir tabloya iki farklı yoldan zincirleme silme (cascade) gelmesine izin vermez. Örneğin kullanıcı silinince hem kendi cevapları hem de sorularının cevapları silinmeye çalışılır → hata. Bu yüzden kullanıcı silmek yerine **pasif yapma** tercih edildi.

---

## 4. Code-First ve Migration

**Code-First:** Önce C# sınıflarını (Model) yazarız, veritabanını EF Core bizim için oluşturur. SQL'de `CREATE TABLE` yazmayız.

- `Data/AppDbContext.cs` → Hangi sınıfların tablo olacağını söyler (`DbSet<Question> Questions`).
- `appsettings.json` → Hangi SQL Server'a bağlanılacağını söyler (connection string).
- `Program.cs` → `AddDbContext` ile bu ikisini birleştirir.

**Migration:** Model'deki değişikliklerin veritabanına aktarılma "versiyonu".
- `Add-Migration InitialCreate` → `Migrations/` klasöründe `CreateTable(...)` kodları üretir.
- `Update-Database` → Bu kodları çalıştırır, tabloları oluşturur.
- İleride modele yeni bir alan eklersen: `Add-Migration AlanEklendi` + `Update-Database`.

**Sunumda göster:** `Migrations/..._InitialCreate.cs` dosyasını aç, `CreateTable("Questions", ...)` kısmını göster. Sonra SQL Server Object Explorer'da tabloları göster.

**Seed (örnek veri):** `Data/DbSeeder.cs` uygulama ilk açıldığında veritabanı boşsa admin hesabını ve örnek soruları ekler.

---

## 5. Repository deseni

**Sorun:** Controller'lar doğrudan `_context.Questions.Where(...)` yazarsa veri erişim kodu her yere dağılır, tekrar eder.

**Çözüm:** Veritabanı işlemlerini tek bir katmanda topla.

```
Controller ──> IRepository<T> (arayüz: NE yapılacak)
                   ▲
               Repository<T> (sınıf: NASIL yapılacak - EF Core ile)
```

- `IRepository<T>` / `Repository<T>`: **Generic** → `GetAll, GetById, Find, Count, Add, Update, Delete` tüm tablolar için tek seferde yazıldı. `IRepository<Category>`, `IRepository<User>` diye kullanılır.
- `IQuestionRepository` / `QuestionRepository`: Generic olanı **miras alır**, üstüne sorulara özel sorgular ekler (ör. `GetDetail` → `Include` ile soru + cevaplar + kullanıcılar tek sorguda gelir).
- `Program.cs` içinde kayıt: `AddScoped(typeof(IRepository<>), typeof(Repository<>))`

**Dependency Injection (DI):** Controller'ın constructor'ında `IQuestionRepository questionRepository` yazmamız yeterli; nesneyi ASP.NET Core oluşturup verir. `new` ile kendimiz oluşturmayız.

**"Include ne işe yarar?"** SQL'deki JOIN'dir. `Include(q => q.User)` yazmazsak `question.User` null gelir.

---

## 6. ViewModel nedir, neden kullandık?

Model = veritabanı tablosu. ViewModel = bir sayfanın/formun ihtiyacı.

Örnek: `RegisterViewModel` içinde **ConfirmPassword** var ama veritabanında böyle bir sütun yok. Ayrıca `User` modelinde **Role** var; formda doğrudan `User` kullansaydık kötü niyetli biri forma `Role=Admin` ekleyip admin olabilirdi (**overposting**). ViewModel sadece izin verdiğimiz alanları taşır.

| ViewModel | Kullanıldığı yer |
|---|---|
| `LoginViewModel`, `RegisterViewModel` | Giriş / kayıt formları |
| `QuestionCreateViewModel` | Soru sor formu (+ kategori dropdown listesi) |
| `QuestionDetailViewModel` | Soru detay sayfası (soru + sıralı cevaplar + kullanıcının oyları) |
| `HomeIndexViewModel` | Ana sayfa (sorular + kategoriler + arama) |
| `DashboardViewModel` | Admin istatistikleri |
| `CategoryFormViewModel` | Kategori ekle/düzenle |

**Doğrulama (Validation):** `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Compare]` attribute'ları hem tarayıcıda (jQuery Validation) hem sunucuda (`ModelState.IsValid`) kontrol edilir.

---

## 7. Cookie bazlı oturum ve yetkilendirme

**Kimlik doğrulama (Authentication):** "Sen kimsin?" — **Yetkilendirme (Authorization):** "Buna iznin var mı?"

1. `Program.cs` → `AddAuthentication().AddCookie(...)`: Giriş sayfası, yetkisiz sayfası, süre ayarlanır.
2. `AccountController.Login` → Şifre doğrulanırsa **Claim**'ler oluşturulur (Id, kullanıcı adı, ad soyad, **rol**) ve `HttpContext.SignInAsync` ile **şifrelenmiş cookie** tarayıcıya gönderilir.
3. Sonraki her istekte `app.UseAuthentication()` cookie'yi okur → `User.Identity.IsAuthenticated`, `User.IsInRole("Admin")` kullanılabilir.
4. `[Authorize]` → Giriş yapmamış kişi Login'e yönlendirilir (ör. Soru Sor).
5. `[Authorize(Roles = "Admin")]` → Admin olmayan kişi AccessDenied sayfasına yönlendirilir (tüm admin controller'ları).
6. `Logout` → `SignOutAsync` cookie'yi siler.

**Sunumda göster:** Tarayıcıda F12 > Application > Cookies → `SoruCevap.Auth` cookie'si. `ahmet` ile giriş yapıp adres çubuğuna `/Admin` yaz → "Erişim Engellendi".

**Not:** Rol bilgisi cookie'de tutulduğu için admin bir kullanıcının rolünü değiştirirse, değişiklik o kullanıcı tekrar giriş yapınca geçerli olur.

**Final için:** Yönergeye göre finalde bu yapı **ASP.NET Identity**'ye geçirilecek ve rol yönetimi eklenecek. `PasswordHasher` zaten Identity'nin parçası olduğundan geçiş kolay olacak.

---

## 7.1 Rol kontrolü: Kod nerede, adı ne? (Hocanın sorusu)

"Rolü olmayan kullanıcı Kullanıcılar sayfasına giremez" kuralı 5 adımda çalışır:

| Adım | Ne oluyor? | Dosya | Kodun adı |
|---|---|---|---|
| 1. Rol saklanır | Her kullanıcının veritabanında bir rolü var | `Models/User.cs` | `public string Role { get; set; } = "User";` (Users tablosundaki **Role** sütunu) |
| 2. Rol verilir | Kayıt olan herkes "User" olur, admin hesabı "Admin" olarak oluşturulur, admin panelden rol değiştirilebilir | `AccountController.cs` → `Register`, `Data/DbSeeder.cs`, `Areas/Admin/Controllers/UserController.cs` → `ChangeRole` | `Role = "User"` / `Role = "Admin"` |
| 3. Rol cookie'ye yazılır | Giriş yapınca rol, cookie'nin içine **Claim** olarak konur | `Controllers/AccountController.cs` → `Login` metodu | `new Claim(ClaimTypes.Role, user.Role)` ve `HttpContext.SignInAsync(...)` |
| 4. Rol kontrol edilir | Admin controller'larının en üstündeki etiket, cookie'deki rolü kontrol eder | `Areas/Admin/Controllers/UserController.cs` (ve diğer tüm admin controller'ları) | `[Authorize(Roles = "Admin")]` |
| 5. Yetkisiz kişi yönlendirilir | Rolü Admin olmayan kişi "Erişim Engellendi" sayfasına gider | `Program.cs` | `options.AccessDeniedPath = "/Account/AccessDenied";` |

Ek olarak menüde "Yönetim Paneli" linki sadece admine görünür: `Views/Shared/_Layout.cshtml` → `if (User.IsInRole("Admin"))`.
Giriş yapan kişinin rolü sağ üstte **"Rol: Admin"** veya **"Rol: User"** rozetiyle görünür.

**Önemli cümle (hocaya söyle):** "Menüden linki gizlemek tek başına güvenlik değildir; asıl koruma controller'ın üstündeki `[Authorize(Roles = "Admin")]` etiketidir. Adres çubuğuna `/Admin/User` yazılsa bile sunucu rolü kontrol edip engeller."

**Canlı gösterim:**
1. `ahmet` / `User123!` ile giriş yap → sağ üstte "Rol: User" görünür, menüde Yönetim Paneli yoktur.
2. Adres çubuğuna `/Admin/User` yaz → **Erişim Engellendi** sayfası açılır.
3. Çıkış yap, `admin` / `Admin123!` ile giriş yap → otomatik olarak Yönetim Paneli açılır; solda **Dashboard, Kategoriler, Sorular, Cevaplar, Kullanıcılar, Soru Portalına Git** menüsü vardır.
4. Kullanıcılar sayfasında `ahmet`'e "Admin Yap" de → ahmet çıkış yapıp tekrar girince artık panele girebilir (rol cookie'de tutulduğu için yeniden giriş gerekir).

---

## 8. Yönetici paneli (Area)

`Areas/Admin/` klasörü, sitenin içinde ayrı bir "alt site" gibidir:
- Kendi Controller'ları (`[Area("Admin")]` attribute'u ile)
- Kendi View'ları ve **kendi layout'u** (`_AdminLayout.cshtml` → sol menülü panel tasarımı)
- Kendi rotası: `Program.cs` → `{area:exists}/{controller=Dashboard}/{action=Index}/{id?}`

| Sayfa | İşlevler |
|---|---|
| Dashboard | Kullanıcı/soru/cevap/kategori sayıları, son sorular |
| Kategoriler | Listele, ekle, düzenle, **sil (AJAX)** — içinde soru olan kategori silinemez |
| Sorular | Listele, ara, **yayından kaldır/yayınla (AJAX)**, sil |
| Cevaplar | Listele, **sil (AJAX)** |
| Kullanıcılar | Listele, **aktif/pasif yap (AJAX)**, Admin/User rolü ver |

---

## 9. AJAX

**Normal form:** Gönder → sayfa tamamen yeniden yüklenir.
**AJAX:** JavaScript arka planda istek atar → sunucu **JSON** döner → sadece sayfanın ilgili kısmı güncellenir.

Örnek: Cevaba oy verme (`Views/Question/Detail.cshtml` + `QuestionController.Vote`)

```javascript
$.ajax({
    url: '/Question/Vote/' + answerId,
    type: 'POST',
    headers: { 'RequestVerificationToken': token },
    success: function (result) {               // sunucudan gelen JSON
        $('#vote-count-' + answerId).text(result.voteCount);
    }
});
```

```csharp
public IActionResult Vote(int id)
{
    ...
    return Json(new { success = true, voted = voted, voteCount = voteCount });
}
```

**RequestVerificationToken nedir?** `[ValidateAntiForgeryToken]` başka bir sitenin, kullanıcı adına gizlice istek göndermesini (CSRF saldırısı) engeller. Formlar bu token'ı otomatik ekler; AJAX'ta biz header'a ekliyoruz.

**Sunumda göster:** F12 > Network sekmesini aç, oy butonuna bas → `Vote` isteğini ve dönen JSON'ı göster. Sayfanın yenilenmediğini vurgula.

---

## 10. Sunum senaryosu (yaklaşık 5-7 dakika)

1. **Solution Explorer**: Klasör yapısını göster (Models, ViewModels, Repositories, Controllers, Views, Areas/Admin).
2. **Veritabanı**: `AppDbContext` → `Migrations` → SQL Server Object Explorer'da tablolar ve ilişkiler.
3. **Repository**: `IRepository` → `Repository` → `QuestionRepository` (miras ve Include) → `Program.cs`'teki kayıt.
4. **Site**: Ana sayfa, kategori filtresi, arama, soru detayı. `ahmet` olarak giriş → soru sor → başka bir hesapla cevap ver → oy ver (AJAX) → soru sahibi en iyi cevabı seçer.
5. **Yetki**: `ahmet` ile `/Admin` → Erişim Engellendi. Cookie'yi F12'de göster.
6. **Admin**: `admin` ile giriş → Dashboard → Kategori ekle/sil (AJAX) → Soru gizle (AJAX) → Kullanıcı pasif yap (AJAX) → pasif kullanıcı giriş yapamıyor.
7. **GitHub**: Repoyu göster.

---

## 11. Hocanın sorabileceği sorular

- **Scoped / Singleton / Transient farkı?** Scoped: her HTTP isteğinde bir nesne (DbContext ve repository için doğru olan). Singleton: uygulama boyunca tek nesne. Transient: her istendiğinde yeni nesne.
- **GET ve POST farkı?** GET veri getirir (form göster, listele), POST veri değiştirir (kaydet, sil). Silme gibi işlemler bu yüzden hep POST.
- **TempData nedir?** Yönlendirmeden (Redirect) sonraki sayfaya tek seferlik mesaj taşır ("Kategori eklendi").
- **ViewBag nedir?** Controller'dan View'a küçük ek veri göndermenin kolay yolu (ör. `ViewBag.Search`). Asıl veri için ViewModel tercih edilir.
- **Middleware sırası neden önemli?** `UseAuthentication` önce çalışmalı ki `UseAuthorization` kullanıcının kim olduğunu bilsin.
- **Model Binding nedir?** Formdan gelen `name="Title"` alanının otomatik olarak `model.Title`'a dolması.
- **Soru sahibi olmayan biri "en iyi cevap" seçebilir mi?** Hayır; buton gizli olsa bile sunucuda (`AcceptAnswer`) tekrar kontrol ediliyor. Güvenlik kontrolleri her zaman sunucuda yapılır.
