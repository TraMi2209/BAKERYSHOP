using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebBanDoNgotV3.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace WebBanDoNgotV3.Areas.Admin.Pages.SanPhams
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;

        public CreateModel(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [BindProperty]
        public SanPham SanPhamInput { get; set; } = new SanPham { TinhTrang = true, SoLuongTon = 0, DonVi = "Cái" };

        [BindProperty]
        public IFormFile? AnhSpFile { get; set; }

        [BindProperty]
        public List<IFormFile>? ThuVienAnhFiles { get; set; }

        public void OnGet()
        {
            LoadDropdowns();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Clear();
            if (string.IsNullOrWhiteSpace(SanPhamInput.TenSp)) ModelState.AddModelError("SanPhamInput.TenSp", "Vui lòng nhập tên sản phẩm.");
            if (SanPhamInput.GiaBan == null || SanPhamInput.GiaBan < 0) ModelState.AddModelError("SanPhamInput.GiaBan", "Giá bán không hợp lệ.");

            if (ModelState.IsValid)
            {
                try
                {
                    SanPhamInput.NgayTao = DateTime.Now;
                    SanPhamInput.SoLanMua = 0;
                    SanPhamInput.DonVi = string.IsNullOrWhiteSpace(SanPhamInput.DonVi) ? "Cái" : SanPhamInput.DonVi;
                    SanPhamInput.SoLuongTon = 0;

                    var cloudinaryAccount = new Account(
                        _configuration["Cloudinary:CloudName"],
                        _configuration["Cloudinary:ApiKey"],
                        _configuration["Cloudinary:ApiSecret"]
                    );
                    CloudinaryDotNet.Cloudinary cloudinary = new CloudinaryDotNet.Cloudinary(cloudinaryAccount);

                    if (AnhSpFile != null && AnhSpFile.Length > 0)
                    {
                        using (var stream = AnhSpFile.OpenReadStream())
                        {
                            var uploadParams = new ImageUploadParams()
                            {
                                File = new FileDescription(AnhSpFile.FileName, stream),
                                Folder = "BakeryShop"
                            };
                            var uploadResult = await cloudinary.UploadAsync(uploadParams);
                            SanPhamInput.AnhSp = uploadResult.SecureUrl.ToString();
                        }
                    }
                    else { SanPhamInput.AnhSp = "/images/no-image.png"; }

                    _context.SanPhams.Add(SanPhamInput);
                    await _context.SaveChangesAsync();

                    if (ThuVienAnhFiles != null && ThuVienAnhFiles.Count > 0)
                    {
                        foreach (var file in ThuVienAnhFiles)
                        {
                            if (file.Length > 0)
                            {
                                using (var stream = file.OpenReadStream())
                                {
                                    var uploadParams = new ImageUploadParams()
                                    {
                                        File = new FileDescription(file.FileName, stream),
                                        Folder = "BakeryShop"
                                    };
                                    var uploadResult = await cloudinary.UploadAsync(uploadParams);

                                    _context.ThuVienAnhs.Add(new ThuVienAnh { IdSp = SanPhamInput.IdSp, UrlAnh = uploadResult.SecureUrl.ToString() });
                                }
                            }
                        }
                        await _context.SaveChangesAsync();
                    }

                    TempData["SuccessMessage"] = "Thêm thành công!";
                    return RedirectToPage("./Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu Database: " + ex.Message);
                }
            }

            LoadDropdowns(SanPhamInput);
            return Page();
        }

        private void LoadDropdowns(SanPham? sp = null)
        {
            ViewData["IdKm"] = new SelectList(_context.KhuyenMais.Where(k => k.TinhTrang == true), "IdKm", "MaKm", sp?.IdKm);
            ViewData["IdLoaiSp"] = new SelectList(_context.LoaiSps.Where(l => l.TinhTrang == true), "IdLoaiSp", "TenLoai", sp?.IdLoaiSp);
            ViewData["IdNcc"] = new SelectList(_context.NhaCungCaps, "IdNcc", "TenNcc", sp?.IdNcc);
            ViewData["IdTh"] = new SelectList(_context.ThuongHieus.Where(t => t.TinhTrang == true), "IdTh", "TenTh", sp?.IdTh);
        }
    }
}
