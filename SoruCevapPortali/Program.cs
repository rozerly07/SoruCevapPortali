using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// 1) SERVİSLERİN KAYDI (Dependency Injection)
//    Burada "uygulamanın ihtiyaç duyacağı nesneleri" tanıtıyoruz.
//    Controller'lar bunları constructor'larında isteyince ASP.NET Core otomatik verir.
// ---------------------------------------------------------------

// MVC (Controller + View) desteği
builder.Services.AddControllersWithViews();

// Veritabanı bağlantısı: appsettings.json içindeki "DefaultConnection" kullanılır.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository'ler. AddScoped = her HTTP isteği için bir tane nesne oluşturulur.
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnswerRepository, AnswerRepository>();

// Cookie bazlı kimlik doğrulama.
// Kullanıcı giriş yapınca tarayıcıya şifrelenmiş bir cookie bırakılır;
// sonraki her istekte bu cookie okunarak kullanıcının kim olduğu ve rolü anlaşılır.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";              // Giriş yapmamış kullanıcı buraya yönlendirilir
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied"; // Yetkisi olmayan (ör. Admin olmayan) buraya
        options.ExpireTimeSpan = TimeSpan.FromHours(2);     // Oturum süresi
        options.SlidingExpiration = true;                   // Kullanıcı aktif oldukça süre uzar
        options.Cookie.Name = "SoruCevap.Auth";
        options.Cookie.HttpOnly = true;                     // JavaScript cookie'yi okuyamaz (güvenlik)
    });

var app = builder.Build();

// ---------------------------------------------------------------
// 2) VERİTABANINI HAZIRLAMA
//    Bekleyen migration'lar uygulanır ve veritabanı boşsa örnek veriler eklenir.
// ---------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
    DbSeeder.Seed(context);
}

// ---------------------------------------------------------------
// 3) MIDDLEWARE SIRASI (isteğin geçtiği "boru hattı")
//    Sıra önemlidir: Authentication, Authorization'dan ÖNCE gelmelidir.
// ---------------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();      // wwwroot içindeki css/js dosyaları

app.UseRouting();

app.UseAuthentication();   // "Bu kullanıcı kim?" (cookie okunur)
app.UseAuthorization();    // "Bu sayfaya girmeye yetkisi var mı?"

// Admin paneli Area'sı için rota: /Admin/Category/Index gibi
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Genel site rotası: /Question/Detail/5 gibi
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
