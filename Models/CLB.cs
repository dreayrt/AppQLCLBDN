using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("CLB")]
[Index("TenCLB", Name = "UQ__CLB__378F5A1D49D0F72E", IsUnique = true)]
public partial class CLB
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaCLB { get; set; } = null!;

    [StringLength(100)]
    public string? TenCLB { get; set; }

    public DateOnly? NgayThanhLap { get; set; }

    [StringLength(200)]
    public string? MoTa { get; set; }

    [InverseProperty("MaCLBNavigation")]
    public virtual ICollection<DoiNhom> DoiNhoms { get; set; } = new List<DoiNhom>();

    [InverseProperty("MaCLBNavigation")]
    public virtual ICollection<SuKien> SuKiens { get; set; } = new List<SuKien>();

    [InverseProperty("MaCLBNavigation")]
    public virtual ICollection<ThamGiaCLB> ThamGiaCLBs { get; set; } = new List<ThamGiaCLB>();

    [InverseProperty("MaCLBNavigation")]
    public virtual ICollection<ThongBao> ThongBaos { get; set; } = new List<ThongBao>();
}
