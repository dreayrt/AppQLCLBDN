using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("TaiKhoanNguoiDung")]
public partial class TaiKhoanNguoiDung
{
    [Key]
    [StringLength(50)]
    public string TenDangNhap { get; set; } = null!;

    [StringLength(50)]
    public string MatKhau { get; set; } = null!;

    [StringLength(20)]
    public string? QuyenHan { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? MaSV { get; set; }

    [ForeignKey("MaSV")]
    [InverseProperty("TaiKhoanNguoiDungs")]
    public virtual ThanhVien? MaSVNavigation { get; set; }
}
