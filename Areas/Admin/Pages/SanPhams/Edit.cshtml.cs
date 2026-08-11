using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace WebBanDoNgotV3.Areas.Admin.Pages.SanPhams
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;

        public EditModel(BakeryShopContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [BindProperty]
        public SanPham SanPhamInput { get; set; }

        [BindProperty]
        public IFormFile? AnhSpFile { get; set; }

        [BindProperty]
        public List<IFormFile>? ThuVienAnhFiles { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();
            
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            SanPhamInput = sanPham;
            LoadDropdowns(sanPham);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (id != SanPhamInput.IdSp) return NotFound();

            ModelState.Clear();
            if (string.IsNullOrWhiteSpace(SanPhamInput.TenSp)) ModelState.AddModelError("SanPhamInput.TenSp", "Vui lòng nhập tên sản phẩm.");

            if (ModelState.IsValid)
            {
                try
                {
                    var spDb = await _context.SanPhams.FindAsync(id);
                    if (spDb == null) return NotFound();

                    spDb.TenSp = SanPhamInput.TenSp;
                    spDb.GiaBan = SanPhamInput.GiaBan;
                    spDb.IdLoaiSp = SanPhamInput.IdLoaiSp;
                    spDb.IdKm = SanPhamInput.IdKm;
                    spDb.IdTh = SanPhamInput.IdTh;
                    spDb.IdNcc = SanPhamInput.IdNcc;
                    spDb.MoTa = SanPhamInput.MoTa;
                    spDb.TinhTrang = SanPhamInput.TinhTrang;
                    spDb.DonVi = string.IsNullOrWhiteSpace(SanPhamInput.DonVi) ? spDb.DonVi : SanPhamInput.DonVi;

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
                            spDb.AnhSp = uploadResult.SecureUrl.ToString();
                        }
                    }

                    if (ThuVienAnhFiles != null && ThuVienAnhFiles.Count > 0)
                    {
                        foreach (var file in ThuVienAnhFiles.Where(f => f.Length > 0))
                        {
                            using (var stream = file.OpenReadStream())
                            {
                                var uploadParams = new ImageUploadParams()
                                {
                                    File = new FileDescription(file.FileName, stream),
                                    Folder = "BakeryShop"
                                };
                                var uploadResult = await cloudinary.UploadAsync(uploadParams);

                                _context.ThuVienAnhs.Add(new ThuVienAnh { IdSp = spDb.IdSp, UrlAnh = uploadResult.SecureUrl.ToString() });
                            }
                        }
                    }

                    _context.Update(spDb);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật thành công!";
                    return RedirectToPage("./Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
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
