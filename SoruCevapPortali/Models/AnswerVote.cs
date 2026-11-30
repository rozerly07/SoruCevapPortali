namespace SoruCevapPortali.Models;

// AnswerVotes tablosu: hangi kullanıcı hangi cevaba "faydalı" oyu verdi?
// (AnswerId + UserId) ikilisi benzersizdir; yani bir kullanıcı bir cevaba yalnızca bir kez oy verebilir.
public class AnswerVote
{
    public int Id { get; set; }

    public int AnswerId { get; set; }
    public Answer Answer { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }
}
