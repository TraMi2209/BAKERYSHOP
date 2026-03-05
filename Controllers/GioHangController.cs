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

            bool spExists = await _context.SanPhams.AnyAsync(s => s.IdSp == idSp);
            if (!spExists) return Json(new { success = false, message = "Sản phẩm không tồn tại!" });

            var cartItem = await _context.GioHangs.FirstOrDefaultAsync(g => g.IdUser == userId && g.IdSp == idSp);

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
            var item = await _context.GioHangs.FindAsync(idGh);
            if (item != null)
            {
                if (soLuong > 0) item.SoLuong = soLuong;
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
        // 5. TRANG THANH TOÁN (GET)
        // ==========================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var gioHang = await _context.GioHangs.AsNoTracking()
                .Include(g => g.IdSpNavigation)
                .ThenInclude(sp => sp.IdKmNavigation)
                .Where(g => g.IdUser == userId)
                .ToListAsync();

            if (!gioHang.Any()) return RedirectToAction("Index");

            ViewBag.User = await _context.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(u => u.IdUser == userId);
            return View(gioHang);
        }

        [HttpPost]
        public async Task<IActionResult> CheckPromoCode(string code)
        {
            var km = await _context.KhuyenMais.AsNoTracking().FirstOrDefaultAsync(k => k.MaKm == code);
            if (km == null) return Json(new { success = false, message = "Mã khuyến mãi không tồn tại!" });
            if (km.NgayKetThuc.HasValue && km.NgayKetThuc.Value < DateTime.Now) return Json(new { success = false, message = "Mã khuyến mãi đã hết hạn!" });

            return Json(new { success = true, loaiKm = km.LoaiKm, giaTri = km.GiaTri });
        }

        // ==========================================
        // 6. XỬ LÝ ĐẶT HÀNG (POST)
        // ==========================================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string HoTenNguoiNhan, string SdtnguoiNhan, string DiaChiNhan, string PhuongThucTt, string GhiChu, string? MaKhuyenMai)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var gioHang = await _context.GioHangs
                .Include(g => g.IdSpNavigation)
                .ThenInclude(sp => sp.IdKmNavigation)
                .Where(g => g.IdUser == userId)
                .ToListAsync();

            if (!gioHang.Any()) return RedirectToAction("Index");

            decimal tongTien = 0;
            var listChiTiet = new List<ChiTietHd>();

            foreach (var item in gioHang)
            {
                if (item.IdSpNavigation != null)
                {
                    decimal giaGoc = item.IdSpNavigation.GiaBan ?? 0;
                    var kmSp = item.IdSpNavigation.IdKmNavigation;
                    decimal giaBan = giaGoc;

                    if (kmSp != null && kmSp.GiaTri > 0)
                    {
                        if (kmSp.LoaiKm == true) { giaBan = giaGoc - (decimal)kmSp.GiaTri; }
                        else { giaBan = giaGoc * (100 - (decimal)kmSp.GiaTri) / 100; }
                    }
                    if (giaBan < 0) giaBan = 0;

                    tongTien += giaBan * (item.SoLuong ?? 0);

                    listChiTiet.Add(new ChiTietHd
                    {
                        IdSp = item.IdSpNavigation.IdSp,
                        SoLuong = item.SoLuong,
                        GiaBan = giaBan,
                        GhiChu = GhiChu
                    });
                }
            }

            int? idKmDonHang = null;
            if (!string.IsNullOrEmpty(MaKhuyenMai))
            {
                var promo = await _context.KhuyenMais.FirstOrDefaultAsync(k => k.MaKm == MaKhuyenMai);
                if (promo != null && (!promo.NgayKetThuc.HasValue || promo.NgayKetThuc.Value >= DateTime.Now))
                {
                    idKmDonHang = promo.IdKm;

                    if (promo.LoaiKm == true) tongTien -= (decimal)(promo.GiaTri ?? 0);
                    else tongTien -= tongTien * (decimal)(promo.GiaTri ?? 0) / 100;

                    if (tongTien < 0) tongTien = 0;
                    GhiChu = $"[Áp dụng mã KM: {MaKhuyenMai}] " + (GhiChu ?? "");
                }
            }

            // Dùng Transaction để đảm bảo tính toàn vẹn (Hóa đơn - Chi tiết - Giỏ hàng)
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var hoadon = new HoaDon
                {
                    IdUser = userId.Value,
                    IdKm = idKmDonHang,
                    NgayLapHd = DateTime.Now,
                    HoTenNguoiNhan = HoTenNguoiNhan,
                    SdtnguoiNhan = SdtnguoiNhan,
                    DiaChiNhan = DiaChiNhan,
                    PhuongThucTt = PhuongThucTt,
                    TongTien = tongTien,
                    TinhTrang = "Chờ xác nhận",
                    DaThanhToan = false
                };

                _context.HoaDons.Add(hoadon);
                await _context.SaveChangesAsync();

                foreach (var cthd in listChiTiet)
                {
                    cthd.IdHd = hoadon.IdHd;
                    _context.ChiTietHds.Add(cthd);
                }

                _context.GioHangs.RemoveRange(gioHang);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return RedirectToAction("Success", new { id = hoadon.IdHd });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return RedirectToAction("Checkout");
            }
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
    }
}