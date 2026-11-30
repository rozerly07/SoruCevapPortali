using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers;

public class HomeController : Controller
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IRepository<Category> _categoryRepository;

    public HomeController(IQuestionRepository questionRepository, IRepository<Category> categoryRepository)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
    }

    // GET: /  veya  /Home/Index?search=sql&categoryId=2
    // Parametreler adres çubuğundaki değerlerden otomatik doldurulur (Model Binding).
    public IActionResult Index(string search, int? categoryId)
    {
        var model = new HomeIndexViewModel
        {
            Questions = _questionRepository.GetActiveQuestions(search, categoryId),
            Categories = _categoryRepository.Find(c => c.IsActive),
            Search = search,
            CategoryId = categoryId
        };

        return View(model);
    }

    public IActionResult Error()
    {
        return View();
    }
}
