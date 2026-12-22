namespace SoruCevapPortali.Models
{
    public class AnswerVote : BaseEntity
    {
        public int AnswerId { get; set; }
        public Answer Answer { get; set; }

        public string UserId { get; set; }
    }
}
