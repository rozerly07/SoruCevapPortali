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
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var roles = _roleManager.Roles.ToList();
            var roleModels = _mapper.Map<List<RoleModel>>(roles);
            foreach (var item in roleModels)
            {
                item.UserCount = (await _userManager.GetUsersInRoleAsync(item.Name)).Count;
            }
            return View(roleModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (await _roleManager.RoleExistsAsync(model.Name))
            {
                _notyf.Error("Bu Rol Zaten Kayıtlıdır!");
                return View(model);
            }

            await _roleManager.CreateAsync(new AppRole { Name = model.Name });
            _notyf.Success("Rol Eklendi.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var roleModel = _mapper.Map<RoleModel>(role);
            return View(roleModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id ?? "");

            if (role.Name == "Admin" || role.Name == "Uye")
            {
                _notyf.Error("Admin ve Uye rolleri silinemez!");
                return RedirectToAction("Index");
            }
            if ((await _userManager.GetUsersInRoleAsync(role.Name)).Count > 0)
            {
                _notyf.Error("Bu rolde kullanıcılar var, önce rollerini değiştirin!");
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            _notyf.Success("Rol Silindi.");
            return RedirectToAction("Index");
        }
    }
}
