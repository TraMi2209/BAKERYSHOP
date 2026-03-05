using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class HoaDonsController : Controller
    {
        private readonly BakeryShopContext _context;

        public HoaDonsController(BakeryShopContext context)
        {
            _context = context;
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

            hoadon.TinhTrang = TinhTrang;
            hoadon.DaThanhToan = DaThanhToan;

            // Nếu giao thành công thì tự động chuyển thành Đã thanh toán (nếu là COD)
            if (TinhTrang == "Đã giao thành công")
            {
                hoadon.DaThanhToan = true;
            }

            _context.Update(hoadon);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật trạng thái đơn hàng!";
            return RedirectToAction(nameof(Details), new { id = IdHd });
        }
    }
}