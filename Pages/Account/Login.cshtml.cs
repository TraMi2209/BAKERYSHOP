using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly BakeryShopContext _context;

        public LoginModel(BakeryShopContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string? LoginInput { get; set; }

        [BindProperty]
        public string? Password { get; set; }

        [BindProperty]
        public string? ReturnUrl { get; set; }

        public string? ErrorMessage { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ReturnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
            {
                return Page();
            }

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
                        ErrorMessage = "Tài khoản đã bị khóa. Vui lòng liên hệ Admin.";
                        return Page();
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

                    // Redirect admin
                    if (user.IdPq == 1) return LocalRedirect(Url.Content("~/Admin/Home/Index"));

                    return LocalRedirect(ReturnUrl);
                }
            }

            ErrorMessage = "Tài khoản hoặc mật khẩu không chính xác!";
            return Page();
        }
    }
}
