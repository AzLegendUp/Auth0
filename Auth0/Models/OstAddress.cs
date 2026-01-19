using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_address")]
public partial class OstAddress
{
    [Key]
    [Column("add_id")]
    public int AddId { get; set; }

    [Column("add_customer_id")]
    public int AddCustomerId { get; set; }

    [Column("add_street")]
    [StringLength(100)]
    public string AddStreet { get; set; } = null!;

    [Column("add_city")]
    [StringLength(50)]
    public string AddCity { get; set; } = null!;

    [Column("add_zip_code")]
    [StringLength(10)]
    public string AddZipCode { get; set; } = null!;

    [Column("add_country")]
    [StringLength(50)]
    public string AddCountry { get; set; } = null!;

    [ForeignKey("AddCustomerId")]
    [InverseProperty("OstAddresses")]
    public virtual OstCustomer AddCustomer { get; set; } = null!;
}
