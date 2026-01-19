using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_purchase_payment")]
public partial class OstPurchasePayment
{
    [Key]
    [Column("pup_id")]
    public int PupId { get; set; }

    [Column("pup_purchase_order_id")]
    public int PupPurchaseOrderId { get; set; }

    [Column("pup_amount")]
    [Precision(10, 2)]
    public decimal PupAmount { get; set; }

    [Column("pup_date")]
    public DateOnly PupDate { get; set; }

    [Column("pup_method")]
    [StringLength(30)]
    public string PupMethod { get; set; } = null!;

    [Column("pup_payment_image_url")]
    [StringLength(255)]
    public string? PupPaymentImageUrl { get; set; }

    [ForeignKey("PupPurchaseOrderId")]
    [InverseProperty("OstPurchasePayments")]
    public virtual OstPurchaseOrder PupPurchaseOrder { get; set; } = null!;
}
