using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers;

// [Area("Admin")]: Bu controller Admin bölgesine aittir -> adresi /Admin/Dashboard
// [Authorize(Roles = "Admin")]: Sadece cookie'sinde Role=Admin olan kullanıcı girebilir.
//   Giriş yapmamışsa -> Login sayfası, giriş yapmış ama Admin değilse -> AccessDenied sayfası.
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;

    public DashboardController(
        IRepository<User> userRepository,
        IRepository<Category> categoryRepository,
        IQuestionRepository questionRepository,
        IAnswerRepository answerRepository)
    {
        _userRepository = userRepository;
        _categoryRepository = categoryRepository;
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
    }

    public IActionResult Index()
    {
        var model = new DashboardViewModel
        {
            UserCount = _userRepository.Count(),
            CategoryCount = _categoryRepository.Count(),
            QuestionCount = _questionRepository.Count(),
            AnswerCount = _answerRepository.Count(),
            PassiveQuestionCount = _questionRepository.Count(q => !q.IsActive),
            LatestQuestions = _questionRepository.GetLatest(5)
        };

        return View(model);
    }
}
