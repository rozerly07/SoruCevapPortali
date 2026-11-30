using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers;

// Kullanıcı tarafı soru-cevap işlemleri
public class QuestionController : Controller
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly IRepository<Category> _categoryRepository;
    private readonly IRepository<AnswerVote> _voteRepository;

    public QuestionController(
        IQuestionRepository questionRepository,
        IAnswerRepository answerRepository,
        IRepository<Category> categoryRepository,
        IRepository<AnswerVote> voteRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _categoryRepository = categoryRepository;
        _voteRepository = voteRepository;
    }

    // Giriş yapmış kullanıcının Id'sini cookie'deki claim'den okur.
    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    }

    // GET: /Question/Detail/5
    public IActionResult Detail(int id)
    {
        var question = _questionRepository.GetDetail(id);
        if (question == null || !question.IsActive)
        {
            return NotFound();
        }

        _questionRepository.IncreaseViewCount(id);
        question.ViewCount++; // Ekranda da güncel sayı görünsün

        var model = new QuestionDetailViewModel
        {
            Question = question,
            // Önce kabul edilen cevap, sonra en çok oy alan, sonra en eski
            Answers = question.Answers
                .OrderByDescending(a => a.IsAccepted)
                .ThenByDescending(a => a.Votes.Count)
                .ThenBy(a => a.CreatedAt)
                .ToList(),
            NewAnswer = new AnswerCreateViewModel { QuestionId = id }
        };

        if (User.Identity.IsAuthenticated)
        {
            int userId = GetCurrentUserId();
            model.CurrentUserId = userId;
            model.IsOwner = question.UserId == userId;
            model.VotedAnswerIds = question.Answers
                .Where(a => a.Votes.Any(v => v.UserId == userId))
                .Select(a => a.Id)
                .ToList();
        }

        return View(model);
    }

    // [Authorize]: giriş yapmamış kullanıcı bu sayfaya girerse Login sayfasına yönlendirilir.
    [Authorize]
    [HttpGet]
    public IActionResult Create()
    {
        var model = new QuestionCreateViewModel();
        FillCategories(model);
        return View(model);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(QuestionCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            FillCategories(model); // Dropdown listesi formdan geri gelmediği için tekrar doldurulur
            return View(model);
        }

        var question = new Question
        {
            Title = model.Title,
            Content = model.Content,
            CategoryId = model.CategoryId.Value,
            UserId = GetCurrentUserId()
        };

        _questionRepository.Add(question); // Add sonrası question.Id veritabanından dolar

        TempData["Success"] = "Sorunuz yayınlandı.";
        return RedirectToAction("Detail", new { id = question.Id });
    }

    // GET: /Question/MyQuestions  -> giriş yapan kullanıcının kendi soruları
    [Authorize]
    public IActionResult MyQuestions()
    {
        var questions = _questionRepository.GetByUser(GetCurrentUserId());
        return View(questions);
    }

    // POST: Soru detay sayfasındaki cevap formu buraya gönderilir.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddAnswer(AnswerCreateViewModel model)
    {
        var question = _questionRepository.GetById(model.QuestionId);
        if (question == null || !question.IsActive)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Cevap en az 5 karakter olmalıdır.";
            return RedirectToAction("Detail", new { id = model.QuestionId });
        }

        var answer = new Answer
        {
            Content = model.Content,
            QuestionId = model.QuestionId,
            UserId = GetCurrentUserId()
        };
        _answerRepository.Add(answer);

        TempData["Success"] = "Cevabınız eklendi.";
        return RedirectToAction("Detail", new { id = model.QuestionId });
    }

    // POST: Soru sahibi bir cevabı "en iyi cevap" olarak işaretler.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AcceptAnswer(int id)
    {
        var answer = _answerRepository.GetWithQuestion(id);
        if (answer == null)
        {
            return NotFound();
        }

        // Sadece sorunun sahibi seçebilir (sunucu tarafında da kontrol şart!).
        if (answer.Question.UserId != GetCurrentUserId())
        {
            return Forbid();
        }

        // Aynı sorudaki diğer cevapların işaretini kaldır, sadece bu cevap kabul edilsin.
        var answersOfQuestion = _answerRepository.Find(a => a.QuestionId == answer.QuestionId);
        foreach (var item in answersOfQuestion)
        {
            bool shouldBeAccepted = item.Id == id;
            if (item.IsAccepted != shouldBeAccepted)
            {
                item.IsAccepted = shouldBeAccepted;
                _answerRepository.Update(item);
            }
        }

        TempData["Success"] = "En iyi cevap seçildi.";
        return RedirectToAction("Detail", new { id = answer.QuestionId });
    }

    // ============ AJAX ============
    // POST: /Question/Vote/5
    // Sayfa yenilenmeden JavaScript ile çağrılır; HTML yerine JSON döner.
    // Oy varsa geri alır, yoksa ekler (toggle).
    // hocanın istediği rol kısmı nerde?
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Vote(int id)
    {
        var answer = _answerRepository.GetById(id);
        if (answer == null)
        {
            return Json(new { success = false, message = "Cevap bulunamadı." });
        }

        int userId = GetCurrentUserId();

        if (answer.UserId == userId)
        {
            return Json(new { success = false, message = "Kendi cevabınıza oy veremezsiniz." });
        }

        var existingVote = _voteRepository.Find(v => v.AnswerId == id && v.UserId == userId).FirstOrDefault();
        bool voted;

        if (existingVote != null)
        {
            _voteRepository.Delete(existingVote);
            voted = false;
        }
        else
        {
            _voteRepository.Add(new AnswerVote { AnswerId = id, UserId = userId });
            voted = true;
        }

        int voteCount = _voteRepository.Count(v => v.AnswerId == id);

        return Json(new { success = true, voted = voted, voteCount = voteCount });
    }

    // Kategori açılır listesini doldurur.
    private void FillCategories(QuestionCreateViewModel model)
    {
        model.Categories = _categoryRepository.Find(c => c.IsActive)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToList();
    }
}
