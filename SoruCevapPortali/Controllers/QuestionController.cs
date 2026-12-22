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
    [Authorize(Roles = "Admin")]
    public class QuestionController : Controller
    {
        private readonly QuestionRepository _questionRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly AnswerRepository _answerRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly IHubContext<GeneralHub> _generalHub;

        public QuestionController(QuestionRepository questionRepository, CategoryRepository categoryRepository, AnswerRepository answerRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notify, IHubContext<GeneralHub> generalHub)
        {
            _questionRepository = questionRepository;
            _categoryRepository = categoryRepository;
            _answerRepository = answerRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notify = notify;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index()
        {
            var questions = await _questionRepository.Where(q => q.Id > 0).OrderByDescending(q => q.Created).ToListAsync();
            var questionModels = _mapper.Map<List<QuestionModel>>(questions);

            foreach (var item in questionModels)
            {
                var category = await _categoryRepository.GetByIdAsync(item.CategoryId);
                item.CategoryName = category?.Name;

                var user = await _userManager.FindByIdAsync(item.UserId ?? "");
                item.UserFullName = user != null ? user.FullName : "Silinmiş Üye";

                item.AnswerCount = _answerRepository.Where(a => a.QuestionId == item.Id).Count();
            }
            return View(questionModels);
        }

        public async Task<IActionResult> Update(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            var questionModel = _mapper.Map<QuestionModel>(question);
            await FillCategorySelectList();
            return View(questionModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(QuestionModel model)
        {
            if (!ModelState.IsValid)
            {
                await FillCategorySelectList();
                return View(model);
            }
            var question = await _questionRepository.GetByIdAsync(model.Id);
            question.Title = model.Title;
            question.Content = model.Content;
            question.CategoryId = model.CategoryId;
            question.IsActive = model.IsActive;
            question.Updated = DateTime.Now;
            await _questionRepository.UpdateAsync(question);

            int questionCount = _questionRepository.Where(q => q.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onQuestionUpdate", questionCount);
            _notify.Success("Soru Güncellendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var question = await _questionRepository.GetByIdAsync(id);
            var questionModel = _mapper.Map<QuestionModel>(question);
            return View(questionModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(QuestionModel model)
        {
            await _questionRepository.DeleteAsync(model.Id);

            int questionCount = _questionRepository.Where(q => q.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onQuestionDelete", questionCount);
            _notify.Success("Soru Silindi.");
            return RedirectToAction("Index");
        }

        private async Task FillCategorySelectList()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToList();
        }
    }
}
