using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class KhuyenMai
{
    public int IdKm { get; set; }

    public string MaKm { get; set; } = null!;

    public bool LoaiKm { get; set; }

    public DateTime? NgayBatDau { get; set; }

    public DateTime? NgayKetThuc { get; set; }

    public decimal? GiaTri { get; set; }

    public string? ChiTiet { get; set; }

    public bool? TinhTrang { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();

    // Liên kết 1-nhiều với bảng LichSuQuay
    public virtual ICollection<LichSuQuay> LichSuQuays { get; set; } = new List<LichSuQuay>();
}
