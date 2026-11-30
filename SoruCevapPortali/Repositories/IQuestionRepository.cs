using SoruCevapPortali.Models;

namespace SoruCevapPortali.Repositories;

// Sorulara özel işlemler. Genel işlemleri (Add, Delete...) IRepository<Question>'dan miras alır,
// ilişkili tabloları da getiren (Include) özel sorguları burada ekleriz.
public interface IQuestionRepository : IRepository<Question>
{
    List<Question> GetActiveQuestions(string search, int? categoryId);
    Question GetDetail(int id);
    List<Question> GetByUser(int userId);
    List<Question> GetAllWithDetails(string search);
    List<Question> GetLatest(int count);
    void IncreaseViewCount(int id);
}
