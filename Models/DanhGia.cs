using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class DanhGia
{
    public int IdDg { get; set; }

    public int? IdSp { get; set; }

    public int? IdUser { get; set; }

    public int? IdHd { get; set; }

    public int? SoSao { get; set; }

    public string? BinhLuan { get; set; }
    public DateTime? NgayDanhGia { get; set; }

    public string? PhanLoaiAi { get; set; }

    public string? PhanHoi { get; set; }

    public virtual HoaDon? IdHdNavigation { get; set; }

    public virtual SanPham? IdSpNavigation { get; set; }

    public virtual NguoiDung? IdUserNavigation { get; set; }
}
