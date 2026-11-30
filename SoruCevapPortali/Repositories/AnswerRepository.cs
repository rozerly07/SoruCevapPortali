using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories;

public class AnswerRepository : Repository<Answer>, IAnswerRepository
{
    public AnswerRepository(AppDbContext context) : base(context)
    {
    }

    // Admin paneli için: cevap + yazan kullanıcı + hangi soruya ait olduğu
    public List<Answer> GetAllWithDetails()
    {
        return _dbSet
            .Include(a => a.User)
            .Include(a => a.Question)
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
    }

    public Answer GetWithQuestion(int id)
    {
        return _dbSet
            .Include(a => a.Question)
            .FirstOrDefault(a => a.Id == id);
    }
}
