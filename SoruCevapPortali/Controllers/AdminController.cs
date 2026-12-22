using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AdminController(CategoryRepository categoryRepository, QuestionRepository questionRepository, AnswerRepository answerRepository, UserManager<AppUser> userManager, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _questionRepository = questionRepository;
            _answerRepository = answerRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.CategoryCount = _categoryRepository.Where(c => c.IsActive == true).Count();
            ViewBag.QuestionCount = _questionRepository.Where(q => q.IsActive == true).Count();
            ViewBag.AnswerCount = _answerRepository.Where(a => a.IsActive == true).Count();
            ViewBag.UserCount = _userManager.Users.Count();

            var questions = await _questionRepository.Where(q => q.Id > 0).OrderByDescending(q => q.Created).Take(5).ToListAsync();
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);
            foreach (var item in questionModels)
            {
                var user = await _userManager.FindByIdAsync(item.UserId ?? "");
                item.UserFullName = user != null ? user.FullName : "Silinmiş Üye";
            }
            return View(questionModels);
        }
    }
}
