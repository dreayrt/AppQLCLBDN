using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("BinhLuanThongBao")]
public partial class BinhLuanThongBao
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaBL { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string? MaTB { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? MaSV { get; set; }

    [StringLength(200)]
    public string? NoiDung { get; set; }

    public DateOnly? NgayBinhLuan { get; set; }

    [ForeignKey("MaSV")]
    [InverseProperty("BinhLuanThongBaos")]
    public virtual ThanhVien? MaSVNavigation { get; set; }

    [ForeignKey("MaTB")]
    [InverseProperty("BinhLuanThongBaos")]
    public virtual ThongBao? MaTBNavigation { get; set; }
}
