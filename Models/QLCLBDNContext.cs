using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

public partial class QLCLBDNContext : DbContext
{
    public QLCLBDNContext()
    {
    }

    public QLCLBDNContext(DbContextOptions<QLCLBDNContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BinhLuanThongBao> BinhLuanThongBaos { get; set; }

    public virtual DbSet<CLB> CLBs { get; set; }

    public virtual DbSet<DoiNhom> DoiNhoms { get; set; }

    public virtual DbSet<NhaTaiTro> NhaTaiTros { get; set; }

    public virtual DbSet<SuKien> SuKiens { get; set; }

    public virtual DbSet<TaiKhoanNguoiDung> TaiKhoanNguoiDungs { get; set; }

    public virtual DbSet<TaiTroSuKien> TaiTroSuKiens { get; set; }

    public virtual DbSet<ThamDuSuKien> ThamDuSuKiens { get; set; }

    public virtual DbSet<ThamGiaCLB> ThamGiaCLBs { get; set; }

    public virtual DbSet<ThanhVien> ThanhViens { get; set; }

    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=laphuthu\\SQL2022DEV;Database=QL_CLB_DN;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BinhLuanThongBao>(entity =>
        {
            entity.HasKey(e => e.MaBL).HasName("PK__BinhLuan__272475AF03FE65B3");

            entity.Property(e => e.MaBL).IsFixedLength();
            entity.Property(e => e.MaSV).IsFixedLength();
            entity.Property(e => e.MaTB).IsFixedLength();
            entity.Property(e => e.NgayBinhLuan).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MaSVNavigation).WithMany(p => p.BinhLuanThongBaos).HasConstraintName("FK__BinhLuanTh__MaSV__40058253");

            entity.HasOne(d => d.MaTBNavigation).WithMany(p => p.BinhLuanThongBaos).HasConstraintName("FK__BinhLuanTh__MaTB__3F115E1A");
        });

        modelBuilder.Entity<CLB>(entity =>
        {
            entity.HasKey(e => e.MaCLB).HasName("PK__CLB__3DCE03695001E8DA");

            entity.Property(e => e.MaCLB).IsFixedLength();
            entity.Property(e => e.NgayThanhLap).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<DoiNhom>(entity =>
        {
            entity.HasKey(e => e.MaDoi).HasName("PK__DoiNhom__3D89F553BA6DC204");

            entity.Property(e => e.MaDoi).IsFixedLength();
            entity.Property(e => e.MaCLB).IsFixedLength();

            entity.HasOne(d => d.MaCLBNavigation).WithMany(p => p.DoiNhoms).HasConstraintName("FK__DoiNhom__MaCLB__1EA48E88");
        });

        modelBuilder.Entity<NhaTaiTro>(entity =>
        {
            entity.HasKey(e => e.MaNTT).HasName("PK__NhaTaiTr__3A1BD3F5D018BE7B");

            entity.Property(e => e.MaNTT).IsFixedLength();
            entity.Property(e => e.SDT).IsFixedLength();
        });

        modelBuilder.Entity<SuKien>(entity =>
        {
            entity.HasKey(e => e.MaSK).HasName("PK__SuKien__272508110B91FB87");

            entity.Property(e => e.MaSK).IsFixedLength();
            entity.Property(e => e.MaCLB).IsFixedLength();

            entity.HasOne(d => d.MaCLBNavigation).WithMany(p => p.SuKiens).HasConstraintName("FK__SuKien__MaCLB__2A164134");
        });

        modelBuilder.Entity<TaiKhoanNguoiDung>(entity =>
        {
            entity.HasKey(e => e.TenDangNhap).HasName("PK__TaiKhoan__55F68FC14ABDB7AA");

            entity.Property(e => e.MaSV).IsFixedLength();

            entity.HasOne(d => d.MaSVNavigation).WithMany(p => p.TaiKhoanNguoiDungs).HasConstraintName("FK__TaiKhoanNg__MaSV__31B762FC");
        });

        modelBuilder.Entity<TaiTroSuKien>(entity =>
        {
            entity.HasKey(e => new { e.MaNTT, e.MaSK }).HasName("PK__TaiTroSu__386983747943146F");

            entity.Property(e => e.MaNTT).IsFixedLength();
            entity.Property(e => e.MaSK).IsFixedLength();

            entity.HasOne(d => d.MaNTTNavigation).WithMany(p => p.TaiTroSuKiens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TaiTroSuK__MaNTT__367C1819");

            entity.HasOne(d => d.MaSKNavigation).WithMany(p => p.TaiTroSuKiens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TaiTroSuKi__MaSK__37703C52");
        });

        modelBuilder.Entity<ThamDuSuKien>(entity =>
        {
            entity.HasKey(e => new { e.MaSV, e.MaSK }).HasName("PK__ThamDuSu__2557589BF497B32F");

            entity.Property(e => e.MaSV).IsFixedLength();
            entity.Property(e => e.MaSK).IsFixedLength();

            entity.HasOne(d => d.MaSKNavigation).WithMany(p => p.ThamDuSuKiens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThamDuSuKi__MaSK__2DE6D218");

            entity.HasOne(d => d.MaSVNavigation).WithMany(p => p.ThamDuSuKiens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThamDuSuKi__MaSV__2CF2ADDF");
        });

        modelBuilder.Entity<ThamGiaCLB>(entity =>
        {
            entity.HasKey(e => new { e.MaSV, e.MaCLB }).HasName("PK__ThamGiaC__A4F9E82C55953D6A");

            entity.Property(e => e.MaSV).IsFixedLength();
            entity.Property(e => e.MaCLB).IsFixedLength();
            entity.Property(e => e.NgayThamGia).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MaCLBNavigation).WithMany(p => p.ThamGiaCLBs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThamGiaCL__MaCLB__2645B050");

            entity.HasOne(d => d.MaSVNavigation).WithMany(p => p.ThamGiaCLBs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThamGiaCLB__MaSV__25518C17");
        });

        modelBuilder.Entity<ThanhVien>(entity =>
        {
            entity.HasKey(e => e.MaSV).HasName("PK__ThanhVie__2725081ACD2FB867");

            entity.Property(e => e.MaSV).IsFixedLength();
            entity.Property(e => e.SDT).IsFixedLength();
        });

        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.MaTB).HasName("PK__ThongBao__2725006FE5B7F942");

            entity.Property(e => e.MaTB).IsFixedLength();
            entity.Property(e => e.MaCLB).IsFixedLength();
            entity.Property(e => e.NgayDang).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.MaCLBNavigation).WithMany(p => p.ThongBaos).HasConstraintName("FK__ThongBao__MaCLB__3C34F16F");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
