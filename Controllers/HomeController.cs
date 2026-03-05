using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    public class HomeController : Controller
    {
        private readonly BakeryShopContext _context;

        public HomeController(BakeryShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // 1. Lấy sản phẩm hiển thị ở mục "Best Seller" (hoặc mới nhất)
            var sanPhams = await _context.SanPhams
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdKmNavigation)
                .Where(s => s.TinhTrang == true)
                .OrderByDescending(s => s.NgayTao) // Ưu tiên sản phẩm mới
                .Take(8) // Lấy 8 sản phẩm
                .ToListAsync();

            // 2. Lấy danh sách Thương hiệu (MỚI THÊM)
            // Chỉ lấy các thương hiệu đang hoạt động (TinhTrang == true)
            var thuongHieus = await _context.ThuongHieus
                .Where(t => t.TinhTrang == true)
                .ToListAsync();

            ViewBag.Brands = thuongHieus; // Gửi qua View bằng ViewBag

            return View(sanPhams);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
