using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_credit_note")]
public partial class OstCreditNote
{
    [Key]
    [Column("crn_id")]
    public int CrnId { get; set; }

    [Column("crn_invoice_id")]
    public int CrnInvoiceId { get; set; }

    [Column("crn_reason")]
    public string CrnReason { get; set; } = null!;

    [Column("crn_amount")]
    [Precision(10, 2)]
    public decimal CrnAmount { get; set; }

    [Column("crn_issue_date")]
    public DateOnly CrnIssueDate { get; set; }

    [Column("crn_auth_number")]
    [StringLength(100)]
    public string CrnAuthNumber { get; set; } = null!;

    [ForeignKey("CrnInvoiceId")]
    [InverseProperty("OstCreditNotes")]
    public virtual OstSaleInvoice CrnInvoice { get; set; } = null!;
}
