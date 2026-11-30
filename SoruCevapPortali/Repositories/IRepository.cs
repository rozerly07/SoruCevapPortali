using System.Linq.Expressions;

namespace SoruCevapPortali.Repositories;

// Generic (genel) Repository arayüzü.
// "T" yerine User, Category, Question... hangi sınıf gelirse o tablo için aynı temel işlemler kullanılır.
// Böylece her tablo için Ekle/Sil/Güncelle kodunu tekrar tekrar yazmayız.
public interface IRepository<T> where T : class
{
    List<T> GetAll();
    List<T> Find(Expression<Func<T, bool>> filter); // Örn: Find(u => u.UserName == "admin")
    T GetById(int id);
    int Count(Expression<Func<T, bool>> filter = null);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
