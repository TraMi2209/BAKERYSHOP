using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;
using WebBanDoNgotV3.Services.Patterns.Builder;
using WebBanDoNgotV3.Services.Patterns.Decorator;
using WebBanDoNgotV3.Services.Patterns.Factory;
using WebBanDoNgotV3.Services.Patterns.Observer;
using WebBanDoNgotV3.Services.Patterns.Singleton;
using WebBanDoNgotV3.Services.Patterns.State;

namespace WebBanDoNgotV3.Services.Patterns.Facade
{
    /// <summary>
    /// Kết quả trả về từ CheckoutFacade.
    /// </summary>
    public class CheckoutResult
    {
        public bool Success { get; set; }
        public int? OrderId { get; set; }
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// Facade Pattern:
    /// Gom toàn bộ logic checkout phức tạp (validate giỏ hàng, tính giá, áp mã KM,
    /// tạo đơn, xóa giỏ hàng, ghi log, thông báo) vào 1 class duy nhất.
    /// Controller/Page chỉ cần gọi 1 method ProcessCheckoutAsync() là xong.
    /// 
    /// Facade này kết hợp sử dụng:
    /// - Factory + Strategy Pattern → chọn chiến lược giảm giá + thanh toán
    /// - State Pattern → khởi tạo trạng thái đơn hàng
    /// - Decorator Pattern → tính phí vận chuyển
    /// - Builder Pattern → xây dựng đối tượng HoaDon
    /// - Singleton Pattern → ghi log sự kiện
    /// - Observer Pattern → thông báo cho các observer
    /// </summary>
    public class CheckoutFacade
    {
        private readonly BakeryShopContext _context;
        private readonly OrderSubject _orderSubject;

        public CheckoutFacade(BakeryShopContext context, OrderSubject orderSubject)
        {
            _context = context;
            _orderSubject = orderSubject;
        }

        /// <summary>
        /// Xử lý toàn bộ quy trình checkout trong 1 method duy nhất.
        /// </summary>
        public async Task<CheckoutResult> ProcessCheckoutAsync(
            int userId,
            string hoTen,
            string sdt,
            string diaChi,
            string phuongThucTt,
            string? maKhuyenMai,
            string? ghiChu)
        {
            // ── Bước 1: Lấy giỏ hàng ──────────────────────────────────────────
            var gioHang = await _context.GioHangs
                .Include(g => g.IdSpNavigation)
                .ThenInclude(sp => sp.IdKmNavigation)
                .Where(g => g.IdUser == userId)
                .ToListAsync();

            if (!gioHang.Any())
            {
                return new CheckoutResult { Success = false, ErrorMessage = "Giỏ hàng trống!" };
            }

            // ── Bước 2: Tính tổng tiền sản phẩm + validate tồn kho ────────────
            decimal tongTienSanPham = 0;
            var listChiTiet = new List<ChiTietHd>();

            foreach (var item in gioHang)
            {
                if (item.IdSpNavigation != null)
                {
                    if (item.SoLuong <= 0 || item.SoLuong > (item.IdSpNavigation.SoLuongTon ?? 0))
                    {
                        return new CheckoutResult
                        {
                            Success = false,
                            ErrorMessage = $"Sản phẩm {item.IdSpNavigation.TenSp} không đủ số lượng hoặc số lượng không hợp lệ."
                        };
                    }

                    decimal giaBan = item.IdSpNavigation.GiaSauKhuyenMai;
                    tongTienSanPham += giaBan * (item.SoLuong ?? 0);

                    var existingDetail = listChiTiet.FirstOrDefault(c => c.IdSp == item.IdSpNavigation.IdSp);
                    if (existingDetail != null)
                    {
                        existingDetail.SoLuong += item.SoLuong;
                    }
                    else
                    {
                        listChiTiet.Add(new ChiTietHd
                        {
                            IdSp = item.IdSpNavigation.IdSp,
                            SoLuong = item.SoLuong,
                            GiaBan = giaBan,
                            GhiChu = ghiChu
                        });
                    }
                }
            }

            // ── Bước 3: Áp dụng mã khuyến mãi (Factory + Strategy Pattern) ────
            int? idKmDonHang = null;
            decimal tongTienSauKM = tongTienSanPham;

            if (!string.IsNullOrEmpty(maKhuyenMai))
            {
                var promo = await _context.KhuyenMais.FirstOrDefaultAsync(k => k.MaKm == maKhuyenMai);
                if (promo != null && (!promo.NgayKetThuc.HasValue || promo.NgayKetThuc.Value >= DateTime.Now))
                {
                    idKmDonHang = promo.IdKm;

                    // Factory + Strategy Pattern
                    var discountStrategy = DiscountFactory.Create(promo.LoaiKm);
                    tongTienSauKM = discountStrategy.CalculateDiscount(tongTienSanPham, (decimal)(promo.GiaTri ?? 0));

                    if (tongTienSauKM < 0) tongTienSauKM = 0;
                    ghiChu = $"[Áp dụng mã KM: {maKhuyenMai}] " + (ghiChu ?? "");
                }
            }

            // ── Bước 4: Decorator Pattern — Tính phí vận chuyển ────────────────
            IOrderPriceCalculator calculator = new BaseOrderCalculator();
            // Mặc định cộng phí vận chuyển 30,000đ
            calculator = new ShippingFeeDecorator(calculator, 30000m);

            decimal tongTienFinal = calculator.CalculateTotal(tongTienSauKM);
            decimal phiVanChuyen = tongTienFinal - tongTienSauKM;

            // ── Bước 5: State Pattern — Khởi tạo trạng thái đơn hàng ──────────
            var orderContext = new OrderContext(new PendingOrderState());

            // ── Bước 6: Builder Pattern — Xây dựng đối tượng HoaDon ────────────
            var hoadon = new OrderBuilder()
                .SetCustomerInfo(userId, hoTen, sdt, diaChi)
                .SetPromotion(idKmDonHang)
                .SetTotalAmount(tongTienFinal)
                .SetPaymentMethod(phuongThucTt)
                .SetStatus(orderContext.GetStatusName())
                .SetShippingFee(phiVanChuyen)
                .Build();

            // ── Bước 7: Lưu vào Database (Transaction) ────────────────────────
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.HoaDons.Add(hoadon);
                await _context.SaveChangesAsync();

                foreach (var cthd in listChiTiet)
                {
                    cthd.IdHd = hoadon.IdHd;
                    _context.ChiTietHds.Add(cthd);
                }

                _context.GioHangs.RemoveRange(gioHang);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // ── Bước 8: Singleton Pattern — Ghi log ────────────────────────
                OrderLoggerService.Instance.Log(
                    $"[Checkout] Đơn hàng #{hoadon.IdHd} được tạo bởi User #{userId}, tổng tiền: {tongTienFinal:N0}đ, PTTT: {phuongThucTt}");

                // ── Bước 9: Observer Pattern — Thông báo ───────────────────────
                _orderSubject.Notify(hoadon.IdHd, "Chờ xác nhận", userId);
                await _context.SaveChangesAsync(); // Lưu notification từ Observer

                return new CheckoutResult { Success = true, OrderId = hoadon.IdHd };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new CheckoutResult
                {
                    Success = false,
                    ErrorMessage = "Có lỗi xảy ra trong quá trình đặt hàng: " + (ex.InnerException?.Message ?? ex.Message)
                };
            }
        }
    }
}
