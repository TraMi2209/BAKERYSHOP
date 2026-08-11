using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.ViewComponents
{
    public class FeaturedProductsViewComponent : ViewComponent
    {
        private readonly BakeryShopContext _context;
        public FeaturedProductsViewComponent(BakeryShopContext context) { _context = context; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var featured = await _context.SanPhams
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdKmNavigation)
                .OrderByDescending(s => s.SoSaoTrungBinh)
                .ThenByDescending(s => s.IdSp)
                .Take(4)
                .ToListAsync();
            return View(featured);
        }
    }
}
