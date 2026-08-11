using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.ViewComponents
{
    public class CategoryListViewComponent : ViewComponent
    {
        private readonly BakeryShopContext _context;
        public CategoryListViewComponent(BakeryShopContext context) { _context = context; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.LoaiSps
                .Where(c => c.TinhTrang == true)
                .ToListAsync();
            return View(categories);
        }
    }
}
