using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThuongHieusController : Controller
    {
        private readonly BakeryShopContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public ThuongHieusController(BakeryShopContext context, IConfiguration configuration, IMemoryCache cache)
        {
            _context = context;
            _configuration = configuration;
            _cache = cache;
        }

        public async Task<IActionResult> Index() => View(await _context.ThuongHieus.ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ThuongHieu thuongHieu, IFormFile? AnhFile)
        {
            if (ModelState.IsValid)
            {
                if (AnhFile != null && AnhFile.Length > 0)
                {
                    var cloudinaryAccount = new Account(
                        _configuration["Cloudinary:CloudName"],
                        _configuration["Cloudinary:ApiKey"],
                        _configuration["Cloudinary:ApiSecret"]
                    );
                    CloudinaryDotNet.Cloudinary cloudinary = new CloudinaryDotNet.Cloudinary(cloudinaryAccount);
                    using (var stream = AnhFile.OpenReadStream())
                    {
                        var uploadParams = new ImageUploadParams()
                        {
                            File = new FileDescription(AnhFile.FileName, stream),
                            Folder = "BakeryShop"
                        };
                        var uploadResult = await cloudinary.UploadAsync(uploadParams);
                        thuongHieu.AnhTh = uploadResult.SecureUrl.ToString();
                    }
                }

                _context.Add(thuongHieu);
                await _context.SaveChangesAsync();
                _cache.Remove("ActiveBrands");
                return RedirectToAction(nameof(Index));
            }
            return View(thuongHieu);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var thuongHieu = await _context.ThuongHieus.FindAsync(id);
            if (thuongHieu == null) return NotFound();
            return View(thuongHieu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ThuongHieu thuongHieu, IFormFile? AnhFile)
        {
            if (id != thuongHieu.IdTh) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var thienTai = await _context.ThuongHieus.FindAsync(id);
                    if (thienTai == null) return NotFound();

                    thienTai.TenTh = thuongHieu.TenTh;
                    thienTai.Sdt = thuongHieu.Sdt;
                    thienTai.DiaChi = thuongHieu.DiaChi;
                    thienTai.GhiChu = thuongHieu.GhiChu;
                    thienTai.TinhTrang = thuongHieu.TinhTrang;

                    if (AnhFile != null && AnhFile.Length > 0)
                    {
                        var cloudinaryAccount = new Account(
                            _configuration["Cloudinary:CloudName"],
                            _configuration["Cloudinary:ApiKey"],
                            _configuration["Cloudinary:ApiSecret"]
                        );
                        CloudinaryDotNet.Cloudinary cloudinary = new CloudinaryDotNet.Cloudinary(cloudinaryAccount);
                        using (var stream = AnhFile.OpenReadStream())
                        {
                            var uploadParams = new ImageUploadParams()
                            {
                                File = new FileDescription(AnhFile.FileName, stream),
                                Folder = "BakeryShop"
                            };
                            var uploadResult = await cloudinary.UploadAsync(uploadParams);
                            thienTai.AnhTh = uploadResult.SecureUrl.ToString();
                        }
                    }

                    _context.Update(thienTai);
                    await _context.SaveChangesAsync();
                    _cache.Remove("ActiveBrands");
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ThuongHieus.Any(e => e.IdTh == id)) return NotFound();
                    else throw;
                }
            }
            return View(thuongHieu);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            var th = await _context.ThuongHieus.FindAsync(id);
            if (th != null) 
            { 
                _context.ThuongHieus.Remove(th); 
                await _context.SaveChangesAsync(); 
                _cache.Remove("ActiveBrands");
            }
            return RedirectToAction(nameof(Index));
        }
    }
}