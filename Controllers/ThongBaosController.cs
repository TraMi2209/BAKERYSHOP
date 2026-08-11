using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using System.Security.Claims;

namespace WebBanDoNgotV3.Controllers
{
    [Authorize]
    public class ThongBaosController : Controller
    {
        private readonly BakeryShopContext _context;

        public ThongBaosController(BakeryShopContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetUnread()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false });
            }

            var thongBaos = await _context.ThongBaos
                .Where(t => t.IdUser == userId)
                .OrderByDescending(t => t.NgayTao)
                .Take(10)
                .Select(t => new
                {
                    t.IdTb,
                    t.TieuDe,
                    t.NoiDung,
                    NgayTao = t.NgayTao.HasValue ? t.NgayTao.Value.ToString("dd/MM/yyyy HH:mm") : "",
                    t.DaDoc,
                    t.Link
                })
                .ToListAsync();

            var unreadCount = await _context.ThongBaos.CountAsync(t => t.IdUser == userId && t.DaDoc == false);

            return Json(new { success = true, notifications = thongBaos, unreadCount = unreadCount });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false });
            }

            if (id > 0)
            {
                var notif = await _context.ThongBaos.FirstOrDefaultAsync(t => t.IdTb == id && t.IdUser == userId);
                if (notif != null)
                {
                    notif.DaDoc = true;
                    await _context.SaveChangesAsync();
                }
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false });
            }

            var unreadNotifs = await _context.ThongBaos.Where(t => t.IdUser == userId && t.DaDoc == false).ToListAsync();
            foreach (var t in unreadNotifs)
            {
                t.DaDoc = true;
            }
            if (unreadNotifs.Any())
            {
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }
    }
}
