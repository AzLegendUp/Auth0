using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_vat_rate")]
public partial class OstVatRate
{
    [Key]
    [Column("vat_id")]
    public int VatId { get; set; }

    [Column("vat_code")]
    [StringLength(10)]
    public string VatCode { get; set; } = null!;

    [Column("vat_description")]
    [StringLength(100)]
    public string VatDescription { get; set; } = null!;

    [Column("vat_percentage")]
    [Precision(5, 2)]
    public decimal VatPercentage { get; set; }

    [Column("vat_active")]
    public bool VatActive { get; set; }

    [Column("vat_valid_from")]
    public DateOnly VatValidFrom { get; set; }

    [Column("vat_valid_to")]
    public DateOnly? VatValidTo { get; set; }

    [InverseProperty("PoiVatRate")]
    public virtual ICollection<OstPurchaseOrderItem> OstPurchaseOrderItems { get; set; } = new List<OstPurchaseOrderItem>();

    [InverseProperty("SiiVatRate")]
    public virtual ICollection<OstSaleInvoiceItem> OstSaleInvoiceItems { get; set; } = new List<OstSaleInvoiceItem>();
}
