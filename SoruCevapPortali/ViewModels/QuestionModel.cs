using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class QuestionModel : BaseModel
    {
        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık Giriniz!")]
        [StringLength(150, ErrorMessage = "Başlık en fazla 150 karakter olabilir!")]
        public string Title { get; set; }

        [Display(Name = "Soru")]
        [Required(ErrorMessage = "Sorunuzu Yazınız!")]
        public string Content { get; set; }

        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Görüntülenme")]
        public int ViewCount { get; set; }

        public string? UserId { get; set; }
        public string? CategoryName { get; set; }
        public string? UserFullName { get; set; }
        public int AnswerCount { get; set; }
    }
}
