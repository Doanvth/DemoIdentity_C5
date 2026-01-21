using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PolyDemo.Data;
using PolyDemo.Models;
using System.Security.Claims;

namespace PolyDemo.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAuthorizationService _authorizationService;

        public ProductController(
            ApplicationDbContext context,
            IAuthorizationService authorizationService)
        {
            _context = context;
            _authorizationService = authorizationService;
        }

        //Danh sách – ai login cũng xem
        public IActionResult Index()
        {
            return View(_context.Products.ToList());
        }

        //Create – Admin & Sales
        [Authorize(Policy = "CreateProductPolicy")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Policy = "CreateProductPolicy")]
        public IActionResult Create(Product product)
        {
            // lấy thông tin người dùng 
            product.CreatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        //Details – Admin xem tất cả, Sales chỉ xem của mình
        public async Task<IActionResult> Details(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            // Admin xem tất cả
            if ((await _authorizationService.AuthorizeAsync(
                User, null, "AdminViewProductPolicy")).Succeeded)
            {
                return View(product);
            }

            // Sales chỉ xem sản phẩm của mình
            var salesAuth = await _authorizationService.AuthorizeAsync(
                User, product, "SalesViewOwnProductPolicy");

            if (salesAuth.Succeeded)
            {
                return View(product);
            }

            return Forbid();
        }

    }
}
