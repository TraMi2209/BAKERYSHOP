using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class GioHang
{
    public int IdGh { get; set; }

    public int? IdUser { get; set; }

    public int? IdSp { get; set; }

    public int? SoLuong { get; set; }

    public string? GhiChu { get; set; }

    public DateTime? NgayThem { get; set; }

    public virtual SanPham? IdSpNavigation { get; set; }

    public virtual NguoiDung? IdUserNavigation { get; set; }
}
