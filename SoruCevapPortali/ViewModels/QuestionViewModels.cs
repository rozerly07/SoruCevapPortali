using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.ViewModels;

// Ana sayfa: soru listesi + kategori listesi + mevcut arama/filtre değerleri
public class HomeIndexViewModel
{
    public List<Question> Questions { get; set; } = new List<Question>();
    public List<Category> Categories { get; set; } = new List<Category>();
    public string Search { get; set; }
    public int? CategoryId { get; set; }
}

// "Soru Sor" formu
public class QuestionCreateViewModel
{
    [Required(ErrorMessage = "Başlık zorunludur.")]
    [StringLength(150, MinimumLength = 10, ErrorMessage = "Başlık 10-150 karakter olmalıdır.")]
    [Display(Name = "Başlık")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Soru içeriği zorunludur.")]
    [MinLength(20, ErrorMessage = "Sorunuzu en az 20 karakterle açıklayınız.")]
    [Display(Name = "Sorunuz")]
    public string Content { get; set; }

    [Required(ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int? CategoryId { get; set; }

    // Açılır liste (dropdown) için kategoriler. Formdan geri gelmez, her seferinde doldurulur.
    public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
}

// Soru detay sayfasındaki "Cevap Yaz" formu
public class AnswerCreateViewModel
{
    public int QuestionId { get; set; }

    [Required(ErrorMessage = "Cevap boş olamaz.")]
    [MinLength(5, ErrorMessage = "Cevap en az 5 karakter olmalıdır.")]
    [Display(Name = "Cevabınız")]
    public string Content { get; set; }
}

// Soru detay sayfası için gereken her şey tek bir pakette
public class QuestionDetailViewModel
{
    public Question Question { get; set; }
    public List<Answer> Answers { get; set; } = new List<Answer>(); // sıralanmış cevaplar
    public AnswerCreateViewModel NewAnswer { get; set; }
    public int? CurrentUserId { get; set; }
    public bool IsOwner { get; set; } // Giriş yapan kişi sorunun sahibi mi?
    public List<int> VotedAnswerIds { get; set; } = new List<int>(); // Kullanıcının oy verdiği cevaplar
}
