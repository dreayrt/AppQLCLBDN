using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("SuKien")]
public partial class SuKien
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaSK { get; set; } = null!;

    [StringLength(100)]
    public string? TenSK { get; set; }

    public DateOnly? NgayToChuc { get; set; }

    [StringLength(100)]
    public string? DiaDiem { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? MaCLB { get; set; }

    [StringLength(200)]
    public string? MoTa { get; set; }

    [ForeignKey("MaCLB")]
    [InverseProperty("SuKiens")]
    public virtual CLB? MaCLBNavigation { get; set; }

    [InverseProperty("MaSKNavigation")]
    public virtual ICollection<TaiTroSuKien> TaiTroSuKiens { get; set; } = new List<TaiTroSuKien>();

    [InverseProperty("MaSKNavigation")]
    public virtual ICollection<ThamDuSuKien> ThamDuSuKiens { get; set; } = new List<ThamDuSuKien>();
}
