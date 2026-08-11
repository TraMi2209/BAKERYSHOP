using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using WebBanDoNgotV3.Services.Patterns.Observer;
using WebBanDoNgotV3.Services.Patterns.Singleton;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HoaDonsController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly OrderSubject _orderSubject;

        public HoaDonsController(BakeryShopContext context, OrderSubject orderSubject)
        {
            _context = context;
            _orderSubject = orderSubject;
        }

        // 1. Danh sách đơn hàng
        public async Task<IActionResult> Index()
        {
            var orders = await _context.HoaDons
                .Include(h => h.IdUserNavigation)
                .OrderByDescending(h => h.NgayLapHd)
                .ToListAsync();
            return View(orders);
        }

        // 2. Chi tiết đơn hàng
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var hoadon = await _context.HoaDons
                .Include(h => h.IdUserNavigation)
                .Include(h => h.ChiTietHds)
                    .ThenInclude(c => c.IdSpNavigation)
                .FirstOrDefaultAsync(m => m.IdHd == id);

            if (hoadon == null) return NotFound();

            return View(hoadon);
        }

        // 3. Cập nhật trạng thái đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int IdHd, string TinhTrang, bool DaThanhToan)
        {
            var hoadon = await _context.HoaDons.FindAsync(IdHd);
            if (hoadon == null) return NotFound();

            // 1. Không cho phép sửa nếu đã hoàn tất hoặc đã hủy
            if (hoadon.TinhTrang == "Đã giao thành công" || hoadon.TinhTrang == "Đã hủy")
            {
                TempData["Error"] = $"Đơn hàng {hoadon.TinhTrang.ToLower()}, không thể thay đổi trạng thái!";
                return RedirectToAction(nameof(Details), new { id = IdHd });
            }

            // 2. VNPay chưa thanh toán → kiểm tra nếu Admin không chọn xác nhận thanh toán thủ công
            bool isVnPay = hoadon.PhuongThucTt == "Chuyển khoản";
            if (isVnPay && hoadon.DaThanhToan == false && DaThanhToan == false)
            {
                // Chỉ cho phép giữ nguyên trạng thái chờ hoặc hủy đơn
                if (TinhTrang != "Chờ xác nhận" && TinhTrang != "Chờ xử lý" && TinhTrang != "Chờ xác nhận (Chờ chuyển khoản)" && TinhTrang != "Đã hủy")
                {
                    TempData["Error"] = "⚠️ Đơn hàng VNPay chưa được xác nhận thanh toán! Vui lòng chọn 'Đã thanh toán' hoặc đợi hệ thống VNPay xác nhận trước khi xử lý đơn hàng.";
                    return RedirectToAction(nameof(Details), new { id = IdHd });
                }
            }

            // 3. Kiểm tra tiến trình hợp lệ (Hỗ trợ đầy đủ các trạng thái ban đầu của hệ thống)
            var validNextStatus = new List<string>();
            if (hoadon.TinhTrang == "Chờ xác nhận" || hoadon.TinhTrang == "Chờ xử lý" || hoadon.TinhTrang == "Chờ xác nhận (Chờ chuyển khoản)")
                validNextStatus.AddRange(new[] { "Chờ xử lý", "Chờ xác nhận", "Chờ xác nhận (Chờ chuyển khoản)", "Đã xác nhận", "Đã hủy" });
            else if (hoadon.TinhTrang == "Đã xác nhận")
                validNextStatus.AddRange(new[] { "Đã xác nhận", "Đang giao hàng", "Đã hủy" });
            else if (hoadon.TinhTrang == "Đang giao hàng")
                validNextStatus.AddRange(new[] { "Đang giao hàng", "Đã giao thành công", "Đã hủy" });
            else
                validNextStatus.AddRange(new[] { "Chờ xử lý", "Chờ xác nhận", "Chờ xác nhận (Chờ chuyển khoản)", "Đã xác nhận", "Đang giao hàng", "Đã giao thành công", "Đã hủy" });

            if (!validNextStatus.Contains(TinhTrang))
            {
                TempData["Error"] = $"Luân chuyển trạng thái từ '{hoadon.TinhTrang}' sang '{TinhTrang}' là không hợp lệ!";
                return RedirectToAction(nameof(Details), new { id = IdHd });
            }

            // 4. Cập nhật tình trạng thanh toán (Cho phép Admin chỉnh sửa tình trạng thanh toán)
            if (TinhTrang == "Đã giao thành công")
            {
                hoadon.DaThanhToan = true;
            }
            else
            {
                hoadon.DaThanhToan = DaThanhToan;
            }

            hoadon.TinhTrang = TinhTrang;
            _context.Update(hoadon);
            
            // ✅ Observer Pattern: Thông báo cho tất cả observer đã đăng ký
            // (thay thế code tạo ThongBao thủ công trước đây)
            _orderSubject.Notify(hoadon.IdHd, TinhTrang, hoadon.IdUser);

            // ✅ Singleton Pattern: Ghi log sự kiện thay đổi trạng thái
            OrderLoggerService.Instance.Log(
                $"[Admin] Đơn hàng #{hoadon.IdHd} → Trạng thái: {TinhTrang}, Thanh toán: {hoadon.DaThanhToan}");

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật trạng thái đơn hàng!";
            return RedirectToAction(nameof(Details), new { id = IdHd });
        }
    }
}