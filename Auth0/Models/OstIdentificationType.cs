using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_identification_type")]
public partial class OstIdentificationType
{
    [Key]
    [Column("idt_id")]
    public int IdtId { get; set; }

    [Column("idt_code")]
    [StringLength(4)]
    public string IdtCode { get; set; } = null!;

    [Column("idt_description")]
    [StringLength(100)]
    public string IdtDescription { get; set; } = null!;

    [InverseProperty("CusIdentificationType")]
    public virtual ICollection<OstCustomer> OstCustomers { get; set; } = new List<OstCustomer>();
}
