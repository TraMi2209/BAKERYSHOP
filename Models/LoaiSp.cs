using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class LoaiSp
{
    public int IdLoaiSp { get; set; }

    public string TenLoai { get; set; } = null!;

    public string? DanhMuc { get; set; }

    public bool TinhTrang { get; set; }

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
