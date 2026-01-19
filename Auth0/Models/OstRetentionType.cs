using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_retention_type")]
public partial class OstRetentionType
{
    [Key]
    [Column("rtt_id")]
    public int RttId { get; set; }

    [Column("rtt_code")]
    [StringLength(10)]
    public string RttCode { get; set; } = null!;

    [Column("rtt_description")]
    [StringLength(100)]
    public string RttDescription { get; set; } = null!;

    [InverseProperty("RtrRetentionType")]
    public virtual ICollection<OstRetentionRate> OstRetentionRates { get; set; } = new List<OstRetentionRate>();
}
