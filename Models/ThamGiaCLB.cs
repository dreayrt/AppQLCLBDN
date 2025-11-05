using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[PrimaryKey("MaSV", "MaCLB")]
[Table("ThamGiaCLB")]
public partial class ThamGiaCLB
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string MaSV { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaCLB { get; set; } = null!;

    [StringLength(50)]
    public string? TenVaiTro { get; set; }

    public DateOnly? NgayThamGia { get; set; }

    [ForeignKey("MaCLB")]
    [InverseProperty("ThamGiaCLBs")]
    public virtual CLB MaCLBNavigation { get; set; } = null!;

    [ForeignKey("MaSV")]
    [InverseProperty("ThamGiaCLBs")]
    public virtual ThanhVien MaSVNavigation { get; set; } = null!;
}
