using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_pay_state")]
public partial class OstPayState
{
    [Key]
    [Column("pay_state_id")]
    public int PayStateId { get; set; }

    [Column("pay_state_name")]
    [StringLength(50)]
    public string PayStateName { get; set; } = null!;

    [Column("pay_state_description")]
    [StringLength(100)]
    public string? PayStateDescription { get; set; }

    [InverseProperty("PayState")]
    public virtual ICollection<OstPayment> OstPayments { get; set; } = new List<OstPayment>();
}
