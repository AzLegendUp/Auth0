using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_purchase_invoice_item")]
public partial class OstPurchaseInvoiceItem
{
    [Key]
    [Column("ori_id")]
    public int OriId { get; set; }

    [Column("ori_order_id")]
    public int OriOrderId { get; set; }

    [Column("ori_product_id")]
    public int OriProductId { get; set; }

    [Column("ori_quantity")]
    public int OriQuantity { get; set; }

    [Column("ori_unit_price")]
    [Precision(10, 2)]
    public decimal OriUnitPrice { get; set; }

    [ForeignKey("OriOrderId")]
    [InverseProperty("OstPurchaseInvoiceItems")]
    public virtual OstPurchaseInvoice OriOrder { get; set; } = null!;

    [ForeignKey("OriProductId")]
    [InverseProperty("OstPurchaseInvoiceItems")]
    public virtual OstProduct OriProduct { get; set; } = null!;
}
