using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using System.Security.Claims;

namespace WebBanDoNgotV3.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PhieuNhapsController : Controller
    {
        private readonly BakeryShopContext _context;

        public PhieuNhapsController(BakeryShopContext context)
        {
            _context = context;
        }

        // 1. Danh sách lịch sử nhập hàng
        public async Task<IActionResult> Index()
        {
            var list = await _context.PhieuNhaps
                .Include(p => p.IdNccNavigation)
                .Include(p => p.IdUserNavigation)
                .OrderByDescending(p => p.NgayNhap)
                .ToListAsync();
            return View(list);
        }

        // 2. Xem chi tiết 1 phiếu nhập
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var phieuNhap = await _context.PhieuNhaps
                .Include(p => p.IdNccNavigation)
                .Include(p => p.IdUserNavigation)
                .Include(p => p.ChiTietPhieuNhaps)
                    .ThenInclude(ct => ct.IdSpNavigation)
                .FirstOrDefaultAsync(m => m.IdPn == id);

            if (phieuNhap == null) return NotFound();

            return View(phieuNhap);
        }

        // 3. Giao diện Tạo phiếu nhập
        public IActionResult Create()
        {
            ViewData["IdNcc"] = new SelectList(_context.NhaCungCaps, "IdNcc", "TenNcc");

            // [MỚI] Lấy danh sách Thương hiệu để làm bộ lọc
            ViewBag.ListThuongHieu = _context.ThuongHieus
                .Select(x => new { x.IdTh, x.TenTh })
                .ToList();

            // [CẬP NHẬT] Lấy IdTh kèm theo sản phẩm để JS biết đường lọc
            ViewBag.ListSanPhams = _context.SanPhams
                .Select(x => new { x.IdSp, x.TenSp, x.IdTh }) // Thêm IdTh vào đây
                .ToList();

            return View();
        }

        // 4. Xử lý Lưu Phiếu Nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int IdNcc, List<int> IdSp, List<int> SoLuong, List<decimal> GiaNhap)
        {
            if (IdSp == null || IdSp.Count == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất 1 sản phẩm.");
                return Create();
            }

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    // A. Tạo Phiếu Nhập
                    var phieuNhap = new PhieuNhap
                    {
                        IdNcc = IdNcc,
                        NgayNhap = DateTime.Now,
                        IdUser = int.Parse(User.FindFirst("IdUser")?.Value ?? "1"),
                        TongTien = 0
                    };

                    _context.Add(phieuNhap);
                    await _context.SaveChangesAsync();

                    decimal tongTien = 0;

                    // B. Lưu Chi Tiết & Cộng Kho
                    for (int i = 0; i < IdSp.Count; i++)
                    {
                        int idSanPham = IdSp[i];
                        int slNhap = SoLuong[i];
                        decimal gia = GiaNhap[i];

                        var chiTiet = new ChiTietPhieuNhap
                        {
                            IdPn = phieuNhap.IdPn,
                            IdSp = idSanPham,
                            SoLuong = slNhap,
                            GiaNhap = gia
                        };
                        _context.Add(chiTiet);

                        var sanPham = await _context.SanPhams.FindAsync(idSanPham);
                        if (sanPham != null)
                        {
                            sanPham.SoLuongTon = (sanPham.SoLuongTon ?? 0) + slNhap;
                            _context.Update(sanPham);
                        }

                        tongTien += (slNhap * gia);
                    }

                    // C. Cập nhật Tổng tiền
                    phieuNhap.TongTien = tongTien;
                    _context.Update(phieuNhap);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Lỗi nhập hàng: " + ex.Message);
                    return Create();
                }
            }
        }
    }
}