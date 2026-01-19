using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_product")]
public partial class OstProduct
{
    [Key]
    [Column("pro_id")]
    public int ProId { get; set; }

    [Column("pro_name")]
    [StringLength(100)]
    public string ProName { get; set; } = null!;

    [Column("pro_description")]
    public string ProDescription { get; set; } = null!;

    [Column("pro_price")]
    [Precision(10, 2)]
    public decimal ProPrice { get; set; }

    [Column("pro_cost")]
    [Precision(10, 2)]
    public decimal? ProCost { get; set; }

    [Column("pro_stock")]
    public int ProStock { get; set; }

    [Column("pro_product_type_id")]
    public int ProProductTypeId { get; set; }

    [Column("pro_product_state_id")]
    public int ProProductStateId { get; set; }

    [Column("pro_barcode")]
    [StringLength(30)]
    public string? ProBarcode { get; set; }

    [Column("pro_attributes", TypeName = "json")]
    public string ProAttributes { get; set; } = null!;

    [InverseProperty("PrsProduct")]
    public virtual ICollection<OstProductSupplier> OstProductSuppliers { get; set; } = new List<OstProductSupplier>();

    [InverseProperty("OriProduct")]
    public virtual ICollection<OstPurchaseInvoiceItem> OstPurchaseInvoiceItems { get; set; } = new List<OstPurchaseInvoiceItem>();

    [InverseProperty("PuiProduct")]
    public virtual ICollection<OstPurchaseOrderItem> OstPurchaseOrderItems { get; set; } = new List<OstPurchaseOrderItem>();

    [InverseProperty("IniProduct")]
    public virtual ICollection<OstSaleInvoiceItem> OstSaleInvoiceItems { get; set; } = new List<OstSaleInvoiceItem>();

    [ForeignKey("ProProductStateId")]
    [InverseProperty("OstProducts")]
    public virtual OstProductState ProProductState { get; set; } = null!;

    [ForeignKey("ProProductTypeId")]
    [InverseProperty("OstProducts")]
    public virtual OstProductType ProProductType { get; set; } = null!;
}
