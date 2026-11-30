using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Areas.Admin.Controllers;

// Kategori yönetimi: Listele, Ekle, Düzenle, Sil (CRUD)
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoryController : Controller
{
    private readonly IRepository<Category> _categoryRepository;
    private readonly IQuestionRepository _questionRepository;

    public CategoryController(IRepository<Category> categoryRepository, IQuestionRepository questionRepository)
    {
        _categoryRepository = categoryRepository;
        _questionRepository = questionRepository;
    }

    public IActionResult Index()
    {
        var categories = _categoryRepository.GetAll().OrderBy(c => c.Name).ToList();

        // Her kategoride kaç soru var? (Kategori Id -> soru sayısı)
        ViewBag.QuestionCounts = categories.ToDictionary(
            c => c.Id,
            c => _questionRepository.Count(q => q.CategoryId == c.Id));

        return View(categories);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = new Category
        {
            Name = model.Name,
            Description = model.Description,
            IsActive = model.IsActive
        };
        _categoryRepository.Add(category);

        TempData["Success"] = "Kategori eklendi.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var category = _categoryRepository.GetById(id);
        if (category == null)
        {
            return NotFound();
        }

        // Model -> ViewModel
        var model = new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = _categoryRepository.GetById(model.Id);
        if (category == null)
        {
            return NotFound();
        }

        category.Name = model.Name;
        category.Description = model.Description;
        category.IsActive = model.IsActive;
        _categoryRepository.Update(category);

        TempData["Success"] = "Kategori güncellendi.";
        return RedirectToAction("Index");
    }

    // ============ AJAX ============
    // Sayfa yenilenmeden silme. JSON döner, JavaScript tablodaki satırı kaldırır.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var category = _categoryRepository.GetById(id);
        if (category == null)
        {
            return Json(new { success = false, message = "Kategori bulunamadı." });
        }

        if (_questionRepository.Count(q => q.CategoryId == id) > 0)
        {
            return Json(new { success = false, message = "Bu kategoride sorular var. Önce soruları silin veya kategoriyi pasif yapın." });
        }

        _categoryRepository.Delete(category);
        return Json(new { success = true, message = "Kategori silindi." });
    }
}
