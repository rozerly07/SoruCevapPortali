using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;

namespace SoruCevapPortali.Areas.Admin.Controllers;

// Admin soru yönetimi. Genel sitedeki QuestionController ile adı aynı ama
// farklı namespace ve [Area("Admin")] olduğu için karışmaz: /Admin/Question/Index
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class QuestionController : Controller
{
    private readonly IQuestionRepository _questionRepository;

    public QuestionController(IQuestionRepository questionRepository)
    {
        _questionRepository = questionRepository;
    }

    public IActionResult Index(string search)
    {
        ViewBag.Search = search;
        var questions = _questionRepository.GetAllWithDetails(search);
        return View(questions);
    }

    // ============ AJAX ============
    // Soruyu yayından kaldırır / tekrar yayınlar.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleActive(int id)
    {
        var question = _questionRepository.GetById(id);
        if (question == null)
        {
            return Json(new { success = false, message = "Soru bulunamadı." });
        }

        question.IsActive = !question.IsActive;
        _questionRepository.Update(question);

        return Json(new { success = true, isActive = question.IsActive });
    }

    // Normal form ile silme (soru silinince cevapları ve oyları da veritabanında otomatik silinir - Cascade)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var question = _questionRepository.GetById(id);
        if (question != null)
        {
            _questionRepository.Delete(question);
            TempData["Success"] = "Soru ve cevapları silindi.";
        }
        return RedirectToAction("Index");
    }
}
