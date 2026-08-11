using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Builder
{
    /// <summary>
    /// Builder Pattern — Interface:
    /// Định nghĩa các bước xây dựng đối tượng HoaDon (đơn hàng) phức tạp.
    /// Sử dụng Fluent API (method chaining) để code dễ đọc hơn.
    /// </summary>
    public interface IOrderBuilder
    {
        IOrderBuilder SetCustomerInfo(int userId, string hoTen, string sdt, string diaChi);
        IOrderBuilder SetPromotion(int? idKm);
        IOrderBuilder SetTotalAmount(decimal tongTien);
        IOrderBuilder SetPaymentMethod(string phuongThuc);
        IOrderBuilder SetStatus(string tinhTrang);
        IOrderBuilder SetShippingFee(decimal? tienVanChuyen);
        HoaDon Build();
    }

    /// <summary>
    /// Builder Pattern — Concrete Builder:
    /// Triển khai các bước xây dựng HoaDon theo từng bước riêng biệt.
    /// Thay vì khởi tạo new HoaDon { prop1 = ..., prop2 = ..., ... } dài dòng,
    /// ta dùng: new OrderBuilder().SetCustomerInfo(...).SetPayment(...).Build();
    /// </summary>
    public class OrderBuilder : IOrderBuilder
    {
        private readonly HoaDon _order;

        public OrderBuilder()
        {
            _order = new HoaDon
            {
                NgayLapHd = DateTime.Now,
                DaThanhToan = false
            };
        }

        public IOrderBuilder SetCustomerInfo(int userId, string hoTen, string sdt, string diaChi)
        {
            _order.IdUser = userId;
            _order.HoTenNguoiNhan = hoTen;
            _order.SdtnguoiNhan = sdt;
            _order.DiaChiNhan = diaChi;
            return this;
        }

        public IOrderBuilder SetPromotion(int? idKm)
        {
            _order.IdKm = idKm;
            return this;
        }

        public IOrderBuilder SetTotalAmount(decimal tongTien)
        {
            _order.TongTien = tongTien;
            return this;
        }

        public IOrderBuilder SetPaymentMethod(string phuongThuc)
        {
            _order.PhuongThucTt = phuongThuc;
            return this;
        }

        public IOrderBuilder SetStatus(string tinhTrang)
        {
            _order.TinhTrang = tinhTrang;
            return this;
        }

        public IOrderBuilder SetShippingFee(decimal? tienVanChuyen)
        {
            _order.TienVanChuyen = tienVanChuyen;
            return this;
        }

        /// <summary>
        /// Hoàn tất quá trình xây dựng và trả về đối tượng HoaDon hoàn chỉnh.
        /// </summary>
        public HoaDon Build()
        {
            // Validation cơ bản trước khi trả về
            if (_order.IdUser == null || _order.IdUser == 0)
                throw new InvalidOperationException("Đơn hàng phải có thông tin người dùng (UserId)!");

            if (string.IsNullOrEmpty(_order.HoTenNguoiNhan))
                throw new InvalidOperationException("Đơn hàng phải có tên người nhận!");

            if (string.IsNullOrEmpty(_order.DiaChiNhan))
                throw new InvalidOperationException("Đơn hàng phải có địa chỉ nhận hàng!");

            return _order;
        }
    }
}
