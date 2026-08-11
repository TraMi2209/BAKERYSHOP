using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly BakeryShopContext _context;

        public HomeController(BakeryShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            // 1. TỔNG DOANH THU THÁNG HIỆN TẠI
            ViewBag.TongDoanhThu = await _context.HoaDons
                .Where(h => h.DaThanhToan == true && h.NgayLapHd.HasValue && h.NgayLapHd.Value.Month == currentMonth && h.NgayLapHd.Value.Year == currentYear)
                .SumAsync(h => h.TongTien) ?? 0;

            // 2. ĐƠN CHỜ XỬ LÝ
            ViewBag.DonMoi = await _context.HoaDons.CountAsync(h => h.TinhTrang == "Chờ xác nhận");

            // 3. TỔNG SẢN PHẨM ĐANG BÁN
            ViewBag.SoSanPham = await _context.SanPhams.CountAsync(s => s.TinhTrang == true);

            // 4. KHÁCH HÀNG
            ViewBag.SoKhachHang = await _context.NguoiDungs.CountAsync();

            // 5. DATA BIỂU ĐỒ: DOANH THU 12 THÁNG
            var revenueByMonth = new List<decimal>();
            for (int i = 1; i <= 12; i++)
            {
                var rev = await _context.HoaDons
                    .Where(h => h.DaThanhToan == true && h.NgayLapHd.HasValue && h.NgayLapHd.Value.Month == i && h.NgayLapHd.Value.Year == currentYear)
                    .SumAsync(h => h.TongTien) ?? 0;
                revenueByMonth.Add(rev);
            }
            ViewBag.RevenueByMonth = revenueByMonth;

            // 6. DATA BIỂU ĐỒ: TOP 5 BÁNH BÁN CHẠY NHẤT
            var topProducts = await _context.ChiTietHds
                .Include(c => c.IdSpNavigation)
                .Include(c => c.IdHdNavigation)
                .Where(c => c.IdHdNavigation.DaThanhToan == true)
                .GroupBy(c => new { c.IdSp, c.IdSpNavigation.TenSp })
                .Select(g => new {
                    TenSp = g.Key.TenSp,
                    SoLuongBan = g.Sum(c => c.SoLuong)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToListAsync();

            ViewBag.TopProductNames = topProducts.Select(p => p.TenSp).ToList();
            ViewBag.TopProductQuantities = topProducts.Select(p => p.SoLuongBan).ToList();

            // 7. DOANH THU TỪNG NGÀY TRONG THÁNG HIỆN TẠI (biểu đồ Line)
            var daysInMonth = DateTime.DaysInMonth(currentYear, currentMonth);
            var revenueByDay = new List<decimal>();
            for (int d = 1; d <= daysInMonth; d++)
            {
                var rev = await _context.HoaDons
                    .Where(h => h.DaThanhToan == true && h.NgayLapHd.HasValue
                        && h.NgayLapHd.Value.Day == d
                        && h.NgayLapHd.Value.Month == currentMonth
                        && h.NgayLapHd.Value.Year == currentYear)
                    .SumAsync(h => h.TongTien) ?? 0;
                revenueByDay.Add(rev);
            }
            ViewBag.RevenueByDay = revenueByDay;
            ViewBag.DaysInMonth = daysInMonth;

            // 8. PHÂN PHỐI TRẠNG THÁI ĐƠN HÀNG
            ViewBag.DonChoXacNhan = await _context.HoaDons.CountAsync(h => h.TinhTrang == "Chờ xác nhận");
            ViewBag.DonDaXacNhan = await _context.HoaDons.CountAsync(h => h.TinhTrang == "Đã xác nhận");
            ViewBag.DonDangGiao  = await _context.HoaDons.CountAsync(h => h.TinhTrang == "Đang giao hàng");
            ViewBag.DonThanhCong = await _context.HoaDons.CountAsync(h => h.TinhTrang == "Đã giao thành công");
            ViewBag.DonDaHuy    = await _context.HoaDons.CountAsync(h => h.TinhTrang == "Đã hủy");

            // 9. SO SÁNH DOANH THU: THÁNG NÀY vs THÁNG TRƯỚC
            int prevMonth = currentMonth == 1 ? 12 : currentMonth - 1;
            int prevYear  = currentMonth == 1 ? currentYear - 1 : currentYear;
            ViewBag.DoanhThuThangTruoc = await _context.HoaDons
                .Where(h => h.DaThanhToan == true && h.NgayLapHd.HasValue
                    && h.NgayLapHd.Value.Month == prevMonth
                    && h.NgayLapHd.Value.Year == prevYear)
                .SumAsync(h => h.TongTien) ?? 0;

            return View();
        }
    }
}