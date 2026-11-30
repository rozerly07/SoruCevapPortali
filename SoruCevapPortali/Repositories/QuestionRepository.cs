using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;
using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories;

// Repository<Question>'dan miras aldığı için Add/Update/Delete/GetById hazır gelir.
public class QuestionRepository : Repository<Question>, IQuestionRepository
{
    public QuestionRepository(AppDbContext context) : base(context)
    {
    }

    // Ana sayfa: sadece aktif sorular, isteğe bağlı arama ve kategori filtresi.
    // Include: ilişkili tabloyu da getir (SQL'deki JOIN). Yoksa q.User null gelir.
    public List<Question> GetActiveQuestions(string search, int? categoryId)
    {
        var query = _dbSet
            .Include(q => q.User)
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .Where(q => q.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(q => q.Title.Contains(search) || q.Content.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(q => q.CategoryId == categoryId.Value);
        }

        return query.OrderByDescending(q => q.CreatedAt).ToList();
    }

    // Soru detay sayfası: soru + soran kişi + kategori + cevaplar + cevabı yazanlar + oylar
    public Question GetDetail(int id)
    {
        return _dbSet
            .Include(q => q.User)
            .Include(q => q.Category)
            .Include(q => q.Answers).ThenInclude(a => a.User)
            .Include(q => q.Answers).ThenInclude(a => a.Votes)
            .FirstOrDefault(q => q.Id == id);
    }

    public List<Question> GetByUser(int userId)
    {
        return _dbSet
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .Where(q => q.UserId == userId)
            .OrderByDescending(q => q.CreatedAt)
            .ToList();
    }

    // Admin paneli: aktif/pasif tüm sorular
    public List<Question> GetAllWithDetails(string search)
    {
        var query = _dbSet
            .Include(q => q.User)
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(q => q.Title.Contains(search));
        }

        return query.OrderByDescending(q => q.CreatedAt).ToList();
    }

    public List<Question> GetLatest(int count)
    {
        return _dbSet
            .Include(q => q.User)
            .Include(q => q.Category)
            .OrderByDescending(q => q.CreatedAt)
            .Take(count)
            .ToList();
    }

    // Görüntülenme sayısını doğrudan veritabanında 1 artırır:
    // UPDATE Questions SET ViewCount = ViewCount + 1 WHERE Id = @id
    public void IncreaseViewCount(int id)
    {
        _dbSet.Where(q => q.Id == id)
              .ExecuteUpdate(s => s.SetProperty(q => q.ViewCount, q => q.ViewCount + 1));
    }
}
