using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_product_type")]
public partial class OstProductType
{
    [Key]
    [Column("prt_id")]
    public int PrtId { get; set; }

    [Column("prt_name")]
    [StringLength(50)]
    public string PrtName { get; set; } = null!;

    [InverseProperty("ProProductType")]
    public virtual ICollection<OstProduct> OstProducts { get; set; } = new List<OstProduct>();
}
