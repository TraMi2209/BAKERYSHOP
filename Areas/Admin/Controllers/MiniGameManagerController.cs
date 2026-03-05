using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MiniGameManagerController : Controller
    {
        private readonly BakeryShopContext _context;

        public MiniGameManagerController(BakeryShopContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. XEM LỊCH SỬ QUAY TRÚNG THƯỞNG
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var history = await _context.LichSuQuays
                .Include(l => l.IdUserNavigation)
                .Include(l => l.IdKmNavigation)
                .OrderByDescending(l => l.NgayQuay)
                .ToListAsync();

            return View(history);
        }

        // ==========================================
        // 2. QUẢN LÝ LƯỢT QUAY CỦA NGƯỜI DÙNG
        // ==========================================
        public async Task<IActionResult> ManageSpins()
        {
            // Lấy danh sách người dùng (trừ Admin nếu muốn, ở đây lấy tất cả)
            var users = await _context.NguoiDungs
                .OrderByDescending(u => u.IdUser)
                .ToListAsync();

            return View(users);
        }

        // ==========================================
        // 3. XỬ LÝ CỘNG LƯỢT THỦ CÔNG
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSpins(int idUser, int spinCount)
        {
            if (spinCount <= 0)
            {
                TempData["ErrorMessage"] = "Số lượt cộng thêm phải lớn hơn 0!";
                return RedirectToAction(nameof(ManageSpins));
            }

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user != null)
            {
                user.LuotQuay = (user.LuotQuay ?? 0) + spinCount;
                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Đã cộng {spinCount} lượt quay cho khách hàng {user.HoTen}!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
            }

            return RedirectToAction(nameof(ManageSpins));
        }
    }
}