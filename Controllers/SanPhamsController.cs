using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    public class SanPhamsController : Controller
    {
        private readonly BakeryShopContext _context;

        public SanPhamsController(BakeryShopContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. TRANG DANH SÁCH SẢN PHẨM (THỰC ĐƠN)
        // ==========================================
        public async Task<IActionResult> Index(string searchString, int? idLoai, int? idTh, string priceRange, string sortOrder, int page = 1)
        {
            int pageSize = 9;

            var query = _context.SanPhams.AsNoTracking()
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdKmNavigation)
                .Include(s => s.IdThNavigation)
                .Where(s => s.TinhTrang == true);

            if (!string.IsNullOrEmpty(searchString)) query = query.Where(s => s.TenSp.Contains(searchString));

            if (idLoai.HasValue)
            {
                query = query.Where(s => s.IdLoaiSp == idLoai);
                ViewBag.CurrentCategory = (await _context.LoaiSps.AsNoTracking().FirstOrDefaultAsync(l => l.IdLoaiSp == idLoai))?.TenLoai;
            }
            else if (idTh.HasValue)
            {
                query = query.Where(s => s.IdTh == idTh);
                ViewBag.CurrentCategory = "Thương hiệu: " + (await _context.ThuongHieus.AsNoTracking().FirstOrDefaultAsync(t => t.IdTh == idTh))?.TenTh;
            }
            else ViewBag.CurrentCategory = "Tất cả bánh";

            if (!string.IsNullOrEmpty(priceRange))
            {
                if (priceRange == "duoi100") query = query.Where(s => s.GiaBan < 100000);
                else if (priceRange == "100-300") query = query.Where(s => s.GiaBan >= 100000 && s.GiaBan <= 300000);
                else if (priceRange == "tren300") query = query.Where(s => s.GiaBan > 300000);
            }

            switch (sortOrder)
            {
                case "gia_tang": query = query.OrderBy(s => s.GiaBan); break;
                case "gia_giam": query = query.OrderByDescending(s => s.GiaBan); break;
                default: query = query.OrderByDescending(s => s.NgayTao); break;
            }

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            if (page > totalPages && totalPages > 0) page = totalPages;

            var sanPhams = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.Categories = await _context.LoaiSps.AsNoTracking().Where(l => l.TinhTrang == true).ToListAsync();
            ViewBag.Brands = await _context.ThuongHieus.AsNoTracking().Where(t => t.TinhTrang == true).ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.IdLoai = idLoai;
            ViewBag.IdTh = idTh;
            ViewBag.PriceRange = priceRange;
            ViewBag.SortOrder = sortOrder;

            return View(sanPhams);
        }

        // ==========================================
        // 2. TRANG CHI TIẾT SẢN PHẨM & XEM ĐÁNH GIÁ
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.AsNoTracking()
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdKmNavigation)
                .Include(s => s.IdThNavigation)
                .Include(s => s.IdNccNavigation)
                .Include(s => s.ThuVienAnhs)
                .Include(s => s.DanhGia.OrderByDescending(dg => dg.NgayDanhGia))
                    .ThenInclude(dg => dg.IdUserNavigation)
                .FirstOrDefaultAsync(m => m.IdSp == id);

            if (sanPham == null) return NotFound();

            var reviews = sanPham.DanhGia.ToList();
            ViewBag.Reviews = reviews;
            ViewBag.AvgRating = reviews.Any() ? reviews.Average(r => r.SoSao) : 0;
            ViewBag.TotalReviews = reviews.Count;

            ViewBag.RelatedProducts = await _context.SanPhams.AsNoTracking()
                .Include(s => s.IdKmNavigation)
                .Where(s => s.IdLoaiSp == sanPham.IdLoaiSp && s.IdSp != id && s.TinhTrang == true)
                .Take(4)
                .ToListAsync();

            return View(sanPham);
        }
    }
}