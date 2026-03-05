using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class ThuongHieu
{
    public int IdTh { get; set; }

    public string TenTh { get; set; } = null!;

    public string? AnhTh { get; set; }

    public string? Sdt { get; set; }

    public string? DiaChi { get; set; }

    public string? GhiChu { get; set; }

    public bool TinhTrang { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
