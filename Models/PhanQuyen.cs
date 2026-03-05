using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class PhanQuyen
{
    public int IdPq { get; set; }

    public string TenQuyen { get; set; } = null!;

    public virtual ICollection<NguoiDung> NguoiDungs { get; set; } = new List<NguoiDung>();
}
