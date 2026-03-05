using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class PhieuNhap
{
    public int IdPn { get; set; }

    public int? IdNcc { get; set; }

    public int? IdUser { get; set; }

    public DateTime? NgayNhap { get; set; }

    public decimal? TongTien { get; set; }

    public string? GhiChu { get; set; }

    public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();

    public virtual NhaCungCap? IdNccNavigation { get; set; }

    public virtual NguoiDung? IdUserNavigation { get; set; }
}
