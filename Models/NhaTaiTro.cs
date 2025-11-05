using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("NhaTaiTro")]
public partial class NhaTaiTro
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaNTT { get; set; } = null!;

    [StringLength(100)]
    public string? TenNTT { get; set; }

    [StringLength(200)]
    public string? DiaChi { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? SDT { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }

    [InverseProperty("MaNTTNavigation")]
    public virtual ICollection<TaiTroSuKien> TaiTroSuKiens { get; set; } = new List<TaiTroSuKien>();
}
