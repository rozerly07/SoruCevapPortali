using System.ComponentModel.DataAnnotations;

namespace SoruCevapPortali.Models;

// Answers tablosu.
public class Answer
{
    public int Id { get; set; }

    [Required]
    public string Content { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Soru sahibinin "en iyi cevap" olarak seçtiği cevap.
    public bool IsAccepted { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public int QuestionId { get; set; }
    public Question Question { get; set; }

    // Bu cevaba verilen oylar.
    public List<AnswerVote> Votes { get; set; } = new List<AnswerVote>();
}
