using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class RoleModel
    {
        public string? Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        public string Name { get; set; }

        public int UserCount { get; set; }
    }
}
