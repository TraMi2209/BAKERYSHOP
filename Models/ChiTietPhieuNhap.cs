using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class ChiTietPhieuNhap
{
    public int IdPn { get; set; }

    public int IdSp { get; set; }

    public int? SoLuong { get; set; }

    public decimal? GiaNhap { get; set; }

    public virtual PhieuNhap IdPnNavigation { get; set; } = null!;

    public virtual SanPham IdSpNavigation { get; set; } = null!;
}
