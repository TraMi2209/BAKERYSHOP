using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace WebBanDoNgotV3.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;

        public RegisterModel(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [BindProperty]
        public NguoiDung UserReg { get; set; } = new NguoiDung();

        [BindProperty]
        public string ConfirmPassword { get; set; }

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }
        
        public string ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Remove("UserReg.ResetToken");
            ModelState.Remove("UserReg.ResetTokenExpiry");
            ModelState.Remove("UserReg.IdPqNavigation");
            ModelState.Remove("UserReg.DanhGia");
            ModelState.Remove("UserReg.GioHangs");
            ModelState.Remove("UserReg.HoaDons");
            ModelState.Remove("UserReg.PhieuNhaps");
            ModelState.Remove("UserReg.Avatar");
            ModelState.Remove("UserReg.LichSuQuays");
            ModelState.Remove("UserReg.ThongBaos");

            if (ModelState.IsValid)
            {
                if (await _context.NguoiDungs.AnyAsync(u => u.Email == UserReg.Email))
                {
                    ModelState.AddModelError("UserReg.Email", "Email này đã được sử dụng!");
                    return Page();
                }

                if (await _context.NguoiDungs.AnyAsync(u => u.UserName == UserReg.UserName))
                {
                    ModelState.AddModelError("UserReg.UserName", "Tên đăng nhập đã tồn tại!");
                    return Page();
                }

                if (UserReg.Password != ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Mật khẩu nhập lại không khớp!");
                    return Page();
                }

                if (AvatarFile != null && AvatarFile.Length > 0)
                {
                    var cloudinaryAccount = new CloudinaryDotNet.Account(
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
                        UserReg.Avatar = uploadResult.SecureUrl.ToString();
                    }
                }
                else
                {
                    UserReg.Avatar = "/images/avatars/default-user.png";
                }

                UserReg.Password = BCrypt.Net.BCrypt.HashPassword(UserReg.Password);
                UserReg.IdPq = 2; // Khách hàng
                UserReg.NgayTao = DateTime.Now;
                UserReg.TinhTrang = true;

                _context.Add(UserReg);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToPage("/Account/Login");
            }
            return Page();
        }
    }
}
