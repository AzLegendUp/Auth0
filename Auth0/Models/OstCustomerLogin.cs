using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_customer_login")]
public partial class OstCustomerLogin
{
    [Key]
    [Column("usl_id")]
    public int UslId { get; set; }

    [Column("usl_customer_id")]
    public int UslCustomerId { get; set; }

    [Column("usl_provider")]
    [StringLength(50)]
    public string UslProvider { get; set; } = null!;

    [Column("usl_provider_id")]
    [StringLength(100)]
    public string UslProviderId { get; set; } = null!;

    [Column("usl_email")]
    [StringLength(100)]
    public string UslEmail { get; set; } = null!;

    [ForeignKey("UslCustomerId")]
    [InverseProperty("OstCustomerLogins")]
    public virtual OstCustomer UslCustomer { get; set; } = null!;
}
