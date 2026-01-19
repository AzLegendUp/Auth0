using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_retention_rate")]
public partial class OstRetentionRate
{
    [Key]
    [Column("rtr_id")]
    public int RtrId { get; set; }

    [Column("rtr_retention_type_id")]
    public int RtrRetentionTypeId { get; set; }

    [Column("rtr_percentage")]
    [Precision(5, 2)]
    public decimal RtrPercentage { get; set; }

    [Column("rtr_valid_from")]
    public DateOnly RtrValidFrom { get; set; }

    [Column("rtr_valid_to")]
    public DateOnly? RtrValidTo { get; set; }

    [Column("rtr_applies_to")]
    [StringLength(20)]
    public string RtrAppliesTo { get; set; } = null!;

    [InverseProperty("RetRetentionRate")]
    public virtual ICollection<OstRetention> OstRetentions { get; set; } = new List<OstRetention>();

    [ForeignKey("RtrRetentionTypeId")]
    [InverseProperty("OstRetentionRates")]
    public virtual OstRetentionType RtrRetentionType { get; set; } = null!;
}
