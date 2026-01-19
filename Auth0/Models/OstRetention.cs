using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_retention")]
public partial class OstRetention
{
    [Key]
    [Column("ret_id")]
    public int RetId { get; set; }

    [Column("ret_purchase_order_id")]
    public int RetPurchaseOrderId { get; set; }

    [Column("ret_retention_rate_id")]
    public int RetRetentionRateId { get; set; }

    [Column("ret_base")]
    [Precision(10, 2)]
    public decimal RetBase { get; set; }

    [Column("ret_amount")]
    [Precision(10, 2)]
    public decimal RetAmount { get; set; }

    [Column("ret_sale_invoice_id")]
    public int? RetSaleInvoiceId { get; set; }

    [ForeignKey("RetPurchaseOrderId")]
    [InverseProperty("OstRetentions")]
    public virtual OstPurchaseOrder RetPurchaseOrder { get; set; } = null!;

    [ForeignKey("RetRetentionRateId")]
    [InverseProperty("OstRetentions")]
    public virtual OstRetentionRate RetRetentionRate { get; set; } = null!;

    [ForeignKey("RetSaleInvoiceId")]
    [InverseProperty("OstRetentions")]
    public virtual OstSaleInvoice? RetSaleInvoice { get; set; }
}
