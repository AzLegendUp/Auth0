using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_sale_invoice_item")]
public partial class OstSaleInvoiceItem
{
    [Key]
    [Column("ini_id")]
    public int IniId { get; set; }

    [Column("ini_invoice_id")]
    public int IniInvoiceId { get; set; }

    [Column("ini_product_id")]
    public int IniProductId { get; set; }

    [Column("ini_item_code")]
    [StringLength(50)]
    public string IniItemCode { get; set; } = null!;

    [Column("ini_description")]
    public string IniDescription { get; set; } = null!;

    [Column("ini_quantity")]
    public int IniQuantity { get; set; }

    [Column("ini_unit_price")]
    [Precision(10, 2)]
    public decimal IniUnitPrice { get; set; }

    [Column("ini_total_price")]
    [Precision(10, 2)]
    public decimal IniTotalPrice { get; set; }

    [Column("ini_tax_rate")]
    [Precision(5, 2)]
    public decimal IniTaxRate { get; set; }

    [Column("sii_vat_rate_id")]
    public int? SiiVatRateId { get; set; }

    [ForeignKey("IniInvoiceId")]
    [InverseProperty("OstSaleInvoiceItems")]
    public virtual OstSaleInvoice IniInvoice { get; set; } = null!;

    [ForeignKey("IniProductId")]
    [InverseProperty("OstSaleInvoiceItems")]
    public virtual OstProduct IniProduct { get; set; } = null!;

    [ForeignKey("SiiVatRateId")]
    [InverseProperty("OstSaleInvoiceItems")]
    public virtual OstVatRate? SiiVatRate { get; set; }
}
