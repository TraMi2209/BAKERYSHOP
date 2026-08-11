using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    [Authorize]
    public class MiniGameController : Controller
    {
        private readonly BakeryShopContext _context;

        public MiniGameController(BakeryShopContext context)
        {
            _context = context;
        }

        // Hàm hỗ trợ lấy tất cả Khuyến Mãi hợp lệ (Còn hạn & Đang hoạt động)
        private async Task<List<PrizeItem>> GetAllActivePrizesAsync()
        {
            return await _context.KhuyenMais
                .Where(k => k.TinhTrang == true && (k.NgayKetThuc == null || k.NgayKetThuc >= DateTime.Now))
                .Select(k => new PrizeItem
                {
                    IdKm = k.IdKm,
                    Label = k.ChiTiet ?? "Voucher Giảm Giá", // Nếu không có chi tiết thì hiển thị mặc định
                    Code = k.MaKm
                })
                .ToListAsync();
        }

        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account");
            int idUser = int.Parse(userIdStr);

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user == null) return RedirectToAction("Login", "Account");

            // Hiển thị số lượt quay hiện tại
            ViewBag.LuotQuay = user.LuotQuay ?? 0;

            // Truyền danh sách khuyến mãi ra View để tự động vẽ số ô tương ứng
            var prizes = await GetAllActivePrizesAsync();
            var rng = new Random();
            ViewBag.Prizes = prizes.OrderBy(_ => rng.Next()).ToList(); // Xáo trộn thứ tự hiển thị

            // Lấy lịch sử trúng thưởng của user
            ViewBag.MyHistory = await _context.LichSuQuays
                .Include(l => l.IdKmNavigation)
                .Where(l => l.IdUser == idUser)
                .OrderByDescending(l => l.NgayQuay)
                .Take(10)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DiemDanh()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return Json(new { success = false, message = "Vui lòng đăng nhập!" });
            int idUser = int.Parse(userIdStr);

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user == null) return Json(new { success = false, message = "Vui lòng đăng nhập!" });

            bool isFirstTime = !user.NgayDiemDanh.HasValue || user.NgayDiemDanh.Value.Year == 1;

            if (!isFirstTime)
            {
                var elapsed = DateTime.Now - (user.NgayDiemDanh ?? DateTime.Now);
                if (elapsed.TotalHours < 24)
                {
                    var left = 24 - elapsed.TotalHours;
                    int h = (int)Math.Floor(left);
                    int m = (int)((left - h) * 60);
                    return Json(new { success = false, message = $"Bạn đã điểm danh! Quay lại sau {h} giờ {m} phút." });
                }
            }

            user.NgayDiemDanh = DateTime.Now;
            user.LuotQuay = (user.LuotQuay ?? 0) + 1;
            _context.Update(user);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Điểm danh thành công! Bạn đang có {user.LuotQuay} lượt quay." });
        }

        [HttpPost]
        public async Task<IActionResult> QuayThuong()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return Json(new { success = false, message = "Vui lòng đăng nhập!" });
            int idUser = int.Parse(userIdStr);

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user == null) return Json(new { success = false, message = "Lỗi xác thực người dùng!" });

            if ((user.LuotQuay ?? 0) <= 0)
                return Json(new { success = false, message = "Bạn đã hết lượt quay! Hãy điểm danh để nhận thêm." });

            var prizes = await GetAllActivePrizesAsync();
            if (!prizes.Any())
                return Json(new { success = false, message = "Hệ thống đang cập nhật khuyến mãi, vui lòng quay lại sau!" });

            // 1. Trừ lượt quay
            user.LuotQuay -= 1;
            _context.Update(user);

            // 2. Random 100% trúng 1 phần thưởng từ danh sách
            var rng = new Random();
            var winItem = prizes[rng.Next(prizes.Count)];

            // 3. Lưu vào lịch sử
            var lichSu = new LichSuQuay
            {
                IdUser = user.IdUser,
                IdKm = winItem.IdKm,
                NgayQuay = DateTime.Now
            };
            _context.LichSuQuays.Add(lichSu);
            await _context.SaveChangesAsync();

            return Json(new { success = true, resultLabel = winItem.Label, resultCode = winItem.Code });
        }
    }

    public class PrizeItem
    {
        public int IdKm { get; set; }
        public string Label { get; set; } = "";
        public string Code { get; set; } = "";
    }
}