using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_product_supplier")]
public partial class OstProductSupplier
{
    [Key]
    [Column("prs_id")]
    public int PrsId { get; set; }

    [Column("prs_product_id")]
    public int PrsProductId { get; set; }

    [Column("prs_supplier_id")]
    public int PrsSupplierId { get; set; }

    [Column("prs_purchase_price")]
    [Precision(10, 2)]
    public decimal PrsPurchasePrice { get; set; }

    [Column("prs_delivery_time")]
    public int PrsDeliveryTime { get; set; }

    [Column("prs_active")]
    public bool PrsActive { get; set; }

    [ForeignKey("PrsProductId")]
    [InverseProperty("OstProductSuppliers")]
    public virtual OstProduct PrsProduct { get; set; } = null!;

    [ForeignKey("PrsSupplierId")]
    [InverseProperty("OstProductSuppliers")]
    public virtual OstSupplier PrsSupplier { get; set; } = null!;
}
