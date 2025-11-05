using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("ThongBao")]
public partial class ThongBao
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaTB { get; set; } = null!;

    [StringLength(200)]
    public string? TieuDe { get; set; }

    public string? NoiDung { get; set; }

    public DateOnly? NgayDang { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? MaCLB { get; set; }

    [InverseProperty("MaTBNavigation")]
    public virtual ICollection<BinhLuanThongBao> BinhLuanThongBaos { get; set; } = new List<BinhLuanThongBao>();

    [ForeignKey("MaCLB")]
    [InverseProperty("ThongBaos")]
    public virtual CLB? MaCLBNavigation { get; set; }
}
