using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_product_state")]
public partial class OstProductState
{
    [Key]
    [Column("prs_id")]
    public int PrsId { get; set; }

    [Column("prs_name")]
    [StringLength(50)]
    public string PrsName { get; set; } = null!;

    [InverseProperty("ProProductState")]
    public virtual ICollection<OstProduct> OstProducts { get; set; } = new List<OstProduct>();
}
