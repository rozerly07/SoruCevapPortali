using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories
{
    public class AnswerVoteRepository : GenericRepository<AnswerVote>
    {
        public AnswerVoteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
