using Microsoft.AspNetCore.Identity;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Data;

// Uygulama ilk çalıştığında veritabanı boşsa örnek veriler ekler.
// Böylece hocaya sunarken site boş görünmez ve admin hesabı hazır olur.
public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        // Daha önce veri eklenmişse tekrar ekleme.
        if (context.Users.Any())
        {
            return;
        }

        var hasher = new PasswordHasher<User>();

        var admin = new User { UserName = "admin", Email = "admin@sorucevap.com", FullName = "Site Yöneticisi", Role = "Admin" };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        var ahmet = new User { UserName = "ahmet", Email = "ahmet@sorucevap.com", FullName = "Ahmet Yılmaz", Role = "User" };
        ahmet.PasswordHash = hasher.HashPassword(ahmet, "User123!");

        var ayse = new User { UserName = "ayse", Email = "ayse@sorucevap.com", FullName = "Ayşe Demir", Role = "User" };
        ayse.PasswordHash = hasher.HashPassword(ayse, "User123!");

        var programlama = new Category { Name = "Programlama", Description = "C#, Java, Python ve diğer diller" };
        var veritabani = new Category { Name = "Veritabanı", Description = "SQL Server, MySQL, sorgular" };
        var web = new Category { Name = "Web Tasarım", Description = "HTML, CSS, Bootstrap, JavaScript" };
        var genel = new Category { Name = "Genel", Description = "Diğer konular" };

        var q1 = new Question
        {
            Title = "ASP.NET Core MVC'de Controller ne işe yarar?",
            Content = "MVC yapısını yeni öğreniyorum. Controller'ın görevi tam olarak nedir, View ile nasıl haberleşir?",
            User = ahmet,
            Category = programlama,
            CreatedAt = DateTime.Now.AddDays(-2),
            ViewCount = 12
        };
        var q2 = new Question
        {
            Title = "SQL Server'da INNER JOIN ile LEFT JOIN farkı nedir?",
            Content = "İki tabloyu birleştirirken hangisini ne zaman kullanmalıyım? Örnekle açıklayabilir misiniz?",
            User = ayse,
            Category = veritabani,
            CreatedAt = DateTime.Now.AddDays(-1),
            ViewCount = 7
        };
        var q3 = new Question
        {
            Title = "Bootstrap ile responsive menü nasıl yapılır?",
            Content = "Mobilde açılıp kapanan bir menü yapmak istiyorum. Bootstrap 5'te hangi sınıfları kullanmalıyım?",
            User = ahmet,
            Category = web,
            CreatedAt = DateTime.Now.AddHours(-5)
        };

        var a1 = new Answer
        {
            Content = "Controller, kullanıcıdan gelen isteği karşılar, gerekli veriyi Model/Repository üzerinden alır ve uygun View'a gönderir. Yani trafik polisi gibidir.",
            User = ayse,
            Question = q1,
            IsAccepted = true,
            CreatedAt = DateTime.Now.AddDays(-1)
        };
        var a2 = new Answer
        {
            Content = "INNER JOIN sadece iki tabloda da eşleşen kayıtları getirir. LEFT JOIN ise soldaki tablonun tüm kayıtlarını getirir, eşleşme yoksa sağ taraf NULL olur.",
            User = ahmet,
            Question = q2,
            CreatedAt = DateTime.Now.AddHours(-10)
        };

        context.Users.AddRange(admin, ahmet, ayse);
        context.Categories.AddRange(programlama, veritabani, web, genel);
        context.Questions.AddRange(q1, q2, q3);
        context.Answers.AddRange(a1, a2);
        context.AnswerVotes.Add(new AnswerVote { Answer = a1, User = ahmet });

        // Hepsi tek seferde veritabanına yazılır. EF Core, ilişkileri (User = ahmet gibi) kendisi Id'ye çevirir.
        context.SaveChanges();
    }
}
