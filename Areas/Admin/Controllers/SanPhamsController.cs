using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using System.IO;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SanPhamsController : Controller
    {
        private readonly BakeryShopContext _context;

        public SanPhamsController(BakeryShopContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sanPhams = _context.SanPhams
                .Include(s => s.IdKmNavigation)
                .Include(s => s.IdLoaiSpNavigation)
                .Include(s => s.IdNccNavigation)
                .Include(s => s.IdThNavigation)
                .OrderByDescending(s => s.NgayTao);
            return View(await sanPhams.ToListAsync());
        }

        // ==========================================
        // THÊM MỚI SẢN PHẨM
        // ==========================================
        public IActionResult Create()
        {
            LoadDropdowns();
            return View(new SanPham { TinhTrang = true, SoLuongTon = 0, DonVi = "Cái" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham sanPham, IFormFile? AnhSpFile, List<IFormFile>? ThuVienAnhFiles)
        {
            // BƯỚC 1: XÓA SẠCH VALIDATE TỰ ĐỘNG (NGUỒN GỐC GÂY LỖI)
            ModelState.Clear();

            // BƯỚC 2: TỰ KIỂM TRA LỖI
            if (string.IsNullOrWhiteSpace(sanPham.TenSp)) ModelState.AddModelError("TenSp", "Vui lòng nhập tên sản phẩm.");
            if (sanPham.GiaBan == null || sanPham.GiaBan < 0) ModelState.AddModelError("GiaBan", "Giá bán không hợp lệ.");

            if (ModelState.IsValid)
            {
                try
                {
                    // Chuẩn bị dữ liệu mặc định
                    sanPham.NgayTao = DateTime.Now;
                    sanPham.SoLanMua = 0;
                    sanPham.DonVi = string.IsNullOrWhiteSpace(sanPham.DonVi) ? "Cái" : sanPham.DonVi;
                    sanPham.SoLuongTon = 0; // Mặc định = 0, chỉ tăng qua Nhập hàng

                    // Lưu ảnh chính
                    if (AnhSpFile != null && AnhSpFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AnhSpFile.FileName);
                        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", fileName);
                        using (var stream = new FileStream(path, FileMode.Create)) { await AnhSpFile.CopyToAsync(stream); }
                        sanPham.AnhSp = "/images/products/" + fileName;
                    }
                    else { sanPham.AnhSp = "/images/no-image.png"; }

                    // Lưu vào Database
                    _context.SanPhams.Add(sanPham);
                    await _context.SaveChangesAsync(); // Lấy được ID sản phẩm

                    // Lưu ảnh phụ
                    if (ThuVienAnhFiles != null && ThuVienAnhFiles.Count > 0)
                    {
                        foreach (var file in ThuVienAnhFiles)
                        {
                            if (file.Length > 0)
                            {
                                var tvaFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                                var tvaPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", tvaFileName);
                                using (var stream = new FileStream(tvaPath, FileMode.Create)) { await file.CopyToAsync(stream); }

                                _context.ThuVienAnhs.Add(new ThuVienAnh { IdSp = sanPham.IdSp, UrlAnh = "/images/products/" + tvaFileName });
                            }
                        }
                        await _context.SaveChangesAsync();
                    }

                    TempData["SuccessMessage"] = "Thêm thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu Database: " + ex.Message);
                }
            }

            LoadDropdowns(sanPham);
            return View(sanPham);
        }

        // ==========================================
        // SỬA SẢN PHẨM
        // ==========================================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            LoadDropdowns(sanPham);
            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham sanPham, IFormFile? AnhSpFile, List<IFormFile>? ThuVienAnhFiles)
        {
            if (id != sanPham.IdSp) return NotFound();

            // Xóa validate tự động
            ModelState.Clear();
            if (string.IsNullOrWhiteSpace(sanPham.TenSp)) ModelState.AddModelError("TenSp", "Vui lòng nhập tên sản phẩm.");

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy SP cũ từ DB
                    var spDb = await _context.SanPhams.FindAsync(id);
                    if (spDb == null) return NotFound();

                    // Cập nhật giá trị
                    spDb.TenSp = sanPham.TenSp;
                    spDb.GiaBan = sanPham.GiaBan;
                    spDb.IdLoaiSp = sanPham.IdLoaiSp;
                    spDb.IdKm = sanPham.IdKm;
                    spDb.IdTh = sanPham.IdTh;
                    spDb.IdNcc = sanPham.IdNcc;
                    spDb.MoTa = sanPham.MoTa;
                    spDb.TinhTrang = sanPham.TinhTrang;
                    // SoLuongTon: KHÔNG cho sửa trực tiếp, chỉ thay đổi qua Nhập hàng (PhieuNhap)
                    spDb.DonVi = string.IsNullOrWhiteSpace(sanPham.DonVi) ? spDb.DonVi : sanPham.DonVi;

                    // Cập nhật ảnh chính
                    if (AnhSpFile != null && AnhSpFile.Length > 0)
                    {
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AnhSpFile.FileName);
                        var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", fileName);
                        using (var stream = new FileStream(path, FileMode.Create)) { await AnhSpFile.CopyToAsync(stream); }
                        spDb.AnhSp = "/images/products/" + fileName;
                    }

                    // Thêm ảnh phụ mới
                    if (ThuVienAnhFiles != null && ThuVienAnhFiles.Count > 0)
                    {
                        foreach (var file in ThuVienAnhFiles.Where(f => f.Length > 0))
                        {
                            var tvaFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            var tvaPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products", tvaFileName);
                            using (var stream = new FileStream(tvaPath, FileMode.Create)) { await file.CopyToAsync(stream); }
                            _context.ThuVienAnhs.Add(new ThuVienAnh { IdSp = spDb.IdSp, UrlAnh = "/images/products/" + tvaFileName });
                        }
                    }

                    _context.Update(spDb);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi cập nhật: " + ex.Message);
                }
            }

            LoadDropdowns(sanPham);
            return View(sanPham);
        }

        // ==========================================
        // XÓA MỀM VÀ HÀM PHỤ TRỢ
        // ==========================================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var sanPham = await _context.SanPhams.Include(s => s.IdLoaiSpNavigation).FirstOrDefaultAsync(m => m.IdSp == id);
            return sanPham == null ? NotFound() : View(sanPham);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                sanPham.TinhTrang = false; // Xóa mềm
                _context.Update(sanPham);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns(SanPham sp = null)
        {
            // Fix triệt để lỗi Nhà Cung Cấp không có TinhTrang
            ViewData["IdKm"] = new SelectList(_context.KhuyenMais.Where(k => k.TinhTrang == true), "IdKm", "MaKm", sp?.IdKm);
            ViewData["IdLoaiSp"] = new SelectList(_context.LoaiSps.Where(l => l.TinhTrang == true), "IdLoaiSp", "TenLoai", sp?.IdLoaiSp);
            ViewData["IdNcc"] = new SelectList(_context.NhaCungCaps, "IdNcc", "TenNcc", sp?.IdNcc);
            ViewData["IdTh"] = new SelectList(_context.ThuongHieus.Where(t => t.TinhTrang == true), "IdTh", "TenTh", sp?.IdTh);
        }
    }
}