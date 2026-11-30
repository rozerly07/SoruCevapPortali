using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories;

public interface IAnswerRepository : IRepository<Answer>
{
    List<Answer> GetAllWithDetails();
    Answer GetWithQuestion(int id);
}
