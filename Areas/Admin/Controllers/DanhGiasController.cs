using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DanhGiasController : Controller
    {
        private readonly BakeryShopContext _context;

        public DanhGiasController(BakeryShopContext context)
        {
            _context = context;
        }

        // GET: Admin/DanhGias
        public async Task<IActionResult> Index()
        {
            var bakeryShopContext = _context.DanhGia
                .Include(d => d.IdHdNavigation)
                .Include(d => d.IdSpNavigation)
                .Include(d => d.IdUserNavigation);

            var reviews = await bakeryShopContext.ToListAsync();

            // SẮP XẾP: Tiêu cực lên top 1, còn lại giảm dần theo ngày
            var sortedReviews = reviews
                .OrderByDescending(r => r.PhanLoaiAi == "🔴 Tiêu cực")
                .ThenByDescending(r => r.NgayDanhGia)
                .ToList();

            return View(sortedReviews);
        }

        // POST: Admin/DanhGias/Reply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reply(int id, string? phanHoi)
        {
            var danhGia = await _context.DanhGia.FindAsync(id);
            if (danhGia == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đánh giá" });
            }

            danhGia.PhanHoi = phanHoi;

            if (danhGia.IdUser != null)
            {
                var notif = new ThongBao
                {
                    IdUser = danhGia.IdUser.Value,
                    TieuDe = "Phản hồi đánh giá",
                    NoiDung = $"Quản trị viên đã phản hồi đánh giá của bạn (Mã: #{danhGia.IdDg}).",
                    Link = $"/SanPhams/Details/{danhGia.IdSp}",
                    DaDoc = false,
                    NgayTao = DateTime.Now
                };
                _context.ThongBaos.Add(notif);
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Phản hồi đánh giá thành công." });
        }

        // GET: Admin/DanhGias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var danhGia = await _context.DanhGia
                .Include(d => d.IdHdNavigation)
                .Include(d => d.IdSpNavigation)
                .Include(d => d.IdUserNavigation)
                .FirstOrDefaultAsync(m => m.IdDg == id);

            if (danhGia == null) return NotFound();

            return View(danhGia);
        }

        // POST: Admin/DanhGias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhGia = await _context.DanhGia.FindAsync(id);
            if (danhGia != null)
            {
                _context.DanhGia.Remove(danhGia);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
