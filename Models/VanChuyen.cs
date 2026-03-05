using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class VanChuyen
{
    public int IdVc { get; set; }

    public string TenDonViVc { get; set; } = null!;

    public bool? TinhTrang { get; set; }

    public decimal? GiaCuocMacDinh { get; set; }

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
}
