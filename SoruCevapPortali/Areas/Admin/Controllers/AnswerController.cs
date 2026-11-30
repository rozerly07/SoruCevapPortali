using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Repositories;

namespace SoruCevapPortali.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AnswerController : Controller
{
    private readonly IAnswerRepository _answerRepository;

    public AnswerController(IAnswerRepository answerRepository)
    {
        _answerRepository = answerRepository;
    }

    public IActionResult Index()
    {
        return View(_answerRepository.GetAllWithDetails());
    }

    // ============ AJAX ============
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var answer = _answerRepository.GetById(id);
        if (answer == null)
        {
            return Json(new { success = false, message = "Cevap bulunamadı." });
        }

        _answerRepository.Delete(answer);
        return Json(new { success = true });
    }
}
