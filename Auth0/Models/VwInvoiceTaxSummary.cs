using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Keyless]
public partial class VwInvoiceTaxSummary
{
    [Column("inv_id")]
    public int? InvId { get; set; }

    [Column("inv_number")]
    [StringLength(50)]
    public string? InvNumber { get; set; }

    [Column("inv_issue_date")]
    public DateOnly? InvIssueDate { get; set; }

    [Column("inv_total_amount")]
    [Precision(10, 2)]
    public decimal? InvTotalAmount { get; set; }

    [Column("tax_rate")]
    [Precision(5, 2)]
    public decimal? TaxRate { get; set; }

    [Column("taxable_base")]
    public decimal? TaxableBase { get; set; }

    [Column("vat_value")]
    public decimal? VatValue { get; set; }
}
