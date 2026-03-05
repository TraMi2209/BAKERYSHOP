using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThuongHieusController : Controller
    {
        private readonly BakeryShopContext _context;

        public ThuongHieusController(BakeryShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() => View(await _context.ThuongHieus.ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ThuongHieu thuongHieu, IFormFile? AnhFile)
        {
            if (ModelState.IsValid)
            {
                if (AnhFile != null)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AnhFile.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "brands", fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                    using (var stream = new FileStream(filePath, FileMode.Create)) await AnhFile.CopyToAsync(stream);
                    thuongHieu.AnhTh = "/images/brands/" + fileName;
                }

                _context.Add(thuongHieu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(thuongHieu);
        }

        // ... (Phần Edit tương tự Create, thêm logic xóa ảnh cũ nếu cần) ...
        // Để ngắn gọn, bạn copy logic Edit từ SanPhamsController và sửa lại cho ThuongHieu

        public async Task<IActionResult> Delete(int? id)
        {
            var th = await _context.ThuongHieus.FindAsync(id);
            if (th != null) { _context.ThuongHieus.Remove(th); await _context.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}