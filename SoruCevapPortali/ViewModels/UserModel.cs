using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class UserModel
    {
        public string Id { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        public string? UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Rol")]
        public string? Role { get; set; }

        public string? PhotoUrl { get; set; }
    }
}
