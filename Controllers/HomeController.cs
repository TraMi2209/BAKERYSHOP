using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebBanDoNgotV3.Models;
using Microsoft.Extensions.Caching.Memory;

namespace WebBanDoNgotV3.Controllers
{
    public class HomeController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly IMemoryCache _cache;

        public HomeController(BakeryShopContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IActionResult> Index()
        {
            // Tối ưu hóa Database: Sử dụng Bộ nhớ đệm (Cache) trong 15 phút
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(15));
            
            // 1. Caching Sản phẩm "Best Seller" / Mới nhất
            if (!_cache.TryGetValue("HomeBestSellers", out List<SanPham>? sanPhams))
            {
                sanPhams = await _context.SanPhams.AsNoTracking()
                    .Include(s => s.IdLoaiSpNavigation)
                    .Include(s => s.IdKmNavigation)
                    .Where(s => s.TinhTrang == true)
                    .OrderByDescending(s => s.NgayTao)
                    .Take(8)
                    .ToListAsync();

                _cache.Set("HomeBestSellers", sanPhams, cacheOptions);
            }

            // 2. Caching Thương hiệu
            if (!_cache.TryGetValue("ActiveBrands", out List<ThuongHieu>? thuongHieus))
            {
                thuongHieus = await _context.ThuongHieus.AsNoTracking()
                    .Where(t => t.TinhTrang == true)
                    .ToListAsync();

                _cache.Set("ActiveBrands", thuongHieus, cacheOptions);
            }

            ViewBag.Brands = thuongHieus;

            return View(sanPhams);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            if (statusCode.HasValue)
            {
                if (statusCode.Value == 404)
                {
                    ViewBag.ErrorMessage = "Trang bạn đang tìm kiếm không tồn tại hoặc đã bị gỡ bỏ.";
                    ViewBag.ErrorCode = "LỖI 404";
                }
                else if (statusCode.Value == 500)
                {
                    ViewBag.ErrorMessage = "Đã xảy ra lỗi hệ thống cục bộ. Chúng tôi đang xử lý!";
                    ViewBag.ErrorCode = "LỖI 500";
                }
                else
                {
                    ViewBag.ErrorMessage = $"Lỗi Không xác định - {statusCode.Value}";
                    ViewBag.ErrorCode = $"LỖI {statusCode.Value}";
                }
            }
            else
            {
                ViewBag.ErrorMessage = "Đã xảy ra lỗi không xác định trên hệ thống.";
                ViewBag.ErrorCode = "LỖI HỆ THỐNG";
            }

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
