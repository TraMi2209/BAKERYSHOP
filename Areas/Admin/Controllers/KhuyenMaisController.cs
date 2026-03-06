using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class KhuyenMaisController : Controller
    {
        private readonly BakeryShopContext _context;

        public KhuyenMaisController(BakeryShopContext context)
        {
            _context = context;
        }

        // GET: Admin/KhuyenMais
        public async Task<IActionResult> Index()
        {
            return View(await _context.KhuyenMais.OrderByDescending(k => k.NgayKetThuc).ToListAsync());
        }

        // GET: Admin/KhuyenMais/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/KhuyenMais/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KhuyenMai khuyenMai)
        {
            // Xóa lỗi validation của TinhTrang vì ta sẽ set cứng
            ModelState.Remove("TinhTrang");

            if (ModelState.IsValid)
            {
                // LUÔN bật TinhTrang = true khi tạo mới
                // Khuyến mãi mới sẽ tự động xuất hiện trên vòng quay MiniGame
                khuyenMai.TinhTrang = true;

                _context.Add(khuyenMai);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(khuyenMai);
        }

        // GET: Admin/KhuyenMais/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var khuyenMai = await _context.KhuyenMais.FindAsync(id);
            if (khuyenMai == null) return NotFound();
            return View("Create", khuyenMai);
        }

        // POST: Admin/KhuyenMais/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, KhuyenMai khuyenMai)
        {
            if (id != khuyenMai.IdKm) return NotFound();

            // Xóa lỗi validation của TinhTrang vì ta sẽ set cứng
            ModelState.Remove("TinhTrang");

            if (ModelState.IsValid)
            {
                // Luôn set TinhTrang = true khi Edit để fix data cũ bị lưu sai
                khuyenMai.TinhTrang = true;

                _context.Update(khuyenMai);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View("Create", khuyenMai);
        }

        // GET: Admin/KhuyenMais/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var km = await _context.KhuyenMais.FindAsync(id);
            if (km != null)
            {
                _context.KhuyenMais.Remove(km);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}