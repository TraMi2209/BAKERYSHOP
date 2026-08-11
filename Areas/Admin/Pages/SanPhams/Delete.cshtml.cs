using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Pages.SanPhams
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly BakeryShopContext _context;

        public DeleteModel(BakeryShopContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SanPham SanPham { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            
            var sanPham = await _context.SanPhams.Include(s => s.IdLoaiSpNavigation).FirstOrDefaultAsync(m => m.IdSp == id);
            if (sanPham == null) return NotFound();

            SanPham = sanPham;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                sanPham.TinhTrang = false; // Xóa mềm
                _context.Update(sanPham);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
