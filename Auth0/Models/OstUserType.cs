using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_user_type")]
public partial class OstUserType
{
    [Key]
    [Column("ust_id")]
    public int UstId { get; set; }

    [Column("ust_name")]
    [StringLength(30)]
    public string UstName { get; set; } = null!;

    [InverseProperty("UsrUserType")]
    public virtual ICollection<OstUser> OstUsers { get; set; } = new List<OstUser>();
}
