using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Hubs;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    public class SiteController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<GeneralHub> _generalHub;

        public SiteController(QuestionRepository questionRepository, CategoryRepository categoryRepository, AnswerRepository answerRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf, IHubContext<GeneralHub> generalHub)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _answerRepository = answerRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var questions = await _questionRepository.Where(q => q.IsActive == true).OrderByDescending(q => q.Created).ToListAsync();
            if (categoryId != null)
            {
                questions = questions.Where(q => q.CategoryId == categoryId).ToList();
            }
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);

            foreach (var item in questionModels)
            {
                var category = await _categoryRepository.GetByIdAsync(item.CategoryId);
                item.CategoryName = category.Name;

                var user = await _userManager.FindByIdAsync(item.UserId);
                item.UserFullName = user != null ? user.FullName : "Silinmiş Üye";

                item.AnswerCount = _answerRepository.Where(a => a.QuestionId == item.Id).Count();
            }

            ViewBag.Categories = await _categoryRepository.Where(c => c.IsActive == true).ToListAsync();
            return View(questionModels);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);

            question.ViewCount++;
            await _questionRepository.UpdateAsync(question);

            var questionModel = _mapper.Map<QuestionModel>(question);
            var category = await _categoryRepository.GetByIdAsync(question.CategoryId);
            questionModel.CategoryName = category.Name;
            var user = await _userManager.FindByIdAsync(question.UserId);
            questionModel.UserFullName = user != null ? user.FullName : "Silinmiş Üye";

            ViewBag.IsOwner = question.UserId == _userManager.GetUserId(User);
            return View(questionModel);
        }

        [Authorize]
        public async Task<IActionResult> Ask()
        {
            var categories = await _categoryRepository.Where(c => c.IsActive == true).ToListAsync();
            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToList();
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Ask(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                _notyf.Error("Başlık ve soru alanlarını doldurunuz!");
                return RedirectToAction("Ask");
            }

            var question = new Question();
            question.Title = model.Title;
            question.Content = model.Content;
            question.CategoryId = model.CategoryId;
            question.UserId = _userManager.GetUserId(User);
            question.IsActive = true;
            question.Created = DateTime.Now;
            question.Updated = DateTime.Now;
            await _questionRepository.AddAsync(question);

            int questionCount = _questionRepository.Where(q => q.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onQuestionAdd", questionCount);

            _notyf.Success("Sorunuz yayınlandı.");
            return RedirectToAction("Detail", new { id = question.Id });
        }

        [Authorize]
        public async Task<IActionResult> MyQuestions()
        {
            var userId = _userManager.GetUserId(User);
            var questions = await _questionRepository.Where(q => q.UserId == userId).ToListAsync();
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);

            foreach (var item in questionModels)
            {
                var category = await _categoryRepository.GetByIdAsync(item.CategoryId);
                item.CategoryName = category.Name;
                item.AnswerCount = _answerRepository.Where(a => a.QuestionId == item.Id).Count();
            }
            return View(questionModels);
        }
    }
}
