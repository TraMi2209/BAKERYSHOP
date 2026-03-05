using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class ChiTietHd
{
    public int IdHd { get; set; }

    public int IdSp { get; set; }

    public int? SoLuong { get; set; }

    public decimal? GiaBan { get; set; }

    public string? GhiChu { get; set; }

    public virtual HoaDon IdHdNavigation { get; set; } = null!;

    public virtual SanPham IdSpNavigation { get; set; } = null!;
}
