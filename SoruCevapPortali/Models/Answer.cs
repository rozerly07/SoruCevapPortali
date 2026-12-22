namespace SoruCevapPortali.Models
{
    public class Answer : BaseEntity
    {
        public string Content { get; set; }

        public bool IsAccepted { get; set; }

        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public string UserId { get; set; }
    }
}
