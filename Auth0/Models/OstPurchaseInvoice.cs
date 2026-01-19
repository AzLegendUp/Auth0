using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_purchase_invoice")]
public partial class OstPurchaseInvoice
{
    [Key]
    [Column("ord_id")]
    public int OrdId { get; set; }

    [Column("ord_customer_id")]
    public int OrdCustomerId { get; set; }

    [Column("ord_order_date")]
    public DateOnly OrdOrderDate { get; set; }

    [Column("ord_status_id")]
    public int? OrdStatusId { get; set; }

    [Column("ord_total_amount")]
    [Precision(10, 2)]
    public decimal? OrdTotalAmount { get; set; }

    [Column("ord_limited_start")]
    public DateOnly? OrdLimitedStart { get; set; }

    [Column("ord_limited_end")]
    public DateOnly? OrdLimitedEnd { get; set; }

    [ForeignKey("OrdCustomerId")]
    [InverseProperty("OstPurchaseInvoices")]
    public virtual OstCustomer OrdCustomer { get; set; } = null!;

    [ForeignKey("OrdStatusId")]
    [InverseProperty("OstPurchaseInvoices")]
    public virtual OstPurchaseInvoiceStatus? OrdStatus { get; set; }

    [InverseProperty("OriOrder")]
    public virtual ICollection<OstPurchaseInvoiceItem> OstPurchaseInvoiceItems { get; set; } = new List<OstPurchaseInvoiceItem>();

    [InverseProperty("InvOrder")]
    public virtual ICollection<OstSaleInvoice> OstSaleInvoices { get; set; } = new List<OstSaleInvoice>();
}
