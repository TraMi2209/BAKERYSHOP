using BCrypt.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanDoNgotV3.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace WebBanDoNgotV3.Controllers
{
    public class AccountController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;

        public AccountController(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // ==========================================
        // 7. LỊCH SỬ ĐƠN HÀNG (DÀNH CHO KHÁCH)
        // ==========================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OrderHistory()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login");
            int idUser = int.Parse(userIdStr);

            // Lấy danh sách hóa đơn của user này, mới nhất xếp trước
            var orders = await _context.HoaDons
                .Where(h => h.IdUser == idUser)
                .OrderByDescending(h => h.NgayLapHd)
                .ToListAsync();

            return View(orders);
        }

        // ==========================================
        // 7b. NGƯỜI DÙNG XÁC NHẬN ĐÃ NHẬN HÀNG
        // ==========================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmReceived(int id)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account", new { area = "" });
            int idUser = int.Parse(userIdStr);

            // Lấy đơn — phải thuộc đúng user đang đăng nhập (bảo mật)
            var order = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdHd == id && h.IdUser == idUser);
            if (order == null) return NotFound();

            // Chỉ cho phép xác nhận khi đang ở trạng thái "Đang giao hàng"
            if (order.TinhTrang != "Đang giao hàng")
            {
                TempData["ErrorMessage"] = "Chỉ có thể xác nhận đã nhận hàng khi đơn đang ở trạng thái 'Đang giao hàng'.";
                return RedirectToAction(nameof(OrderHistory));
            }

            // Cập nhật trạng thái
            order.TinhTrang = "Đã giao thành công";

            // Nếu là COD → tự động đánh dấu đã thanh toán
            if (order.PhuongThucTt != "Chuyển khoản")
            {
                order.DaThanhToan = true;
            }

            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Xác nhận thành công! Đơn hàng #MDH-{id} đã được giao. Cảm ơn bạn!";
            return RedirectToAction(nameof(OrderHistory));
        }


        // ==========================================
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login");
            int idUser = int.Parse(userIdStr);

            // Chỉ lấy đơn hàng thuộc về đúng user đang đăng nhập (bảo mật)
            var order = await _context.HoaDons
                .Include(h => h.ChiTietHds)
                    .ThenInclude(c => c.IdSpNavigation)
                .FirstOrDefaultAsync(h => h.IdHd == id && h.IdUser == idUser);

            if (order == null) return NotFound();

            // Lấy danh sách IdSp trong đơn hàng này mà user ĐÃ ĐÁNH GIÁ (để ẩn nút Đánh giá)
            var reviewedProductIds = await _context.DanhGia
                .Where(d => d.IdHd == id && d.IdUser == idUser)
                .Select(d => d.IdSp)
                .ToListAsync();

            ViewBag.ReviewedProductIds = reviewedProductIds;

            return View(order);
        }

        // ==========================================
        // 9. GỬI ĐÁNH GIÁ TỪ ĐƠN HÀNG
        // ==========================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitReview(int IdSp, int IdHd, int SoSao, string BinhLuan)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login");
            int idUser = int.Parse(userIdStr);

            // Kiểm tra xem đơn hàng có đúng là của user này và đã giao thành công chưa
            var order = await _context.HoaDons.FirstOrDefaultAsync(h => h.IdHd == IdHd && h.IdUser == idUser && h.TinhTrang == "Đã giao thành công");

            if (order != null)
            {
                // Kiểm tra chống spam (1 sản phẩm trong 1 hóa đơn chỉ đánh giá 1 lần)
                bool alreadyReviewed = await _context.DanhGia.AnyAsync(d => d.IdHd == IdHd && d.IdSp == IdSp);

                if (!alreadyReviewed)
                {
                    // GỌI AI PHÂN TÍCH CẢM XÚC
                    string phanLoaiAi = "🟡 Bình thường"; // Mặc định nếu AI lỗi
                    if (!string.IsNullOrWhiteSpace(BinhLuan))
                    {
                        phanLoaiAi = await AnalyzeSentimentAI(BinhLuan);
                    }

                    var danhGia = new DanhGia
                    {
                        IdSp = IdSp,
                        IdUser = idUser,
                        IdHd = IdHd,
                        SoSao = SoSao,
                        BinhLuan = BinhLuan,
                        NgayDanhGia = DateTime.Now,
                        PhanLoaiAi = phanLoaiAi
                    };

                    _context.DanhGia.Add(danhGia);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
                }
            }

            return RedirectToAction("OrderDetails", new { id = IdHd });
        }

        private async Task<string> AnalyzeSentimentAI(string comment)
        {
            try
            {
                string apiKey = _configuration["GeminiAI:ApiKey"];
                if (string.IsNullOrEmpty(apiKey)) return "🟡 Bình thường";

                string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";
                
                var prompt = $"Đọc đoạn bình luận đánh giá sau từ khách hàng về tiệm bánh ngọt: '{comment}'. " +
                             $"Hay phân loại đánh giá này vào đúng một trong 3 nhóm cảm xúc sau: '🟢 Tích cực', '🟡 Bình thường', '🔴 Tiêu cực'. " +
                             $"Lưu ý: Chỉ trả về đúng text của thẻ cảm xúc ('🟢 Tích cực', '🟡 Bình thường', '🔴 Tiêu cực'), hoàn toàn không giải thích hay nói gì thêm.";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = prompt } } }
                    }
                };

                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(15);
                    var jsonBody = System.Text.Json.JsonSerializer.Serialize(requestBody);
                    var content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = await response.Content.ReadAsStringAsync();
                        using (var doc = System.Text.Json.JsonDocument.Parse(responseString))
                        {
                            var candidates = doc.RootElement.GetProperty("candidates");
                            if (candidates.GetArrayLength() > 0)
                            {
                                var result = candidates[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString()?.Trim();
                                
                                // Đảm bảo output đúng format
                                if (result.Contains("Tích cực", StringComparison.OrdinalIgnoreCase)) return "🟢 Tích cực";
                                if (result.Contains("Tiêu cực", StringComparison.OrdinalIgnoreCase)) return "🔴 Tiêu cực";
                                return "🟡 Bình thường";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[AI Sentiment Error]: " + ex.Message);
            }

            return "🟡 Bình thường";
        }

        // ==========================================
        // 10. HỦY ĐƠN HÀNG (DÀNH CHO KHÁCH)
        // ==========================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login");
            int idUser = int.Parse(userIdStr);

            var order = await _context.HoaDons
                .FirstOrDefaultAsync(h => h.IdHd == id && h.IdUser == idUser);

            if (order == null) return NotFound();

            // Chỉ cho phép hủy khi đơn hàng đang ở trạng thái chờ xác nhận hoặc chờ xử lý
            var cancelableStatuses = new[] { "Chờ xác nhận", "Chờ xử lý", "Chờ xác nhận (Chờ chuyển khoản)" };
            if (string.IsNullOrEmpty(order.TinhTrang) || !cancelableStatuses.Contains(order.TinhTrang))
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng đã được xác nhận hoặc đang giao!";
                return RedirectToAction("OrderDetails", new { id });
            }

            order.TinhTrang = "Đã hủy";
            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đơn hàng đã được hủy thành công!";
            return RedirectToAction("OrderHistory");
        }

        // ==========================================
        // 1. & 2. ĐĂNG KÝ VÀ ĐĂNG NHẬP
        // ==========================================
        // Đã được cấu trúc lại và chuyển sang Razor Pages:
        // - WebBanDoNgotV3/Pages/Account/Login.cshtml
        // - WebBanDoNgotV3/Pages/Account/Register.cshtml

        // ==========================================
        // 3. QUÊN MẬT KHẨU (FORGOT PASSWORD)
        // ==========================================
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string Email)
        {
            var user = await _context.NguoiDungs.FirstOrDefaultAsync(u => u.Email == Email);

            if (user != null)
            {
                string token = Guid.NewGuid().ToString();
                user.ResetToken = token;
                user.ResetTokenExpiry = DateTime.Now.AddMinutes(15);
                await _context.SaveChangesAsync();
            }

            ViewBag.Message = "Nếu email tồn tại, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu.";
            return View();
        }

        // ==========================================
        // 4. ĐẶT LẠI MẬT KHẨU (RESET PASSWORD)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token, string email)
        {
            var user = await _context.NguoiDungs
                .FirstOrDefaultAsync(u => u.Email == email && u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);

            if (user == null)
            {
                TempData["Error"] = "Link không hợp lệ hoặc đã hết hạn.";
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel { Token = token, Email = email };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.NguoiDungs
                .FirstOrDefaultAsync(u => u.Email == model.Email && u.ResetToken == model.Token && u.ResetTokenExpiry > DateTime.Now);

            if (user == null)
            {
                TempData["Error"] = "Lỗi xác thực! Token đã hết hạn.";
                return RedirectToAction("Login");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Hãy đăng nhập.";
            return RedirectToAction("Login");
        }

        // ==========================================
        // 5. ĐĂNG XUẤT (LOGOUT)
        // ==========================================
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // TRANG TỪ CHỐI TRUY CẬP
        // ==========================================
        public IActionResult AccessDenied()
        {
            return View();
        }

        // ==========================================
        // 6. SỬA THÔNG TIN CÁ NHÂN (EDIT PROFILE)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login");

            int idUser = int.Parse(userIdStr);
            var user = await _context.NguoiDungs.FindAsync(idUser);

            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(NguoiDung model, IFormFile? AvatarFile)
        {
            var userIdStr = User.FindFirst("IdUser")?.Value;
            if (userIdStr == null) return RedirectToAction("Login");
            int idUser = int.Parse(userIdStr);

            var userInDb = await _context.NguoiDungs.FindAsync(idUser);
            if (userInDb == null) return NotFound();

            // Xóa validate cho các field bắt buộc mà form EditProfile không gửi
            ModelState.Remove("UserName");
            ModelState.Remove("Password");
            ModelState.Remove("IdPqNavigation");
            ModelState.Remove("DanhGia");
            ModelState.Remove("GioHangs");
            ModelState.Remove("HoaDons");
            ModelState.Remove("PhieuNhaps");
            ModelState.Remove("Avatar");
            if (ModelState.IsValid)
            {
                userInDb.HoTen = model.HoTen;
                userInDb.Sdt = model.Sdt;
                userInDb.DiaChi = model.DiaChi;
                userInDb.GioiTinh = model.GioiTinh;
                userInDb.NgaySinh = model.NgaySinh;

                if (AvatarFile != null && AvatarFile.Length > 0)
                {
                    var cloudinaryAccount = new Account(
                        _configuration["Cloudinary:CloudName"],
                        _configuration["Cloudinary:ApiKey"],
                        _configuration["Cloudinary:ApiSecret"]
                    );
                    CloudinaryDotNet.Cloudinary cloudinary = new CloudinaryDotNet.Cloudinary(cloudinaryAccount);
                    using (var stream = AvatarFile.OpenReadStream())
                    {
                        var uploadParams = new ImageUploadParams()
                        {
                            File = new FileDescription(AvatarFile.FileName, stream),
                            Folder = "BakeryShop"
                        };
                        var uploadResult = await cloudinary.UploadAsync(uploadParams);
                        userInDb.Avatar = uploadResult.SecureUrl.ToString();
                    }
                }

                _context.Update(userInDb);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }
    }
}