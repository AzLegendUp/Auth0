using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

[Table("ost_customer")]
[Index("CusEmail", Name = "ost_customer_cus_email_key", IsUnique = true)]
[Index("CusIdentification", Name = "ost_customer_cus_identification_key", IsUnique = true)]
public partial class OstCustomer
{
    [Key]
    [Column("cus_id")]
    public int CusId { get; set; }

    [Column("cus_first_name")]
    [StringLength(50)]
    public string CusFirstName { get; set; } = null!;

    [Column("cus_last_name")]
    [StringLength(50)]
    public string CusLastName { get; set; } = null!;

    [Column("cus_email")]
    [StringLength(100)]
    public string CusEmail { get; set; } = null!;

    [Column("cus_phone_number")]
    [StringLength(30)]
    public string CusPhoneNumber { get; set; } = null!;

    [Column("cus_identification")]
    [StringLength(20)]
    public string CusIdentification { get; set; } = null!;

    [Column("cus_identification_type_id")]
    public int CusIdentificationTypeId { get; set; }

    [ForeignKey("CusIdentificationTypeId")]
    [InverseProperty("OstCustomers")]
    public virtual OstIdentificationType CusIdentificationType { get; set; } = null!;

    [InverseProperty("AddCustomer")]
    public virtual ICollection<OstAddress> OstAddresses { get; set; } = new List<OstAddress>();

    [InverseProperty("CuaCustomer")]
    public virtual ICollection<OstCustomerAccount> OstCustomerAccounts { get; set; } = new List<OstCustomerAccount>();

    [InverseProperty("UslCustomer")]
    public virtual ICollection<OstCustomerLogin> OstCustomerLogins { get; set; } = new List<OstCustomerLogin>();

    [InverseProperty("OrdCustomer")]
    public virtual ICollection<OstPurchaseInvoice> OstPurchaseInvoices { get; set; } = new List<OstPurchaseInvoice>();
}
