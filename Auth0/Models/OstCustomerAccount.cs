using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_customer_account")]
[Index("CuaEmail", Name = "idx_cua_email", IsUnique = true)]
[Index("CuaEmail", Name = "ost_customer_account_cua_username_key", IsUnique = true)]
public partial class OstCustomerAccount
{
    [Key]
    [Column("cua_id")]
    public int CuaId { get; set; }

    [Column("cua_customer_id")]
    public int CuaCustomerId { get; set; }

    [Column("cua_email")]
    [StringLength(50)]
    public string CuaEmail { get; set; } = null!;

    [Column("cua_password_hash")]
    [StringLength(255)]
    public string CuaPasswordHash { get; set; } = null!;

    [Column("cua_created_date")]
    public DateOnly CuaCreatedDate { get; set; }

    [ForeignKey("CuaCustomerId")]
    [InverseProperty("OstCustomerAccounts")]
    public virtual OstCustomer CuaCustomer { get; set; } = null!;
}
