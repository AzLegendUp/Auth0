using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Auth0.Models;

public partial class OnlineStoreDbContext : DbContext
{
    public OnlineStoreDbContext()
    {
    }

    public OnlineStoreDbContext(DbContextOptions<OnlineStoreDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<OstAddress> OstAddresses { get; set; }

    public virtual DbSet<OstCreditNote> OstCreditNotes { get; set; }

    public virtual DbSet<OstCustomer> OstCustomers { get; set; }

    public virtual DbSet<OstCustomerAccount> OstCustomerAccounts { get; set; }

    public virtual DbSet<OstCustomerLogin> OstCustomerLogins { get; set; }

    public virtual DbSet<OstFinantialInstitution> OstFinantialInstitutions { get; set; }

    public virtual DbSet<OstIdentificationType> OstIdentificationTypes { get; set; }

    public virtual DbSet<OstPayState> OstPayStates { get; set; }

    public virtual DbSet<OstPayment> OstPayments { get; set; }

    public virtual DbSet<OstPaymentMethod> OstPaymentMethods { get; set; }

    public virtual DbSet<OstProduct> OstProducts { get; set; }

    public virtual DbSet<OstProductState> OstProductStates { get; set; }

    public virtual DbSet<OstProductSupplier> OstProductSuppliers { get; set; }

    public virtual DbSet<OstProductType> OstProductTypes { get; set; }

    public virtual DbSet<OstPurchaseInvoice> OstPurchaseInvoices { get; set; }

    public virtual DbSet<OstPurchaseInvoiceItem> OstPurchaseInvoiceItems { get; set; }

    public virtual DbSet<OstPurchaseInvoiceStatus> OstPurchaseInvoiceStatuses { get; set; }

    public virtual DbSet<OstPurchaseOrder> OstPurchaseOrders { get; set; }

    public virtual DbSet<OstPurchaseOrderItem> OstPurchaseOrderItems { get; set; }

    public virtual DbSet<OstPurchasePayment> OstPurchasePayments { get; set; }

    public virtual DbSet<OstRetention> OstRetentions { get; set; }

    public virtual DbSet<OstRetentionRate> OstRetentionRates { get; set; }

    public virtual DbSet<OstRetentionType> OstRetentionTypes { get; set; }

    public virtual DbSet<OstSaleInvoice> OstSaleInvoices { get; set; }

    public virtual DbSet<OstSaleInvoiceItem> OstSaleInvoiceItems { get; set; }

    public virtual DbSet<OstSupplier> OstSuppliers { get; set; }

    public virtual DbSet<OstUser> OstUsers { get; set; }

    public virtual DbSet<OstUserType> OstUserTypes { get; set; }

    public virtual DbSet<OstVatRate> OstVatRates { get; set; }

    public virtual DbSet<VwInvoiceTaxSummary> VwInvoiceTaxSummaries { get; set; }

  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OstAddress>(entity =>
        {
            entity.HasKey(e => e.AddId).HasName("ost_address_pkey");

            entity.HasOne(d => d.AddCustomer).WithMany(p => p.OstAddresses)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_address_add_customer_id_fkey");
        });

        modelBuilder.Entity<OstCreditNote>(entity =>
        {
            entity.HasKey(e => e.CrnId).HasName("ost_credit_note_pkey");

            entity.HasOne(d => d.CrnInvoice).WithMany(p => p.OstCreditNotes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_credit_note_crn_invoice_id_fkey");
        });

        modelBuilder.Entity<OstCustomer>(entity =>
        {
            entity.HasKey(e => e.CusId).HasName("ost_customer_pkey");

            entity.HasOne(d => d.CusIdentificationType).WithMany(p => p.OstCustomers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_customer_cus_identification_type_id_fkey");
        });

        modelBuilder.Entity<OstCustomerAccount>(entity =>
        {
            entity.HasKey(e => e.CuaId).HasName("ost_customer_account_pkey");

            entity.HasOne(d => d.CuaCustomer).WithMany(p => p.OstCustomerAccounts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_customer_account_cua_customer_id_fkey");
        });

        modelBuilder.Entity<OstCustomerLogin>(entity =>
        {
            entity.HasKey(e => e.UslId).HasName("ost_customer_login_pkey");

            entity.HasOne(d => d.UslCustomer).WithMany(p => p.OstCustomerLogins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_customer_login_usl_customer_id_fkey");
        });

        modelBuilder.Entity<OstFinantialInstitution>(entity =>
        {
            entity.HasKey(e => e.FinId).HasName("ost_finantial_institution_pkey");
        });

        modelBuilder.Entity<OstIdentificationType>(entity =>
        {
            entity.HasKey(e => e.IdtId).HasName("ost_identification_type_pkey");
        });

        modelBuilder.Entity<OstPayState>(entity =>
        {
            entity.HasKey(e => e.PayStateId).HasName("ost_pay_state_pkey");
        });

        modelBuilder.Entity<OstPayment>(entity =>
        {
            entity.HasKey(e => e.PayId).HasName("ost_payment_pkey");

            entity.HasOne(d => d.PayFinantialInstitution).WithMany(p => p.OstPayments).HasConstraintName("fk_pay_finantial_institution");

            entity.HasOne(d => d.PayInvoice).WithMany(p => p.OstPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_payment_pay_invoice_id_fkey");

            entity.HasOne(d => d.PayMethod).WithMany(p => p.OstPayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_payment_pay_method_id_fkey");

            entity.HasOne(d => d.PayState).WithMany(p => p.OstPayments).HasConstraintName("fk_payment_state");
        });

        modelBuilder.Entity<OstPaymentMethod>(entity =>
        {
            entity.HasKey(e => e.PamId).HasName("ost_payment_method_pkey");
        });

        modelBuilder.Entity<OstProduct>(entity =>
        {
            entity.HasKey(e => e.ProId).HasName("ost_product_pkey");

            entity.HasOne(d => d.ProProductState).WithMany(p => p.OstProducts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_product_pro_product_state_id_fkey");

            entity.HasOne(d => d.ProProductType).WithMany(p => p.OstProducts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_product_pro_product_type_id_fkey");
        });

        modelBuilder.Entity<OstProductState>(entity =>
        {
            entity.HasKey(e => e.PrsId).HasName("ost_product_state_pkey");
        });

        modelBuilder.Entity<OstProductSupplier>(entity =>
        {
            entity.HasKey(e => e.PrsId).HasName("ost_product_supplier_pkey");

            entity.HasOne(d => d.PrsProduct).WithMany(p => p.OstProductSuppliers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_product_supplier_prs_product_id_fkey");

            entity.HasOne(d => d.PrsSupplier).WithMany(p => p.OstProductSuppliers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_product_supplier_prs_supplier_id_fkey");
        });

        modelBuilder.Entity<OstProductType>(entity =>
        {
            entity.HasKey(e => e.PrtId).HasName("ost_product_type_pkey");
        });

        modelBuilder.Entity<OstPurchaseInvoice>(entity =>
        {
            entity.HasKey(e => e.OrdId).HasName("ost_order_pkey");

            entity.Property(e => e.OrdId).HasDefaultValueSql("nextval('ost_order_ord_id_seq'::regclass)");

            entity.HasOne(d => d.OrdCustomer).WithMany(p => p.OstPurchaseInvoices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_order_ord_customer_id_fkey");

            entity.HasOne(d => d.OrdStatus).WithMany(p => p.OstPurchaseInvoices).HasConstraintName("ost_order_ord_status_id_fkey");
        });

        modelBuilder.Entity<OstPurchaseInvoiceItem>(entity =>
        {
            entity.HasKey(e => e.OriId).HasName("ost_order_item_pkey");

            entity.Property(e => e.OriId).HasDefaultValueSql("nextval('ost_order_item_ori_id_seq'::regclass)");

            entity.HasOne(d => d.OriOrder).WithMany(p => p.OstPurchaseInvoiceItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_order_item_ori_order_id_fkey");

            entity.HasOne(d => d.OriProduct).WithMany(p => p.OstPurchaseInvoiceItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_order_item_ori_product_id_fkey");
        });

        modelBuilder.Entity<OstPurchaseInvoiceStatus>(entity =>
        {
            entity.HasKey(e => e.OsId).HasName("ost_order_status_pkey");

            entity.Property(e => e.OsId).HasDefaultValueSql("nextval('ost_order_status_os_id_seq'::regclass)");
        });

        modelBuilder.Entity<OstPurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.PurId).HasName("ost_purchase_order_pkey");

            entity.Property(e => e.PurCreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.PurStatus).HasDefaultValueSql("'Pendiente'::character varying");
            entity.Property(e => e.PurTaxApplies).HasDefaultValue(true);

            entity.HasOne(d => d.PurSupplier).WithMany(p => p.OstPurchaseOrders)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_purchase_order_pur_supplier_id_fkey");
        });

        modelBuilder.Entity<OstPurchaseOrderItem>(entity =>
        {
            entity.HasKey(e => e.PuiId).HasName("ost_purchase_order_item_pkey");

            entity.HasOne(d => d.PoiVatRate).WithMany(p => p.OstPurchaseOrderItems).HasConstraintName("fk_poi_vat_rate");

            entity.HasOne(d => d.PuiProduct).WithMany(p => p.OstPurchaseOrderItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_purchase_order_item_pui_product_id_fkey");

            entity.HasOne(d => d.PuiPurchaseOrder).WithMany(p => p.OstPurchaseOrderItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_purchase_order_item_pui_purchase_order_id_fkey");
        });

        modelBuilder.Entity<OstPurchasePayment>(entity =>
        {
            entity.HasKey(e => e.PupId).HasName("ost_purchase_payment_pkey");

            entity.HasOne(d => d.PupPurchaseOrder).WithMany(p => p.OstPurchasePayments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_purchase_payment_pup_purchase_order_id_fkey");
        });

        modelBuilder.Entity<OstRetention>(entity =>
        {
            entity.HasKey(e => e.RetId).HasName("ost_retention_pkey");

            entity.HasOne(d => d.RetPurchaseOrder).WithMany(p => p.OstRetentions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_retention_ret_purchase_order_id_fkey");

            entity.HasOne(d => d.RetRetentionRate).WithMany(p => p.OstRetentions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_retention_ret_retention_rate_id_fkey");

            entity.HasOne(d => d.RetSaleInvoice).WithMany(p => p.OstRetentions).HasConstraintName("fk_ret_sale_invoice");
        });

        modelBuilder.Entity<OstRetentionRate>(entity =>
        {
            entity.HasKey(e => e.RtrId).HasName("ost_retention_rate_pkey");

            entity.HasOne(d => d.RtrRetentionType).WithMany(p => p.OstRetentionRates)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_retention_rate_rtr_retention_type_id_fkey");
        });

        modelBuilder.Entity<OstRetentionType>(entity =>
        {
            entity.HasKey(e => e.RttId).HasName("ost_retention_type_pkey");
        });

        modelBuilder.Entity<OstSaleInvoice>(entity =>
        {
            entity.HasKey(e => e.InvId).HasName("ost_invoice_pkey");

            entity.Property(e => e.InvId).HasDefaultValueSql("nextval('ost_invoice_inv_id_seq'::regclass)");

            entity.HasOne(d => d.InvOrder).WithMany(p => p.OstSaleInvoices)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_invoice_inv_order_id_fkey");
        });

        modelBuilder.Entity<OstSaleInvoiceItem>(entity =>
        {
            entity.HasKey(e => e.IniId).HasName("ost_invoice_item_pkey");

            entity.Property(e => e.IniId).HasDefaultValueSql("nextval('ost_invoice_item_ini_id_seq'::regclass)");

            entity.HasOne(d => d.IniInvoice).WithMany(p => p.OstSaleInvoiceItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_invoice_item_ini_invoice_id_fkey");

            entity.HasOne(d => d.IniProduct).WithMany(p => p.OstSaleInvoiceItems)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_invoice_item_ini_product_id_fkey");

            entity.HasOne(d => d.SiiVatRate).WithMany(p => p.OstSaleInvoiceItems).HasConstraintName("fk_sii_vat_rate");
        });

        modelBuilder.Entity<OstSupplier>(entity =>
        {
            entity.HasKey(e => e.SupId).HasName("ost_supplier_pkey");
        });

        modelBuilder.Entity<OstUser>(entity =>
        {
            entity.HasKey(e => e.UsrId).HasName("ost_user_pkey");

            entity.Property(e => e.UsrStatus).HasDefaultValueSql("'Activo'::character varying");

            entity.HasOne(d => d.UsrUserType).WithMany(p => p.OstUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ost_user_usr_user_type_id_fkey");
        });

        modelBuilder.Entity<OstUserType>(entity =>
        {
            entity.HasKey(e => e.UstId).HasName("ost_user_type_pkey");
        });

        modelBuilder.Entity<OstVatRate>(entity =>
        {
            entity.HasKey(e => e.VatId).HasName("ost_vat_rate_pkey");
        });

        modelBuilder.Entity<VwInvoiceTaxSummary>(entity =>
        {
            entity.ToView("vw_invoice_tax_summary");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
