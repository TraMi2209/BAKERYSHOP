using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class NguoiDung
{
    public int IdUser { get; set; }

    public int? IdPq { get; set; }

    public string? HoTen { get; set; }

    public string? Avatar    { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string? DiaChi { get; set; }

    public string? Sdt { get; set; }

    public string? Email { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool TinhTrang { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? ResetToken { get; set; } // Mã xác thực (Token)
    public DateTime? ResetTokenExpiry { get; set; } // Thời hạn của mã

    // 2 Cột mới thêm
    public int? LuotQuay { get; set; } = 0;
    public DateTime? NgayDiemDanh { get; set; }

    // Liên kết 1-nhiều với bảng LichSuQuay
    public virtual ICollection<LichSuQuay> LichSuQuays { get; set; } = new List<LichSuQuay>();
    public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();
    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual PhanQuyen? IdPqNavigation { get; set; }

    public virtual ICollection<PhieuNhap> PhieuNhaps { get; set; } = new List<PhieuNhap>();
}
