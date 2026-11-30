using System.ComponentModel.DataAnnotations;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.ViewModels;

// Admin paneli ana sayfası (Dashboard) istatistikleri
public class DashboardViewModel
{
    public int UserCount { get; set; }
    public int QuestionCount { get; set; }
    public int AnswerCount { get; set; }
    public int CategoryCount { get; set; }
    public int PassiveQuestionCount { get; set; }
    public List<Question> LatestQuestions { get; set; } = new List<Question>();
}

// Kategori ekleme / düzenleme formu
public class CategoryFormViewModel
{
    public int Id { get; set; } // 0 ise yeni kayıt, değilse düzenleme

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla 50 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; }

    [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string Description { get; set; }

    [Display(Name = "Aktif")]
    public bool IsActive { get; set; } = true;
}
