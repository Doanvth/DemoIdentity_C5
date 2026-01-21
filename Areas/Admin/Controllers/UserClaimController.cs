using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PolyDemo.Models;
using PolyDemo.Models.ViewModels;
using System.Security.Claims;

namespace PolyDemo.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserClaimController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserClaimController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // Danh sách user + claim
        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            var result = new List<UserClaimVM>();

            foreach (var user in users)
            {
                var claims = await _userManager.GetClaimsAsync(user);
                result.Add(new UserClaimVM
                {
                    UserId = user.Id,
                    Email = user.Email,
                    Claims = claims.Select(c => c.Type).ToList()
                });
            }

            return View(result);
        }

        //Form thêm claim
        public IActionResult Create(string userId)
        {
            ViewBag.UserId = userId;
            return View();
        }

        // Add claim
        [HttpPost]
        public async Task<IActionResult> Create(string userId, string claimType)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var claims = await _userManager.GetClaimsAsync(user);

            if (!claims.Any(c => c.Type == claimType))
            {
                await _userManager.AddClaimAsync(user, new Claim(claimType, "true"));
            }

            return RedirectToAction(nameof(Index));
        }

        // Remove claim
        public async Task<IActionResult> Delete(string userId, string claimType)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var claim = (await _userManager.GetClaimsAsync(user))
                        .FirstOrDefault(c => c.Type == claimType);

            if (claim != null)
            {
                await _userManager.RemoveClaimAsync(user, claim);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
