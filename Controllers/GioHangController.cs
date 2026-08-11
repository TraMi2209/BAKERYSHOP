using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    public class GioHangController : Controller
    {
        private readonly BakeryShopContext _context;

        public GioHangController(BakeryShopContext context)
        {
            _context = context;
        }

        private int? GetCurrentUserId()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (int.TryParse(userIdStr, out int userId)) return userId;
            return null;
        }

        // ==========================================
        // 1. XEM GIỎ HÀNG
        // ==========================================
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var gioHang = await _context.GioHangs.AsNoTracking()
                .Include(g => g.IdSpNavigation)
                .ThenInclude(sp => sp.IdKmNavigation)
                .Where(g => g.IdUser == userId)
                .OrderByDescending(g => g.NgayThem)
                .ToListAsync();

            return View(gioHang);
        }

        // ==========================================
        // 2. THÊM VÀO GIỎ HÀNG (AJAX)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddToCart(int idSp, int soLuong = 1)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Json(new { success = false, message = "Vui lòng đăng nhập để mua hàng!" });

            if (soLuong <= 0) return Json(new { success = false, message = "Số lượng không hợp lệ!" });

            var sp = await _context.SanPhams.FirstOrDefaultAsync(s => s.IdSp == idSp);
            if (sp == null) return Json(new { success = false, message = "Sản phẩm không tồn tại!" });

            var cartItem = await _context.GioHangs.FirstOrDefaultAsync(g => g.IdUser == userId && g.IdSp == idSp);

            int currentCartQty = cartItem != null ? (cartItem.SoLuong ?? 0) : 0;
            if (currentCartQty + soLuong > (sp.SoLuongTon ?? 0))
            {
                return Json(new { success = false, message = $"Sản phẩm bổ sung vượt quá chỉ còn {sp.SoLuongTon} sản phẩm trong kho!" });
            }

            if (cartItem != null) cartItem.SoLuong += soLuong;
            else
            {
                cartItem = new GioHang { IdUser = userId.Value, IdSp = idSp, SoLuong = soLuong, NgayThem = DateTime.Now };
                _context.GioHangs.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            var totalCount = await _context.GioHangs.Where(g => g.IdUser == userId).SumAsync(g => g.SoLuong);
            return Json(new { success = true, count = totalCount });
        }

        // ==========================================
        // 3. CẬP NHẬT & 4. XÓA SẢN PHẨM KHỎI GIỎ
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> UpdateCart(int idGh, int soLuong)
        {
            var item = await _context.GioHangs
                .Include(g => g.IdSpNavigation)
                .FirstOrDefaultAsync(g => g.IdGh == idGh);

            if (item != null)
            {
                if (soLuong > 0)
                {
                    if (soLuong > (item.IdSpNavigation?.SoLuongTon ?? 0))
                    {
                        TempData["Error"] = $"Sản phẩm chỉ còn {item.IdSpNavigation?.SoLuongTon} trong kho!";
                        return RedirectToAction("Index");
                    }
                    item.SoLuong = soLuong;
                }
                else _context.GioHangs.Remove(item);
                
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int idGh)
        {
            var item = await _context.GioHangs.FindAsync(idGh);
            if (item != null)
            {
                _context.GioHangs.Remove(item);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // 5. TRANG THANH TOÁN (GET) & XỬ LÝ ĐẶT HÀNG (POST)
        // ==========================================
        // Đã được chuyển sang kiến trúc Razor Pages tại WebBanDoNgotV3/Pages/Checkout/Index.cshtml
        
        [HttpPost]
        public async Task<IActionResult> CheckPromoCode(string code)
        {
            var km = await _context.KhuyenMais.AsNoTracking().FirstOrDefaultAsync(k => k.MaKm == code);
            if (km == null) return Json(new { success = false, message = "Mã khuyến mãi không tồn tại!" });
            if (km.NgayKetThuc.HasValue && km.NgayKetThuc.Value < DateTime.Now) return Json(new { success = false, message = "Mã khuyến mãi đã hết hạn!" });

            return Json(new { success = true, loaiKm = km.LoaiKm, giaTri = km.GiaTri });
        }

        // ==========================================
        // 7. TRANG ĐẶT HÀNG THÀNH CÔNG
        // ==========================================
        [Authorize]
        public async Task<IActionResult> Success(int id)
        {
            var userId = GetCurrentUserId();
            var hoadon = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdHd == id && h.IdUser == userId);

            if (hoadon == null) return NotFound("Không tìm thấy đơn hàng hoặc bạn không có quyền truy cập.");

            return View(hoadon);
        }

        [HttpGet]
        public async Task<IActionResult> CheckPaymentStatus(int id)
        {
            var userId = GetCurrentUserId();
            var hoadon = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdHd == id && h.IdUser == userId);

            if (hoadon == null) return Json(new { success = false });

            return Json(new { success = true, isPaid = hoadon.DaThanhToan == true });
        }
    }
}