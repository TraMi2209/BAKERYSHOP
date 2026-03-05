using BCrypt.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Controllers
{
    public class AccountController : Controller
    {
        private readonly BakeryShopContext _context;

        public AccountController(BakeryShopContext context)
        {
            _context = context;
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
        // 8. CHI TIẾT ĐƠN HÀNG CỦA KHÁCH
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
                    var danhGia = new DanhGia
                    {
                        IdSp = IdSp,
                        IdUser = idUser,
                        IdHd = IdHd,
                        SoSao = SoSao,
                        BinhLuan = BinhLuan,
                        NgayDanhGia = DateTime.Now
                    };

                    _context.DanhGia.Add(danhGia);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
                }
            }

            return RedirectToAction("OrderDetails", new { id = IdHd });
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

            // Chỉ cho phép hủy khi đơn hàng đang ở trạng thái "Chờ xác nhận"
            if (order.TinhTrang != "Chờ xác nhận")
            {
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng đã được xác nhận!";
                return RedirectToAction("OrderDetails", new { id });
            }

            order.TinhTrang = "Đã hủy";
            _context.Update(order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đơn hàng đã được hủy thành công!";
            return RedirectToAction("OrderHistory");
        }

        // ==========================================
        // 1. ĐĂNG KÝ (REGISTER)
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(NguoiDung user, string ConfirmPassword, IFormFile? AvatarFile)
        {
            ModelState.Remove("ResetToken");
            ModelState.Remove("ResetTokenExpiry");
            ModelState.Remove("IdPqNavigation");
            ModelState.Remove("DanhGia");
            ModelState.Remove("GioHangs");
            ModelState.Remove("HoaDons");
            ModelState.Remove("PhieuNhaps");
            ModelState.Remove("Avatar");

            if (ModelState.IsValid)
            {
                if (await _context.NguoiDungs.AnyAsync(u => u.Email == user.Email))
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng!");
                    return View(user);
                }

                if (await _context.NguoiDungs.AnyAsync(u => u.UserName == user.UserName))
                {
                    ModelState.AddModelError("UserName", "Tên đăng nhập đã tồn tại!");
                    return View(user);
                }

                if (user.Password != ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Mật khẩu nhập lại không khớp!");
                    return View(user);
                }

                if (AvatarFile != null && AvatarFile.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AvatarFile.FileName);
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars");

                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await AvatarFile.CopyToAsync(stream);
                    }
                    user.Avatar = "/images/avatars/" + fileName;
                }
                else
                {
                    user.Avatar = "/images/avatars/default-user.png";
                }

                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                user.IdPq = 2; // Khách hàng
                user.NgayTao = DateTime.Now;
                user.TinhTrang = true;

                _context.Add(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // ==========================================
        // 2. ĐĂNG NHẬP (LOGIN)
        // ==========================================
        [HttpGet]
        public IActionResult Login(string returnUrl = "/")
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string LoginInput, string Password, string returnUrl = "/")
        {
            var user = await _context.NguoiDungs
                .Include(u => u.IdPqNavigation)
                .FirstOrDefaultAsync(u => u.Email == LoginInput || u.UserName == LoginInput);

            if (user != null)
            {
                bool isPasswordValid = false;

                try
                {
                    if (BCrypt.Net.BCrypt.Verify(Password, user.Password))
                    {
                        isPasswordValid = true;
                    }
                }
                catch (Exception)
                {
                    if (user.Password == Password)
                    {
                        isPasswordValid = true;
                        user.Password = BCrypt.Net.BCrypt.HashPassword(Password);
                        _context.Update(user);
                        await _context.SaveChangesAsync();
                    }
                }

                if (isPasswordValid)
                {
                    if (user.TinhTrang == false)
                    {
                        ViewBag.Error = "Tài khoản đã bị khóa. Vui lòng liên hệ Admin.";
                        return View();
                    }

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.HoTen ?? user.UserName),
                        new Claim(ClaimTypes.Email, user.Email ?? ""),
                        new Claim("IdUser", user.IdUser.ToString()),
                        new Claim("Avatar", user.Avatar ?? "/images/avatars/default-user.png"),
                        new Claim(ClaimTypes.Role, user.IdPqNavigation?.TenQuyen ?? "Customer")
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties { IsPersistent = true };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    if (user.IdPq == 1) return RedirectToAction("Index", "Home", new { area = "Admin" });

                    return LocalRedirect(returnUrl);
                }
            }

            ViewBag.Error = "Tài khoản hoặc mật khẩu không chính xác!";
            return View();
        }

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
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AvatarFile.FileName);
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars");

                    if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await AvatarFile.CopyToAsync(stream);
                    }
                    userInDb.Avatar = "/images/avatars/" + fileName;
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