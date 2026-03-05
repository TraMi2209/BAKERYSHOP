using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class VDoanhThuNgay
{
    public DateOnly? Ngay { get; set; }

    public int? SoDonHang { get; set; }

    public decimal? DoanhThu { get; set; }
}
