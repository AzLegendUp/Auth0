using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_sale_invoice")]
public partial class OstSaleInvoice
{
    [Key]
    [Column("inv_id")]
    public int InvId { get; set; }

    [Column("inv_order_id")]
    public int InvOrderId { get; set; }

    [Column("inv_number")]
    [StringLength(50)]
    public string InvNumber { get; set; } = null!;

    [Column("inv_issue_date")]
    public DateOnly InvIssueDate { get; set; }

    [Column("inv_auth_date")]
    public DateOnly InvAuthDate { get; set; }

    [Column("inv_environment")]
    [StringLength(30)]
    public string InvEnvironment { get; set; } = null!;

    [Column("inv_emission_type")]
    [StringLength(30)]
    public string InvEmissionType { get; set; } = null!;

    [Column("inv_access_key")]
    [StringLength(100)]
    public string InvAccessKey { get; set; } = null!;

    [Column("inv_subtotal0")]
    [Precision(10, 2)]
    public decimal InvSubtotal0 { get; set; }

    [Column("inv_taxable_base")]
    [Precision(10, 2)]
    public decimal InvTaxableBase { get; set; }

    [Column("inv_vat")]
    [Precision(10, 2)]
    public decimal InvVat { get; set; }

    [Column("inv_total_discount")]
    [Precision(10, 2)]
    public decimal InvTotalDiscount { get; set; }

    [Column("inv_total_amount")]
    [Precision(10, 2)]
    public decimal InvTotalAmount { get; set; }

    [ForeignKey("InvOrderId")]
    [InverseProperty("OstSaleInvoices")]
    public virtual OstPurchaseInvoice InvOrder { get; set; } = null!;

    [InverseProperty("CrnInvoice")]
    public virtual ICollection<OstCreditNote> OstCreditNotes { get; set; } = new List<OstCreditNote>();

    [InverseProperty("PayInvoice")]
    public virtual ICollection<OstPayment> OstPayments { get; set; } = new List<OstPayment>();

    [InverseProperty("RetSaleInvoice")]
    public virtual ICollection<OstRetention> OstRetentions { get; set; } = new List<OstRetention>();

    [InverseProperty("IniInvoice")]
    public virtual ICollection<OstSaleInvoiceItem> OstSaleInvoiceItems { get; set; } = new List<OstSaleInvoiceItem>();
}
