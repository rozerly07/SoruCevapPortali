using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models;

// Users tablosu. Her özellik (property) tabloda bir sütun olur.
public class User
{
    public int Id { get; set; } // "Id" adı EF Core tarafından otomatik Primary Key kabul edilir.

    [Required, StringLength(50)]
    public string UserName { get; set; }

    [Required, StringLength(100)]
    public string Email { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; }

    // Şifrenin kendisi DEĞİL, hash'lenmiş (geri çevrilemez şekilde şifrelenmiş) hali saklanır.
    [Required]
    public string PasswordHash { get; set; }

    // "Admin" veya "User". Cookie'ye rol bilgisi olarak yazılır.
    [Required, StringLength(20)]
    public string Role { get; set; } = "User";

    // Admin bir kullanıcıyı silmek yerine pasif yapar; pasif kullanıcı giriş yapamaz.
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation property: bir kullanıcının birden çok sorusu ve cevabı olabilir (1-N ilişki).
    public List<Question> Questions { get; set; } = new List<Question>();
    public List<Answer> Answers { get; set; } = new List<Answer>();
}
