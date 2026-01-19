using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_supplier")]
public partial class OstSupplier
{
    [Key]
    [Column("sup_id")]
    public int SupId { get; set; }

    [Column("sup_first_name")]
    [StringLength(50)]
    public string SupFirstName { get; set; } = null!;

    [Column("sup_last_name")]
    [StringLength(50)]
    public string SupLastName { get; set; } = null!;

    [Column("sup_contact_email")]
    [StringLength(100)]
    public string SupContactEmail { get; set; } = null!;

    [Column("sup_phone", TypeName = "json")]
    public string SupPhone { get; set; } = null!;

    [InverseProperty("PrsSupplier")]
    public virtual ICollection<OstProductSupplier> OstProductSuppliers { get; set; } = new List<OstProductSupplier>();

    [InverseProperty("PurSupplier")]
    public virtual ICollection<OstPurchaseOrder> OstPurchaseOrders { get; set; } = new List<OstPurchaseOrder>();
}
