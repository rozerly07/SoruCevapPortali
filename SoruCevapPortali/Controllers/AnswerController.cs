using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortali.Hubs;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    public class AnswerController : Controller
    {
        private readonly AnswerRepository _answerRepository;
        private readonly AnswerVoteRepository _answerVoteRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notify;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel _result = new ResultModel();

        public AnswerController(AnswerRepository answerRepository, AnswerVoteRepository answerVoteRepository, QuestionRepository questionRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notify, IHubContext<GeneralHub> generalHub)
        {
            _answerRepository = answerRepository;
            _answerVoteRepository = answerVoteRepository;
            _questionRepository = questionRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notify = notify;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> List(int id)
        {
            var answers = await _answerRepository.Where(a => a.QuestionId == id && a.IsActive == true).ToListAsync();
            var answerModels = _mapper.Map<List<AnswerModel>>(answers);

            var currentUserId = _userManager.GetUserId(User);

            foreach (var item in answerModels)
            {
                var user = await _userManager.FindByIdAsync(item.UserId ?? "");
                item.UserFullName = user != null ? user.FullName : "Silinmiş Üye";

                item.VoteCount = _answerVoteRepository.Where(v => v.AnswerId == item.Id).Count();
                item.IsVoted = _answerVoteRepository.Where(v => v.AnswerId == item.Id && v.UserId == currentUserId).Count() > 0;
                item.IsMine = item.UserId == currentUserId;
            }

            answerModels = answerModels
                .OrderByDescending(a => a.IsAccepted)
                .ThenByDescending(a => a.VoteCount)
                .ThenBy(a => a.Created)
                .ToList();

            return Json(answerModels);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Add(AnswerModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Content))
            {
                _result.Status = false;
                _result.Message = "Cevap boş olamaz!";
                return Json(_result);
            }

            var answer = new Answer();
            answer.Content = model.Content;
            answer.QuestionId = model.QuestionId;
            answer.UserId = _userManager.GetUserId(User);
            answer.IsActive = true;
            answer.Created = DateTime.Now;
            answer.Updated = DateTime.Now;
            await _answerRepository.AddAsync(answer);

            int answerCount = _answerRepository.Where(a => a.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onAnswerAdd", answerCount);

            _result.Status = true;
            _result.Message = "Cevabınız Eklendi";
            return Json(_result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Accept(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            var question = await _questionRepository.GetByIdAsync(answer.QuestionId);

            if (question.UserId != _userManager.GetUserId(User))
            {
                _result.Status = false;
                _result.Message = "Sadece soru sahibi en iyi cevabı seçebilir!";
                return Json(_result);
            }

            var answers = await _answerRepository.Where(a => a.QuestionId == question.Id).ToListAsync();
            foreach (var item in answers)
            {
                item.IsAccepted = item.Id == id;
                await _answerRepository.UpdateAsync(item);
            }

            _result.Status = true;
            _result.Message = "En İyi Cevap Seçildi";
            return Json(_result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Vote(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            var userId = _userManager.GetUserId(User);

            if (answer.UserId == userId)
            {
                _result.Status = false;
                _result.Message = "Kendi cevabınıza oy veremezsiniz!";
                return Json(_result);
            }

            var vote = await _answerVoteRepository.Where(v => v.AnswerId == id && v.UserId == userId).FirstOrDefaultAsync();

            if (vote != null)
            {
                await _answerVoteRepository.DeleteAsync(vote.Id);
                _result.Status = true;
                _result.Message = "Oyunuz Geri Alındı";
            }
            else
            {
                var newVote = new AnswerVote();
                newVote.AnswerId = id;
                newVote.UserId = userId;
                newVote.IsActive = true;
                newVote.Created = DateTime.Now;
                newVote.Updated = DateTime.Now;
                await _answerVoteRepository.AddAsync(newVote);
                _result.Status = true;
                _result.Message = "Oyunuz Kaydedildi";
            }

            return Json(_result);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var answers = await _answerRepository.Where(a => a.Id > 0).OrderByDescending(a => a.Created).ToListAsync();
            var answerModels = _mapper.Map<List<AnswerModel>>(answers);

            foreach (var item in answerModels)
            {
                var question = await _questionRepository.GetByIdAsync(item.QuestionId);
                item.QuestionTitle = question?.Title;

                var user = await _userManager.FindByIdAsync(item.UserId ?? "");
                item.UserFullName = user != null ? user.FullName : "Silinmiş Üye";
            }
            return View(answerModels);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var answer = await _answerRepository.GetByIdAsync(id);
            var answerModel = _mapper.Map<AnswerModel>(answer);
            return View(answerModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(AnswerModel model)
        {
            await _answerRepository.DeleteAsync(model.Id);

            int answerCount = _answerRepository.Where(a => a.IsActive == true).Count();
            await _generalHub.Clients.All.SendAsync("onAnswerDelete", answerCount);
            _notify.Success("Cevap Silindi.");
            return RedirectToAction("Index");
        }
    }
}
