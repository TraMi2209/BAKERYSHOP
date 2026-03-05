using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class NguoiDungsController : Controller
    {
        private readonly BakeryShopContext _context;

        public NguoiDungsController(BakeryShopContext context)
        {
            _context = context;
        }

        // 1. Danh sách tài khoản
        public async Task<IActionResult> Index()
        {
            var users = await _context.NguoiDungs
                .Include(n => n.IdPqNavigation) // Join bảng Phân quyền để lấy tên quyền
                .OrderByDescending(n => n.IdUser)
                .ToListAsync();
            return View(users);
        }

        // 2. Chỉnh sửa Quyền & Trạng thái (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung == null) return NotFound();

            // Dropdown chọn Quyền (Admin, Staff, Customer...)
            ViewData["IdPq"] = new SelectList(_context.PhanQuyens, "IdPq", "TenQuyen", nguoiDung.IdPq);
            return View(nguoiDung);
        }

        // 3. Lưu thay đổi (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NguoiDung nguoiDung)
        {
            if (id != nguoiDung.IdUser) return NotFound();

            // Xóa validate cho các field mà form Admin không gửi
            ModelState.Clear();

            if (true) // Luôn cho phép lưu vì Admin chỉ sửa IdPq và TinhTrang
            {
                try
                {
                    // Lấy user gốc từ DB để giữ lại thông tin cũ (Pass, Email, Tên...)
                    var userGoc = await _context.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(x => x.IdUser == id);
                    if (userGoc == null) return NotFound();

                    // Chỉ cập nhật các trường Admin được phép can thiệp
                    userGoc.IdPq = nguoiDung.IdPq;       // Cập nhật quyền
                    userGoc.TinhTrang = nguoiDung.TinhTrang; // Cập nhật trạng thái (Khóa/Mở)

                    _context.Update(userGoc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.NguoiDungs.Any(e => e.IdUser == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdPq"] = new SelectList(_context.PhanQuyens, "IdPq", "TenQuyen", nguoiDung.IdPq);
            return View(nguoiDung);
        }
    }
}