using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.Repositories;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers;

// Üyelik işlemleri: Kayıt, Giriş, Çıkış
public class AccountController : Controller
{
    private readonly IRepository<User> _userRepository;

    // PasswordHasher: şifreyi güvenli şekilde hash'ler ve doğrular (ASP.NET Core'un içinde hazır gelir).
    private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

    // Dependency Injection: Program.cs'te kaydettiğimiz repository buraya otomatik gelir.
    public AccountController(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    // GET: /Account/Login  -> boş formu göster
    [HttpGet]
    public IActionResult Login(string returnUrl = null)
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    // POST: /Account/Login  -> form gönderildiğinde
    [HttpPost]
    [ValidateAntiForgeryToken] // Sahte (başka siteden gelen) form gönderimlerini engeller
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        // [Required] gibi kurallardan biri sağlanmadıysa formu hatalarla geri göster.
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = _userRepository.Find(u => u.UserName == model.UserName).FirstOrDefault();

        // Kullanıcı yoksa veya şifre hash'i uyuşmuyorsa
        if (user == null ||
            _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError("", "Hesabınız yönetici tarafından pasif duruma getirilmiştir.");
            return View(model);
        }

        // Claim: kullanıcı hakkında cookie'ye yazılan bilgi parçası (Id, ad, rol...).
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim("FullName", user.FullName),
            new Claim(ClaimTypes.Role, user.Role) // [Authorize(Roles = "Admin")] bunu kontrol eder
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        // Cookie'yi oluşturup tarayıcıya gönderen satır:
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = model.RememberMe });

        // Güvenlik: sadece kendi sitemizdeki bir adrese yönlendir (Url.IsLocalUrl).
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        if (user.Role == "Admin")
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (_userRepository.Count(u => u.UserName == model.UserName) > 0)
        {
            ModelState.AddModelError(nameof(model.UserName), "Bu kullanıcı adı zaten alınmış.");
            return View(model);
        }

        if (_userRepository.Count(u => u.Email == model.Email) > 0)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi zaten kayıtlı.");
            return View(model);
        }

        // ViewModel -> Model dönüşümü
        var user = new User
        {
            FullName = model.FullName,
            UserName = model.UserName,
            Email = model.Email,
            Role = "User" // Kayıt olan herkes normal kullanıcıdır; Admin'i sadece admin atayabilir.
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        _userRepository.Add(user);

        // TempData: bir sonraki sayfaya (yönlendirmeden sonra) tek seferlik mesaj taşır.
        TempData["Success"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
        return RedirectToAction("Login");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); // Cookie silinir
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
