using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebBanDoNgotV3.Models;

public partial class BakeryShopContext : DbContext
{
    public BakeryShopContext()
    {
    }

    public BakeryShopContext(DbContextOptions<BakeryShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LichSuQuay> LichSuQuays { get; set; } = null!;
    public virtual DbSet<ChiTietHd> ChiTietHds { get; set; }

    public virtual DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }

    public virtual DbSet<DanhGia> DanhGia { get; set; }
    
    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<LoaiSp> LoaiSps { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<PhanQuyen> PhanQuyens { get; set; }

    public virtual DbSet<PhieuNhap> PhieuNhaps { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<ThuVienAnh> ThuVienAnhs { get; set; }

    public virtual DbSet<ThuongHieu> ThuongHieus { get; set; }

    public virtual DbSet<VDoanhThuNgay> VDoanhThuNgays { get; set; }

    public virtual DbSet<VanChuyen> VanChuyens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=BakeryShopDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChiTietHd>(entity =>
        {
            entity.HasKey(e => new { e.IdHd, e.IdSp }).HasName("PK__ChiTietH__DC04FB01CC76E00D");

            entity.ToTable("ChiTietHD", tb => tb.HasTrigger("trg_UpdateStock_AfterInsertOrder"));

            entity.Property(e => e.IdHd).HasColumnName("IdHD");
            entity.Property(e => e.IdSp).HasColumnName("IdSP");
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.IdHdNavigation).WithMany(p => p.ChiTietHds)
                .HasForeignKey(d => d.IdHd)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHD__IdHD__7D439ABD");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.ChiTietHds)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietHD__IdSP__7E37BEF6");
        });

        modelBuilder.Entity<ChiTietPhieuNhap>(entity =>
        {
            entity.HasKey(e => new { e.IdPn, e.IdSp }).HasName("PK__ChiTietP__DC073A0D6748BA31");

            entity.ToTable("ChiTietPhieuNhap", tb => tb.HasTrigger("trg_IncreaseStock_AfterImport"));

            entity.Property(e => e.IdPn).HasColumnName("IdPN");
            entity.Property(e => e.IdSp).HasColumnName("IdSP");
            entity.Property(e => e.GiaNhap).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.IdPnNavigation).WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(d => d.IdPn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietPhi__IdPN__05D8E0BE");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.ChiTietPhieuNhaps)
                .HasForeignKey(d => d.IdSp)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietPhi__IdSP__06CD04F7");
        });

