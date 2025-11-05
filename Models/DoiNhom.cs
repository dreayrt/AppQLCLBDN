using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace QL_CLB_DN.Models;

[Table("DoiNhom")]
public partial class DoiNhom
{
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string MaDoi { get; set; } = null!;

    [StringLength(100)]
    public string? TenDoi { get; set; }

    [StringLength(5)]
    [Unicode(false)]
    public string? MaCLB { get; set; }

    [StringLength(200)]
    public string? MoTa { get; set; }

    [ForeignKey("MaCLB")]
    [InverseProperty("DoiNhoms")]
    public virtual CLB? MaCLBNavigation { get; set; }
}
