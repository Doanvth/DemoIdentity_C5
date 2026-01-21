using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PolyDemo.Models.ViewModels;
using PolyDemo.Models;

namespace PolyDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleController(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        // DANH SÁCH ROLE
        public IActionResult Index()
        {
            var roles = _roleManager.Roles
                .Select(r => new RoleVM
                {
                    Id = r.Id,
                    Name = r.Name
                }).ToList();

            return View(roles);
        }

        // FORM TẠO ROLE
        public IActionResult Create()
        {
            return View();
        }

        // TẠO ROLE
        [HttpPost]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError("", "Tên role không được để trống");
                return View();
            }

            if (await _roleManager.RoleExistsAsync(name))
            {
                ModelState.AddModelError("", "Role đã tồn tại");
                return View();
            }

            await _roleManager.CreateAsync(new IdentityRole(name));
            return RedirectToAction("Index");
        }

        // FORM SỬA ROLE
        public async Task<IActionResult> Edit(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            return View(new RoleVM
            {
                Id = role.Id,
                Name = role.Name
            });
        }

        // 📌 SỬA ROLE
        [HttpPost]
        public async Task<IActionResult> Edit(RoleVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null) return NotFound();

            role.Name = model.Name;
            await _roleManager.UpdateAsync(role);

            return RedirectToAction("Index");
        }

        // 📌 XÓA ROLE (AN TOÀN)
        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return NotFound();

            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
            if (usersInRole.Any())
            {
                TempData["Error"] = "Không thể xóa role đang được gán cho user";
                return RedirectToAction("Index");
            }

            await _roleManager.DeleteAsync(role);
            return RedirectToAction("Index");
        }
    }
}
