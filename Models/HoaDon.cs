using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class HoaDon
{
    public int IdHd { get; set; }

    public DateTime? NgayLapHd { get; set; }

    public decimal? TongTien { get; set; }

    public int? IdUser { get; set; }

    public int? IdKm { get; set; }

    public string? HoTenNguoiNhan { get; set; }

    public string? SdtnguoiNhan { get; set; }

    public string? DiaChiNhan { get; set; }

    public string? TinhTrang { get; set; }

    public int? IdVc { get; set; }

    public string? PhuongThucTt { get; set; }

    public bool? DaThanhToan { get; set; }

    public decimal? TienVanChuyen { get; set; }

    public virtual ICollection<ChiTietHd> ChiTietHds { get; set; } = new List<ChiTietHd>();

    public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();

    public virtual KhuyenMai? IdKmNavigation { get; set; }

    public virtual NguoiDung? IdUserNavigation { get; set; }

    public virtual VanChuyen? IdVcNavigation { get; set; }
}
