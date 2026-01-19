using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_user")]
[Index("UsrEmail", Name = "ost_user_usr_email_key", IsUnique = true)]
[Index("UsrUsername", Name = "ost_user_usr_username_key", IsUnique = true)]
public partial class OstUser
{
    [Key]
    [Column("usr_id")]
    public int UsrId { get; set; }

    [Column("usr_user_type_id")]
    public int UsrUserTypeId { get; set; }

    [Column("usr_username")]
    [StringLength(50)]
    public string UsrUsername { get; set; } = null!;

    [Column("usr_password_hash")]
    [StringLength(255)]
    public string UsrPasswordHash { get; set; } = null!;

    [Column("usr_email")]
    [StringLength(100)]
    public string UsrEmail { get; set; } = null!;

    [Column("usr_status")]
    [StringLength(20)]
    public string? UsrStatus { get; set; }

    [ForeignKey("UsrUserTypeId")]
    [InverseProperty("OstUsers")]
    public virtual OstUserType UsrUserType { get; set; } = null!;
}
