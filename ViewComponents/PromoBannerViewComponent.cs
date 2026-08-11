using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.ViewComponents
{
    public class PromoBannerViewComponent : ViewComponent
    {
        private readonly BakeryShopContext _context;
        public PromoBannerViewComponent(BakeryShopContext context) { _context = context; }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var promos = await _context.KhuyenMais
                .Where(k => k.TinhTrang == true && (k.NgayKetThuc == null || k.NgayKetThuc >= DateTime.Now))
                .OrderByDescending(k => k.NgayBatDau)
                .Take(3)
                .ToListAsync();
            return View(promos);
        }
    }
}
