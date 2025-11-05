using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[PrimaryKey("MaNTT", "MaSK")]
[Table("TaiTroSuKien")]
public partial class TaiTroSuKien
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaNTT { get; set; } = null!;

    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaSK { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? SoTienTaiTro { get; set; }

    [ForeignKey("MaNTT")]
    [InverseProperty("TaiTroSuKiens")]
    public virtual NhaTaiTro MaNTTNavigation { get; set; } = null!;

    [ForeignKey("MaSK")]
    [InverseProperty("TaiTroSuKiens")]
    public virtual SuKien MaSKNavigation { get; set; } = null!;
}