        modelBuilder.Entity<DanhGia>(entity =>
        {
            entity.HasKey(e => e.IdDg).HasName("PK__DanhGia__B77398A59F4E85DE");

            entity.ToTable(tb => tb.HasTrigger("trg_CapNhatSoSao"));

            entity.Property(e => e.IdDg).HasColumnName("IdDG");
            entity.Property(e => e.IdHd).HasColumnName("IdHD");
            entity.Property(e => e.IdSp).HasColumnName("IdSP");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdHdNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.IdHd)
                .HasConstraintName("FK__DanhGia__IdHD__0D7A0286");

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK__DanhGia__IdSP__0B91BA14");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK__DanhGia__IdUser__0C85DE4D");
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.IdTb).HasName("PK_ThongBao");

            entity.ToTable("ThongBao");

            entity.Property(e => e.IdTb).HasColumnName("IdTb");
            entity.Property(e => e.IdUser).HasColumnName("IdUser");
            entity.Property(e => e.TieuDe).HasMaxLength(200);
            entity.Property(e => e.NoiDung).HasMaxLength(500);
            entity.Property(e => e.DaDoc).HasDefaultValue(false);
            entity.Property(e => e.Link).HasMaxLength(255);
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdUserNavigation)
                .WithMany(p => p.ThongBaos)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThongBao_User");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => e.IdGh).HasName("PK__GioHang__B773F20417FE9152");

            entity.ToTable("GioHang");

            entity.Property(e => e.IdGh).HasColumnName("IdGH");
            entity.Property(e => e.IdSp).HasColumnName("IdSP");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoLuong).HasDefaultValue(1);

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK__GioHang__IdSP__72C60C4A");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK__GioHang__IdUser__71D1E811");
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.IdHd).HasName("PK__HoaDon__B773FA29C217E2DC");

            entity.ToTable("HoaDon", tb => tb.HasTrigger("trg_RestoreStock_AfterCancelOrder"));

            entity.Property(e => e.IdHd).HasColumnName("IdHD");
            entity.Property(e => e.DaThanhToan).HasDefaultValue(false);
            entity.Property(e => e.DiaChiNhan).HasMaxLength(255);
            entity.Property(e => e.HoTenNguoiNhan).HasMaxLength(100);
            entity.Property(e => e.IdKm).HasColumnName("IdKM");
            entity.Property(e => e.IdVc).HasColumnName("IdVC");
            entity.Property(e => e.NgayLapHd)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("NgayLapHD");
            entity.Property(e => e.PhuongThucTt)
                .HasMaxLength(50)
                .HasColumnName("PhuongThucTT");
            entity.Property(e => e.SdtnguoiNhan)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDTNguoiNhan");
            entity.Property(e => e.TienVanChuyen).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TinhTrang)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ xử lý");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.IdKmNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.IdKm)
                .HasConstraintName("FK__HoaDon__IdKM__797309D9");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK__HoaDon__IdUser__787EE5A0");

            entity.HasOne(d => d.IdVcNavigation).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.IdVc)
                .HasConstraintName("FK__HoaDon__IdVC__7A672E12");
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.IdKm).HasName("PK__KhuyenMa__B773D1846663F725");

            entity.ToTable("KhuyenMai");

            entity.HasIndex(e => e.MaKm, "UQ__KhuyenMa__2725CF14FDA84FC7").IsUnique();

            entity.Property(e => e.IdKm).HasColumnName("IdKM");
            entity.Property(e => e.GiaTri).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LoaiKm)
                .HasMaxLength(50)
                .HasColumnName("LoaiKM");
            entity.Property(e => e.MaKm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("MaKM");
            entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
            entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
            entity.Property(e => e.TinhTrang).HasDefaultValue(true);
        });

        modelBuilder.Entity<LoaiSp>(entity =>
        {
            entity.HasKey(e => e.IdLoaiSp).HasName("PK__LoaiSP__B41BA51CE5418E0F");

            entity.ToTable("LoaiSP");

            entity.Property(e => e.IdLoaiSp).HasColumnName("IdLoaiSP");
            entity.Property(e => e.DanhMuc).HasMaxLength(100);
            entity.Property(e => e.TenLoai).HasMaxLength(100);
            entity.Property(e => e.TinhTrang).HasDefaultValue(true);
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PK__NguoiDun__B7C9263884AB21F7");

            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.UserName, "UQ__NguoiDun__C9F28456CC9CF1A0").IsUnique();

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.IdPq).HasColumnName("IdPQ");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TinhTrang).HasDefaultValue(true);
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPqNavigation).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.IdPq)
                .HasConstraintName("FK__NguoiDung__IdPQ__5EBF139D");
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.HasKey(e => e.IdNcc).HasName("PK__NhaCungC__0DD249730863F27D");

            entity.ToTable("NhaCungCap");

            entity.Property(e => e.IdNcc).HasColumnName("IdNCC");
            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TenNcc)
                .HasMaxLength(100)
                .HasColumnName("TenNCC");
        });

        modelBuilder.Entity<PhanQuyen>(entity =>
        {
            entity.HasKey(e => e.IdPq).HasName("PK__PhanQuye__B7703B206BA395FD");

            entity.ToTable("PhanQuyen");

            entity.Property(e => e.IdPq).HasColumnName("IdPQ");
            entity.Property(e => e.TenQuyen).HasMaxLength(50);
        });

        modelBuilder.Entity<PhieuNhap>(entity =>
        {
            entity.HasKey(e => e.IdPn).HasName("PK__PhieuNha__B7703B25C2559A6E");

            entity.ToTable("PhieuNhap");

            entity.Property(e => e.IdPn).HasColumnName("IdPN");
            entity.Property(e => e.IdNcc).HasColumnName("IdNCC");
            entity.Property(e => e.NgayNhap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.IdNccNavigation).WithMany(p => p.PhieuNhaps)
                .HasForeignKey(d => d.IdNcc)
                .HasConstraintName("FK__PhieuNhap__IdNCC__02084FDA");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.PhieuNhaps)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK__PhieuNhap__IdUse__02FC7413");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.IdSp).HasName("PK__SanPham__B7701287C275DCE8");

            entity.ToTable("SanPham", tb => tb.HasTrigger("trg_PreventDelete_ActiveProduct"));

            entity.Property(e => e.IdSp).HasColumnName("IdSP");
            entity.Property(e => e.AnhSp).HasColumnName("AnhSP");
            entity.Property(e => e.DonVi).HasMaxLength(50);
            entity.Property(e => e.GiaBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.IdKm).HasColumnName("IdKM");
            entity.Property(e => e.IdLoaiSp).HasColumnName("IdLoaiSP");
            entity.Property(e => e.IdNcc).HasColumnName("IdNCC");
            entity.Property(e => e.IdTh).HasColumnName("IdTH");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoLanMua).HasDefaultValue(0);
            entity.Property(e => e.SoLuongTon).HasDefaultValue(0);
            entity.Property(e => e.SoSaoTrungBinh).HasDefaultValue(0.0);
            entity.Property(e => e.TenSp)
                .HasMaxLength(200)
                .HasColumnName("TenSP");
            entity.Property(e => e.TinhTrang).HasDefaultValue(true);

            entity.HasOne(d => d.IdKmNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdKm)
                .HasConstraintName("FK__SanPham__IdKM__66603565");

            entity.HasOne(d => d.IdLoaiSpNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdLoaiSp)
                .HasConstraintName("FK__SanPham__IdLoaiS__68487DD7");

            entity.HasOne(d => d.IdNccNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdNcc)
                .HasConstraintName("FK__SanPham__IdNCC__693CA210");

            entity.HasOne(d => d.IdThNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.IdTh)
                .HasConstraintName("FK__SanPham__IdTH__6754599E");
        });

        modelBuilder.Entity<ThuVienAnh>(entity =>
        {
            entity.HasKey(e => e.IdAnh).HasName("PK__ThuVienA__0E2BFEE89868151F");

            entity.ToTable("ThuVienAnh");

            entity.Property(e => e.IdSp).HasColumnName("IdSP");
            entity.Property(e => e.LaAnhChinh).HasDefaultValue(false);

            entity.HasOne(d => d.IdSpNavigation).WithMany(p => p.ThuVienAnhs)
                .HasForeignKey(d => d.IdSp)
                .HasConstraintName("FK__ThuVienAnh__IdSP__6D0D32F4");
        });

        modelBuilder.Entity<ThuongHieu>(entity =>
        {
            entity.HasKey(e => e.IdTh).HasName("PK__ThuongHi__B7701ABECF29F7A4");

            entity.ToTable("ThuongHieu");

            entity.Property(e => e.IdTh).HasColumnName("IdTH");
            entity.Property(e => e.AnhTh).HasColumnName("AnhTH");
            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Sdt)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("SDT");
            entity.Property(e => e.TenTh)
                .HasMaxLength(100)
                .HasColumnName("TenTH");
            entity.Property(e => e.TinhTrang).HasDefaultValue(true);
        });

        modelBuilder.Entity<VDoanhThuNgay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_DoanhThuNgay");

            entity.Property(e => e.DoanhThu).HasColumnType("decimal(38, 0)");
        });

        modelBuilder.Entity<VanChuyen>(entity =>
        {
            entity.HasKey(e => e.IdVc).HasName("PK__VanChuye__B7700A774A78DBB9");

            entity.ToTable("VanChuyen");

            entity.Property(e => e.IdVc).HasColumnName("IdVC");
            entity.Property(e => e.GiaCuocMacDinh)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TenDonViVc)
                .HasMaxLength(100)
                .HasColumnName("TenDonViVC");
            entity.Property(e => e.TinhTrang).HasDefaultValue(true);
        });

        modelBuilder.Entity<LichSuQuay>(entity =>
        {
            entity.HasKey(e => e.IdLichSu);

            entity.ToTable("LichSuQuay");

            entity.Property(e => e.NgayQuay)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdKmNavigation)
                .WithMany(p => p.LichSuQuays)
                .HasForeignKey(d => d.IdKm)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LichSuQuay_KhuyenMai");

            entity.HasOne(d => d.IdUserNavigation)
                .WithMany(p => p.LichSuQuays)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LichSuQuay_NguoiDung");
        });
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
