using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_finantial_institution")]
public partial class OstFinantialInstitution
{
    [Key]
    [Column("fin_id")]
    public int FinId { get; set; }

    [Column("fin_name")]
    [StringLength(100)]
    public string FinName { get; set; } = null!;

    [Column("fin_description")]
    [StringLength(150)]
    public string? FinDescription { get; set; }

    [InverseProperty("PayFinantialInstitution")]
    public virtual ICollection<OstPayment> OstPayments { get; set; } = new List<OstPayment>();
}
