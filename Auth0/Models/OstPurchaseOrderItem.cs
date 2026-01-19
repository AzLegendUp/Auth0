using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_purchase_order_item")]
public partial class OstPurchaseOrderItem
{
    [Key]
    [Column("pui_id")]
    public int PuiId { get; set; }

    [Column("pui_purchase_order_id")]
    public int PuiPurchaseOrderId { get; set; }

    [Column("pui_product_id")]
    public int PuiProductId { get; set; }

    [Column("pui_description")]
    public string PuiDescription { get; set; } = null!;

    [Column("pui_quantity")]
    public int PuiQuantity { get; set; }

    [Column("pui_unit_price")]
    [Precision(10, 2)]
    public decimal PuiUnitPrice { get; set; }

    [Column("pui_vat_rate")]
    [Precision(5, 2)]
    public decimal PuiVatRate { get; set; }

    [Column("pui_subtotal")]
    [Precision(10, 2)]
    public decimal PuiSubtotal { get; set; }

    [Column("poi_vat_rate_id")]
    public int? PoiVatRateId { get; set; }

    [ForeignKey("PoiVatRateId")]
    [InverseProperty("OstPurchaseOrderItems")]
    public virtual OstVatRate? PoiVatRate { get; set; }

    [ForeignKey("PuiProductId")]
    [InverseProperty("OstPurchaseOrderItems")]
    public virtual OstProduct PuiProduct { get; set; } = null!;

    [ForeignKey("PuiPurchaseOrderId")]
    [InverseProperty("OstPurchaseOrderItems")]
    public virtual OstPurchaseOrder PuiPurchaseOrder { get; set; } = null!;
}
