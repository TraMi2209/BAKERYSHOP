using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.ViewComponents
{
    public class BestSellersViewComponent : ViewComponent
    {
        private readonly BakeryShopContext _context;
        public BestSellersViewComponent(BakeryShopContext context) { _context = context; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bestSellers = await _context.SanPhams
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdKmNavigation)
                .OrderByDescending(s => s.SoLanMua)
                .Take(8)
                .ToListAsync();
            return View(bestSellers);
        }
    }
}
