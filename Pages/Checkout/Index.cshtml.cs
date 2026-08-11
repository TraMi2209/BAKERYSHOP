using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using WebBanDoNgotV3.Services.Patterns.Facade;

namespace WebBanDoNgotV3.Pages.Checkout
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly BakeryShopContext _context;
        private readonly CheckoutFacade _checkoutFacade;

        public IndexModel(BakeryShopContext context, CheckoutFacade checkoutFacade)
        {
            _context = context;
            _checkoutFacade = checkoutFacade;
        }

        public NguoiDung UserInfo { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToPage("/Account/Login");
            int userId = int.Parse(userIdStr);

            var gioHang = await _context.GioHangs.AsNoTracking()
                .Where(g => g.IdUser == userId)
                .ToListAsync();

            if (!gioHang.Any()) return RedirectToAction("Index", "GioHang");

            UserInfo = await _context.NguoiDungs.AsNoTracking().FirstOrDefaultAsync(u => u.IdUser == userId);

            return Page();
        }

        /// <summary>
        /// Xử lý đặt hàng — sử dụng Facade Pattern để đơn giản hóa.
        /// Facade nội bộ kết hợp: Factory + Strategy + State + Decorator + Builder + Singleton + Observer.
        /// </summary>
        public async Task<IActionResult> OnPostAsync(string HoTenNguoiNhan, string SdtnguoiNhan, string DiaChiNhan, string PhuongThucTt, string GhiChu, string? MaKhuyenMai)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToPage("/Account/Login");
            int userId = int.Parse(userIdStr);

            // ✅ Facade Pattern: Gom toàn bộ logic checkout vào 1 lời gọi duy nhất
            var result = await _checkoutFacade.ProcessCheckoutAsync(
                userId, HoTenNguoiNhan, SdtnguoiNhan, DiaChiNhan, PhuongThucTt, MaKhuyenMai, GhiChu);

            if (result.Success)
            {
                return RedirectToAction("Success", "GioHang", new { id = result.OrderId });
            }
            else
            {
                TempData["Error"] = result.ErrorMessage;
                return Page();
            }
        }
    }
}
