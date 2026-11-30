using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;

namespace SoruCevapPortali.Areas.Admin.Controllers;

// Kullanıcı yönetimi: listeleme, aktif/pasif yapma, rol değiştirme
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly IRepository<User> _userRepository;

    public UserController(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
    }

    public IActionResult Index()
    {
        ViewBag.CurrentUserId = GetCurrentUserId();
        var users = _userRepository.GetAll().OrderBy(u => u.CreatedAt).ToList();
        return View(users);
    }

    // ============ AJAX ============
    // Kullanıcıyı pasif yapar (giriş yapamaz) veya tekrar aktif eder.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleActive(int id)
    {
        if (id == GetCurrentUserId())
        {
            return Json(new { success = false, message = "Kendi hesabınızı pasif yapamazsınız." });
        }

        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return Json(new { success = false, message = "Kullanıcı bulunamadı." });
        }

        user.IsActive = !user.IsActive;
        _userRepository.Update(user);

        return Json(new { success = true, isActive = user.IsActive });
    }

    // Normal form: kullanıcının rolünü Admin <-> User yapar.
    // Not: Rol bilgisi cookie'de tutulduğu için değişiklik, kullanıcı tekrar giriş yapınca geçerli olur.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangeRole(int id, string role)
    {
        if (role != "Admin" && role != "User")
        {
            return BadRequest();
        }

        if (id == GetCurrentUserId())
        {
            TempData["Error"] = "Kendi rolünüzü değiştiremezsiniz.";
            return RedirectToAction("Index");
        }

        var user = _userRepository.GetById(id);
        if (user != null)
        {
            user.Role = role;
            _userRepository.Update(user);
            TempData["Success"] = $"{user.UserName} kullanıcısının rolü '{role}' olarak değiştirildi.";
        }

        return RedirectToAction("Index");
    }
}
