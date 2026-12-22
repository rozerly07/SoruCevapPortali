using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.ViewModels
{
    public class AnswerModel : BaseModel
    {
        [Display(Name = "Cevap")]
        [Required(ErrorMessage = "Cevap Yazınız!")]
        public string Content { get; set; }

        public bool IsAccepted { get; set; }
        public int QuestionId { get; set; }

        public string? UserId { get; set; }
        public string? UserFullName { get; set; }
        public string? QuestionTitle { get; set; }

        public int VoteCount { get; set; }
        public bool IsVoted { get; set; }
        public bool IsMine { get; set; }
    }
}
