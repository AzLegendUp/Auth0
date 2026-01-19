using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_purchase_invoice_status")]
public partial class OstPurchaseInvoiceStatus
{
    [Key]
    [Column("os_id")]
    public int OsId { get; set; }

    [Column("os_name")]
    [StringLength(30)]
    public string OsName { get; set; } = null!;

    [Column("os_description")]
    [StringLength(100)]
    public string? OsDescription { get; set; }

    [InverseProperty("OrdStatus")]
    public virtual ICollection<OstPurchaseInvoice> OstPurchaseInvoices { get; set; } = new List<OstPurchaseInvoice>();
}
