using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Pages.SanPhams
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly BakeryShopContext _context;

        public IndexModel(BakeryShopContext context)
        {
            _context = context;
        }

        public IList<SanPham> SanPhams { get; set; }

        public async Task OnGetAsync()
        {
            SanPhams = await _context.SanPhams
                .Include(s => s.IdKmNavigation)
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdNccNavigation)
                .Include(s => s.IdThNavigation)
                .OrderByDescending(s => s.NgayTao)
                .ToListAsync();
        }
    }
}
