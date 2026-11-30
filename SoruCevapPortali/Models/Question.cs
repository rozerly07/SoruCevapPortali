using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models;

// Questions tablosu.
public class Question
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; }

    [Required]
    public string Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int ViewCount { get; set; }

    // Admin uygunsuz bir soruyu pasif yaparak sitede gizleyebilir.
    public bool IsActive { get; set; } = true;

    // Foreign Key (yabancı anahtar): soruyu soran kullanıcı
    public int UserId { get; set; }
    public User User { get; set; }

    // Foreign Key: sorunun kategorisi
    public int CategoryId { get; set; }
    public Category Category { get; set; }

    // Bir sorunun birden çok cevabı olur.
    public List<Answer> Answers { get; set; } = new List<Answer>();
}
