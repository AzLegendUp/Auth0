using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_payment_method")]
public partial class OstPaymentMethod
{
    [Key]
    [Column("pam_id")]
    public int PamId { get; set; }

    [Column("pam_name")]
    [StringLength(50)]
    public string PamName { get; set; } = null!;

    [Column("pam_financial_system")]
    public bool PamFinancialSystem { get; set; }

    [InverseProperty("PayMethod")]
    public virtual ICollection<OstPayment> OstPayments { get; set; } = new List<OstPayment>();
}
