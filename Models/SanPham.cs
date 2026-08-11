using System;
using System.Collections.Generic;

namespace WebBanDoNgotV3.Models;

public partial class SanPham
{
    public int IdSp { get; set; }

    public string TenSp { get; set; } = null!;

    public string? AnhSp { get; set; }

    public DateTime? NgayTao { get; set; }

    public string? MoTa { get; set; }

    public bool TinhTrang { get; set; } = true;

    public decimal? GiaBan { get; set; }

    public string? DonVi { get; set; }

    public int? SoLuongTon { get; set; }

    public int? SoLanMua { get; set; }

    public double? SoSaoTrungBinh { get; set; }

    public int?  IdKm { get; set; }

    public int? IdTh { get; set; }

    public int? IdLoaiSp { get; set; }

    public int? IdNcc { get; set; }

    public virtual ICollection<ChiTietHd> ChiTietHds { get; set; } = new List<ChiTietHd>();

    public virtual ICollection<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; } = new List<ChiTietPhieuNhap>();

    public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual KhuyenMai? IdKmNavigation { get; set; }

    public virtual LoaiSp? IdLoaiSpNavigation { get; set; }

    public virtual NhaCungCap? IdNccNavigation { get; set; }

    public virtual ThuongHieu? IdThNavigation { get; set; }

    public virtual ICollection<ThuVienAnh> ThuVienAnhs { get; set; } = new List<ThuVienAnh>();

    public decimal GiaSauKhuyenMai
    {
        get
        {
            var giaGoc = GiaBan ?? 0;
            if (IdKmNavigation != null && IdKmNavigation.GiaTri > 0)
            {
                if (IdKmNavigation.LoaiKm == true)
                {
                    var giaSauGiam = giaGoc - (decimal)IdKmNavigation.GiaTri;
                    return giaSauGiam < 0 ? 0 : giaSauGiam;
                }
                else
                {
                    var giaSauGiam = giaGoc * (100 - (decimal)IdKmNavigation.GiaTri) / 100;
                    return giaSauGiam < 0 ? 0 : giaSauGiam;
                }
            }
            return giaGoc;
        }
    }
}
