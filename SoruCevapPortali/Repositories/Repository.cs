using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Data;

namespace SoruCevapPortali.Repositories;

// IRepository<T> arayüzünün EF Core ile yazılmış gerçek hali.
// Controller'lar veritabanına (DbContext'e) doğrudan değil, bu sınıf üzerinden erişir.
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>(); // T hangi sınıfsa onun tablosu
    }

    public List<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public List<T> Find(Expression<Func<T, bool>> filter)
    {
        return _dbSet.Where(filter).ToList();
    }

    public T GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public int Count(Expression<Func<T, bool>> filter = null)
    {
        return filter == null ? _dbSet.Count() : _dbSet.Count(filter);
    }

    public void Add(T entity)
    {
        _dbSet.Add(entity);
        _context.SaveChanges(); // INSERT sorgusu burada çalışır
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
        _context.SaveChanges(); // UPDATE
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
        _context.SaveChanges(); // DELETE
    }
}
