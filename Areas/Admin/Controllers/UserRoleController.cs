using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PolyDemo.Models;
using PolyDemo.Models.ViewModels;

namespace PolyDemo.Areas.Admin.Controllers
{
        [Area("Admin")]
        [Authorize(Roles = "Admin")]
        public class UserRoleController : Controller
        {
            private readonly UserManager<ApplicationUser> _userManager;
            private readonly RoleManager<IdentityRole> _roleManager;

            public UserRoleController(
                UserManager<ApplicationUser> userManager,
                RoleManager<IdentityRole> roleManager)
            {
                _userManager = userManager;
                _roleManager = roleManager;
            }

            //Hiển thị danh sách user + role
            public async Task<IActionResult> Index()
            {
                var users = _userManager.Users.ToList();
                var model = new List<UserRoleVM>();

                foreach (var user in users)
                {
                    model.Add(new UserRoleVM
                    {
                        UserId = user.Id,
                        Email = user.Email,
                        Roles = await _userManager.GetRolesAsync(user)
                    });
                }

                return View(model);
            }

            //Trang chỉnh sửa role
            public async Task<IActionResult> Edit(string userId)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return NotFound();

                ViewBag.AllRoles = _roleManager.Roles.ToList();
                ViewBag.UserRoles = await _userManager.GetRolesAsync(user);

                return View(user);
            }

            //Gán / xóa role
            [HttpPost]
            public async Task<IActionResult> UpdateRole(string userId, string roleName, bool isSelected)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return NotFound();

                if (isSelected)
                {
                    if (!await _userManager.IsInRoleAsync(user, roleName))
                        await _userManager.AddToRoleAsync(user, roleName);
                }
                else
                {
                    if (await _userManager.IsInRoleAsync(user, roleName))
                        await _userManager.RemoveFromRoleAsync(user, roleName);
                }

                TempData["Success"] = "Cập nhật vai trò thành công!";
                return RedirectToAction(nameof(Index));
            }
        
    }
}
