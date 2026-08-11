using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class ThongBao
{
    public int IdTb { get; set; }

    public int IdUser { get; set; }

    public string TieuDe { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public DateTime? NgayTao { get; set; }

    public bool? DaDoc { get; set; }

    public string? Link { get; set; }

    public virtual NguoiDung IdUserNavigation { get; set; } = null!;
}
