using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class ThuVienAnh
{
    public int IdAnh { get; set; }

    public int? IdSp { get; set; }

    public string? UrlAnh { get; set; }

    public bool? LaAnhChinh { get; set; }

    public virtual SanPham? IdSpNavigation { get; set; }
}
