using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortali.Models;
using SoruCevapPortali.ViewModels;

namespace SoruCevapPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IMapper mapper, INotyfService notyf)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            var userModels = _mapper.Map<List<UserModel>>(users);

            foreach (var item in userModels)
            {
                var user = await _userManager.FindByIdAsync(item.Id);
                var roles = await _userManager.GetRolesAsync(user);
                item.Role = roles.FirstOrDefault();
            }
            return View(userModels);
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            userModel.Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            ViewBag.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Contains("Admin") && model.Role != "Admin")
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var item in result.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.Role) && !currentRoles.Contains(model.Role))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            _notyf.Success("Kullanıcı Güncellendi. (Rol değişikliği kullanıcı yeniden giriş yapınca geçerli olur)");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user.Id == _userManager.GetUserId(User))
            {
                _notyf.Error("Kendi hesabınızı silemezsiniz!");
                return RedirectToAction("Index");
            }
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return RedirectToAction("Index");
                }
            }

            await _userManager.DeleteAsync(user);
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }
    }
}
