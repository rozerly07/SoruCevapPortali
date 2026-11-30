using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models;

// Categories tablosu: Programlama, Veritabanı gibi soru kategorileri.
public class Category
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; }

    [StringLength(250)]
    public string Description { get; set; }

    public bool IsActive { get; set; } = true;

    // Bir kategoride birden çok soru olur (1-N).
    public List<Question> Questions { get; set; } = new List<Question>();
}
