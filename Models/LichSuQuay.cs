using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanDoNgotV3.Models
{
    public partial class LichSuQuay
    {
        [Key]
        public int IdLichSu { get; set; }

        public int IdUser { get; set; }

        public int IdKm { get; set; }

        public DateTime NgayQuay { get; set; }

        // Khóa ngoại liên kết tới bảng NguoiDung
        [ForeignKey("IdUser")]
        public virtual NguoiDung IdUserNavigation { get; set; } = null!;

        // Khóa ngoại liên kết tới bảng KhuyenMai
        [ForeignKey("IdKm")]
        public virtual KhuyenMai IdKmNavigation { get; set; } = null!;
    }
}