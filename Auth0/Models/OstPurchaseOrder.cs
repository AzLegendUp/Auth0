using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_purchase_order")]
public partial class OstPurchaseOrder
{
    [Key]
    [Column("pur_id")]
    public int PurId { get; set; }

    [Column("pur_supplier_id")]
    public int PurSupplierId { get; set; }

    [Column("pur_invoice_code")]
    [StringLength(50)]
    public string PurInvoiceCode { get; set; } = null!;

    [Column("pur_delivery_datetime", TypeName = "timestamp without time zone")]
    public DateTime? PurDeliveryDatetime { get; set; }

    [Column("pur_payment_datetime", TypeName = "timestamp without time zone")]
    public DateTime? PurPaymentDatetime { get; set; }

    [Column("pur_delivered_by")]
    [StringLength(100)]
    public string? PurDeliveredBy { get; set; }

    [Column("pur_tax_applies")]
    public bool PurTaxApplies { get; set; }

    [Column("pur_total_amount")]
    [Precision(10, 2)]
    public decimal PurTotalAmount { get; set; }

    [Column("pur_status")]
    [StringLength(30)]
    public string PurStatus { get; set; } = null!;

    [Column("pur_invoice_image_url")]
    [StringLength(255)]
    public string? PurInvoiceImageUrl { get; set; }

    [Column("pur_margin")]
    [Precision(5, 2)]
    public decimal? PurMargin { get; set; }

    [Column("pur_created_at", TypeName = "timestamp without time zone")]
    public DateTime? PurCreatedAt { get; set; }

    [InverseProperty("PuiPurchaseOrder")]
    public virtual ICollection<OstPurchaseOrderItem> OstPurchaseOrderItems { get; set; } = new List<OstPurchaseOrderItem>();

    [InverseProperty("PupPurchaseOrder")]
    public virtual ICollection<OstPurchasePayment> OstPurchasePayments { get; set; } = new List<OstPurchasePayment>();

    [InverseProperty("RetPurchaseOrder")]
    public virtual ICollection<OstRetention> OstRetentions { get; set; } = new List<OstRetention>();

    [ForeignKey("PurSupplierId")]
    [InverseProperty("OstPurchaseOrders")]
    public virtual OstSupplier PurSupplier { get; set; } = null!;
}
