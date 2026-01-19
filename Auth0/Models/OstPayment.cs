using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_payment")]
public partial class OstPayment
{
    [Key]
    [Column("pay_id")]
    public int PayId { get; set; }

    [Column("pay_invoice_id")]
    public int PayInvoiceId { get; set; }

    [Column("pay_method_id")]
    public int PayMethodId { get; set; }

    [Column("pay_amount")]
    [Precision(10, 2)]
    public decimal PayAmount { get; set; }

    [Column("pay_transaction_id")]
    [StringLength(100)]
    public string PayTransactionId { get; set; } = null!;

    [Column("pay_date")]
    public DateOnly PayDate { get; set; }

    [Column("pay_finantial_institution_id")]
    public int? PayFinantialInstitutionId { get; set; }

    [Column("pay_state_id")]
    public int? PayStateId { get; set; }

    [ForeignKey("PayFinantialInstitutionId")]
    [InverseProperty("OstPayments")]
    public virtual OstFinantialInstitution? PayFinantialInstitution { get; set; }

    [ForeignKey("PayInvoiceId")]
    [InverseProperty("OstPayments")]
    public virtual OstSaleInvoice PayInvoice { get; set; } = null!;

    [ForeignKey("PayMethodId")]
    [InverseProperty("OstPayments")]
    public virtual OstPaymentMethod PayMethod { get; set; } = null!;

    [ForeignKey("PayStateId")]
    [InverseProperty("OstPayments")]
    public virtual OstPayState? PayState { get; set; }
}
