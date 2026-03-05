using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    [Authorize] // Bắt buộc đăng nhập
    public class MiniGameController : Controller
    {
        private readonly BakeryShopContext _context;

        public MiniGameController(BakeryShopContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. GIAO DIỆN TRANG CHỦ MINIGAME
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account");
            int idUser = int.Parse(userIdStr);

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user == null) return RedirectToAction("Login", "Account");

            ViewBag.LuotQuay = user.LuotQuay ?? 0;

            // 1. Lấy dữ liệu vòng quay (Kèm IdKm)
            var khuyenMaiList = await _context.KhuyenMais
                .Where(k => k.TinhTrang == true && k.NgayKetThuc >= DateTime.Now)
                .Select(k => new PrizeItem
                {
                    IdKm = k.IdKm,
                    Label = k.ChiTiet ?? "Khuyến mãi",
                    Code = k.MaKm
                }).ToListAsync();

            // 2. Thêm 3 ô trượt (IdKm = 0)
            khuyenMaiList.Add(new PrizeItem { IdKm = 0, Label = "Chúc bạn may mắn", Code = "" });
            khuyenMaiList.Add(new PrizeItem { IdKm = 0, Label = "Chúc bạn may mắn", Code = "" });
            khuyenMaiList.Add(new PrizeItem { IdKm = 0, Label = "Chúc bạn may mắn", Code = "" });

            var random = new Random();
            ViewBag.Prizes = khuyenMaiList.OrderBy(x => random.Next()).ToList();

            // 3. Lấy Lịch sử trúng thưởng của riêng khách hàng này
            var myHistory = await _context.LichSuQuays
                .Include(l => l.IdKmNavigation)
                .Where(l => l.IdUser == user.IdUser)
                .OrderByDescending(l => l.NgayQuay)
                .Take(10) // Chỉ hiển thị 10 lần gần nhất cho gọn
                .ToListAsync();

            ViewBag.MyHistory = myHistory;

            return View();
        }

        // ==========================================
        // 2. ĐIỂM DANH LẤY LƯỢT
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> DiemDanh()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return Json(new { success = false, message = "Vui lòng đăng nhập lại!" });
            int idUser = int.Parse(userIdStr);

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user == null) return Json(new { success = false, message = "Vui lòng đăng nhập lại!" });

            bool isFirstTime = !user.NgayDiemDanh.HasValue || user.NgayDiemDanh.Value.Year == 1;

            if (!isFirstTime)
            {
                var timePassed = DateTime.Now - user.NgayDiemDanh.Value;
                if (timePassed.TotalHours < 24)
                {
                    var timeLeft = 24 - timePassed.TotalHours;
                    int hours = (int)Math.Floor(timeLeft);
                    int mins = (int)((timeLeft - hours) * 60);
                    return Json(new { success = false, message = $"Bạn đã điểm danh rồi! Hãy quay lại sau {hours} giờ {mins} phút nữa." });
                }
            }

            user.NgayDiemDanh = DateTime.Now;
            user.LuotQuay = 1; // Nhận 1 lượt (Không cộng dồn)
            _context.Update(user);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Điểm danh thành công! Bạn đã nhận được 1 lượt quay." });
        }

        // ==========================================
        // 3. QUAY THƯỞNG VÀ LƯU DATABASE
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> QuayThuong()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return Json(new { success = false, message = "Vui lòng đăng nhập lại!" });
            int idUser = int.Parse(userIdStr);

            var user = await _context.NguoiDungs.FindAsync(idUser);
            if (user == null) return Json(new { success = false, message = "Vui lòng đăng nhập lại!" });

            if (user.LuotQuay == null || user.LuotQuay <= 0)
                return Json(new { success = false, message = "Bạn đã hết lượt quay! Hãy chờ đến lần điểm danh tiếp theo nhé." });

            // Trừ 1 lượt (không reset về 0)
            user.LuotQuay = (user.LuotQuay ?? 0) - 1;
            _context.Update(user);
            await _context.SaveChangesAsync();

            // Khởi tạo lại vòng quay trong Backend
            var khuyenMaiList = await _context.KhuyenMais
                .Where(k => k.TinhTrang == true && k.NgayKetThuc >= DateTime.Now)
                .Select(k => new PrizeItem
                {
                    IdKm = k.IdKm,
                    Label = k.ChiTiet ?? "Khuyến mãi",
                    Code = k.MaKm
                }).ToListAsync();

            khuyenMaiList.Add(new PrizeItem { IdKm = 0, Label = "Chúc bạn may mắn", Code = "" });
            khuyenMaiList.Add(new PrizeItem { IdKm = 0, Label = "Chúc bạn may mắn", Code = "" });
            khuyenMaiList.Add(new PrizeItem { IdKm = 0, Label = "Chúc bạn may mắn", Code = "" });

            var random = new Random();
            var winItem = khuyenMaiList[random.Next(khuyenMaiList.Count)];

            // LUÔN LƯU VÀO DATABASE (cả trúng và trượt)
            if (winItem.IdKm > 0)
            {
                var lichSu = new LichSuQuay
                {
                    IdUser = user.IdUser,
                    IdKm = winItem.IdKm,
                    NgayQuay = DateTime.Now
                };
                _context.LichSuQuays.Add(lichSu);
                await _context.SaveChangesAsync();
            }

            // Trả về MaKM thật thay vì ID
            return Json(new { success = true, resultLabel = winItem.Label, resultCode = winItem.Code });
        }
    }

    // Helper class cho dữ liệu vòng quay
    public class PrizeItem
    {
        public int IdKm { get; set; }
        public string Label { get; set; } = "";
        public string Code { get; set; } = "";
    }
}