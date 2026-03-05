using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoaiSpsController : Controller
    {
        private readonly BakeryShopContext _context;

        public LoaiSpsController(BakeryShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.LoaiSps.ToListAsync());
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LoaiSp loaiSp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loaiSp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(loaiSp);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var loaiSp = await _context.LoaiSps.FindAsync(id);
            if (loaiSp == null) return NotFound();
            return View(loaiSp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LoaiSp loaiSp)
        {
            if (id != loaiSp.IdLoaiSp) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(loaiSp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(loaiSp);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var loaiSp = await _context.LoaiSps.FindAsync(id);
            if (loaiSp != null)
            {
                _context.LoaiSps.Remove(loaiSp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}