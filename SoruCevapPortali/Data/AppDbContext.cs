using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Data;

// DbContext: C# kodu ile SQL Server veritabanı arasındaki köprü.
// Her DbSet<T> veritabanında bir tabloyu temsil eder.
public class AppDbContext : DbContext
{
    // Bağlantı ayarları (connection string) Program.cs'ten bu constructor ile gelir.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<AnswerVote> AnswerVotes { get; set; }

    // Fluent API: attribute'larla ([Required] gibi) yapılamayan ayarları burada yaparız.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aynı kullanıcı adı / e-posta ile ikinci bir kayıt açılamasın.
        modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // Bir kullanıcı aynı cevaba iki kez oy veremesin.
        modelBuilder.Entity<AnswerVote>().HasIndex(v => new { v.AnswerId, v.UserId }).IsUnique();

        // --- Silme davranışları (OnDelete) ---
        // SQL Server, bir tabloya birden fazla yoldan "zincirleme silme" (cascade) gelmesine izin vermez.
        // Örn: User silinince -> Question silinir -> Answer silinir, AYRICA User -> Answer da silinirse
        // Answer'a iki yol olur ve migration hata verir. Bu yüzden bazı ilişkileri Restrict yapıyoruz.
        // (Zaten kullanıcıları silmiyoruz, pasif yapıyoruz.)
        modelBuilder.Entity<Answer>()
            .HasOne(a => a.User)
            .WithMany(u => u.Answers)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AnswerVote>()
            .HasOne(v => v.User)
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // İçinde soru olan bir kategori silinemesin (sorular yanlışlıkla silinmesin).
        modelBuilder.Entity<Question>()
            .HasOne(q => q.Category)
            .WithMany(c => c.Questions)
            .HasForeignKey(q => q.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Soru silinince cevapları, cevap silinince oyları da silinsin (Cascade - varsayılan davranış).
    }
}
