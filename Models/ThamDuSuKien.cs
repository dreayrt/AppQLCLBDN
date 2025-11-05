using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[PrimaryKey("MaSV", "MaSK")]
[Table("ThamDuSuKien")]
public partial class ThamDuSuKien
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string MaSV { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaSK { get; set; } = null!;

    [StringLength(50)]
    public string? VaiTroTrongSuKien { get; set; }

    [ForeignKey("MaSK")]
    [InverseProperty("ThamDuSuKiens")]
    public virtual SuKien MaSKNavigation { get; set; } = null!;

    [ForeignKey("MaSV")]
    [InverseProperty("ThamDuSuKiens")]
    public virtual ThanhVien MaSVNavigation { get; set; } = null!;
}
