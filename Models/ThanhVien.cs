using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("ThanhVien")]
[Index("Email", Name = "UQ__ThanhVie__A9D105345DE0FE10", IsUnique = true)]
public partial class ThanhVien
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string MaSV { get; set; } = null!;

    [StringLength(100)]
    public string? HoTen { get; set; }

    public DateOnly? NgaySinh { get; set; }

    [StringLength(20)]
    public string? Lop { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? SDT { get; set; }

    [InverseProperty("MaSVNavigation")]
    public virtual ICollection<BinhLuanThongBao> BinhLuanThongBaos { get; set; } = new List<BinhLuanThongBao>();

    [InverseProperty("MaSVNavigation")]
    public virtual ICollection<TaiKhoanNguoiDung> TaiKhoanNguoiDungs { get; set; } = new List<TaiKhoanNguoiDung>();

    [InverseProperty("MaSVNavigation")]
    public virtual ICollection<ThamDuSuKien> ThamDuSuKiens { get; set; } = new List<ThamDuSuKien>();

    [InverseProperty("MaSVNavigation")]
    public virtual ICollection<ThamGiaCLB> ThamGiaCLBs { get; set; } = new List<ThamGiaCLB>();
}
