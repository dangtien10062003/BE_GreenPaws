using Microsoft.EntityFrameworkCore;
using GreenPaws.Data.Entities;

namespace GreenPaws.Data;

public class GreenPawsDbContext : DbContext
{
    public GreenPawsDbContext(DbContextOptions<GreenPawsDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Vet> Vets { get; set; }
    public DbSet<Clinic> Clinics { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("gp");

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(256);
            entity.Property(e => e.DisplayName).HasColumnName("display_name").HasMaxLength(100);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(50);
            entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(50).IsRequired().HasDefaultValue("customer");
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.Property(e => e.ModifiedAt).HasColumnName("modified_at");
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Owner configuration
        modelBuilder.Entity<Owner>(entity =>
        {
            entity.ToTable("Owners");
            entity.HasKey(e => e.OwnerId);
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(400);
            entity.Property(e => e.City).HasColumnName("city").HasMaxLength(100);
            entity.Property(e => e.State).HasColumnName("state").HasMaxLength(100);
            entity.Property(e => e.PostalCode).HasColumnName("postal_code").HasMaxLength(30);
            entity.Property(e => e.EmergencyContact).HasColumnName("emergency_contact").HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasOne(e => e.User).WithOne(u => u.Owner).HasForeignKey<Owner>(e => e.UserId);
            entity.HasIndex(e => e.UserId).IsUnique();
        });

        // Pet configuration
        modelBuilder.Entity<Pet>(entity =>
        {
            entity.ToTable("Pets");
            entity.HasKey(e => e.PetId);
            entity.Property(e => e.PetId).HasColumnName("pet_id");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id").IsRequired();
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Species).HasColumnName("species").HasMaxLength(80);
            entity.Property(e => e.Breed).HasColumnName("breed").HasMaxLength(120);
            entity.Property(e => e.Sex).HasColumnName("sex").HasMaxLength(1);
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.MicrochipNumber).HasColumnName("microchip_number").HasMaxLength(100);
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasOne(e => e.Owner).WithMany(o => o.Pets).HasForeignKey(e => e.OwnerId);
            entity.HasIndex(e => e.OwnerId).HasDatabaseName("IX_Pets_OwnerId");
        });

        // Vet configuration
        modelBuilder.Entity<Vet>(entity =>
        {
            entity.ToTable("Vets");
            entity.HasKey(e => e.VetId);
            entity.Property(e => e.VetId).HasColumnName("vet_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.LicenseNumber).HasColumnName("license_number").HasMaxLength(100);
            entity.Property(e => e.Specialties).HasColumnName("specialties").HasMaxLength(400);
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasOne(e => e.User).WithOne(u => u.Vet).HasForeignKey<Vet>(e => e.UserId);
        });

        // Clinic configuration
        modelBuilder.Entity<Clinic>(entity =>
        {
            entity.ToTable("Clinics");
            entity.HasKey(e => e.ClinicId);
            entity.Property(e => e.ClinicId).HasColumnName("clinic_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(400);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(50);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(254);
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
        });

        // Service configuration
        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(e => e.ServiceId);
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(1000);
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes").IsRequired().HasDefaultValue(30);
            entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(10,2)").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
        });

        // Appointment configuration
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("Appointments");
            entity.HasKey(e => e.AppointmentId);
            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.PetId).HasColumnName("pet_id").IsRequired();
            entity.Property(e => e.ClinicId).HasColumnName("clinic_id");
            entity.Property(e => e.VetId).HasColumnName("vet_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.StartTime).HasColumnName("start_time").IsRequired();
            entity.Property(e => e.EndTime).HasColumnName("end_time");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50).IsRequired().HasDefaultValue("scheduled");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasOne(e => e.Pet).WithMany(p => p.Appointments).HasForeignKey(e => e.PetId);
            entity.HasOne(e => e.Clinic).WithMany(c => c.Appointments).HasForeignKey(e => e.ClinicId);
            entity.HasOne(e => e.Vet).WithMany(v => v.Appointments).HasForeignKey(e => e.VetId);
            entity.HasOne(e => e.Service).WithMany(s => s.Appointments).HasForeignKey(e => e.ServiceId);
            entity.HasOne(e => e.CreatedByUser).WithMany(u => u.CreatedAppointments).HasForeignKey(e => e.CreatedByUserId);
            entity.HasIndex(e => new { e.PetId, e.StartTime }).HasDatabaseName("IX_Appointments_Pet_StartTime");
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(e => e.ProductId);
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Sku).HasColumnName("sku").HasMaxLength(100);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(300).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(2000);
            entity.Property(e => e.Price).HasColumnName("price").HasColumnType("decimal(10,2)").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.WeightGrams).HasColumnName("weight_grams");
            entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.HasIndex(e => e.Sku).IsUnique();
            entity.HasIndex(e => e.Name).HasDatabaseName("IX_Products_Name");
        });

        // Supplier configuration
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers");
            entity.HasKey(e => e.SupplierId);
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(300).IsRequired();
            entity.Property(e => e.ContactName).HasColumnName("contact_name").HasMaxLength(200);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(50);
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(254);
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(400);
        });

        // Inventory configuration
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.ToTable("Inventory");
            entity.HasKey(e => e.InventoryId);
            entity.Property(e => e.InventoryId).HasColumnName("inventory_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id").IsRequired();
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.ReorderLevel).HasColumnName("reorder_level").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.LastReceivedAt).HasColumnName("last_received_at");
            entity.HasOne(e => e.Product).WithMany(p => p.Inventories).HasForeignKey(e => e.ProductId);
            entity.HasOne(e => e.Supplier).WithMany(s => s.Inventories).HasForeignKey(e => e.SupplierId);
            entity.HasIndex(e => e.ProductId).HasDatabaseName("IX_Inventory_Product");
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(e => e.OrderId);
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.OrderDate).HasColumnName("order_date").IsRequired();
            entity.Property(e => e.TotalAmount).HasColumnName("total_amount").HasColumnType("decimal(12,2)").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50).IsRequired().HasDefaultValue("new");
            entity.Property(e => e.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.HasOne(e => e.Owner).WithMany(o => o.Orders).HasForeignKey(e => e.OwnerId);
            entity.HasOne(e => e.CreatedByUser).WithMany(u => u.CreatedOrders).HasForeignKey(e => e.CreatedByUserId);
            entity.HasIndex(e => new { e.OwnerId, e.OrderDate }).HasDatabaseName("IX_Orders_Owner_Date");
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.HasKey(e => e.OrderItemId);
            entity.Property(e => e.OrderItemId).HasColumnName("order_item_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id").IsRequired();
            entity.Property(e => e.ProductId).HasColumnName("product_id").IsRequired();
            entity.Property(e => e.UnitPrice).HasColumnName("unit_price").HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(e => e.Quantity).HasColumnName("quantity").IsRequired().HasDefaultValue(1);
            entity.HasOne(e => e.Order).WithMany(o => o.OrderItems).HasForeignKey(e => e.OrderId);
            entity.HasOne(e => e.Product).WithMany(p => p.OrderItems).HasForeignKey(e => e.ProductId);
        });

        // Invoice configuration
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.ToTable("Invoices");
            entity.HasKey(e => e.InvoiceId);
            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.InvoiceDate).HasColumnName("invoice_date").IsRequired();
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("decimal(12,2)").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.PaidAmount).HasColumnName("paid_amount").HasColumnType("decimal(12,2)").IsRequired().HasDefaultValue(0);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50).IsRequired().HasDefaultValue("unpaid");
            entity.HasOne(e => e.Order).WithMany(o => o.Invoices).HasForeignKey(e => e.OrderId);
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");
            entity.HasKey(e => e.AuditId);
            entity.Property(e => e.AuditId).HasColumnName("audit_id");
            entity.Property(e => e.ObjectType).HasColumnName("object_type").HasMaxLength(100);
            entity.Property(e => e.ObjectId).HasColumnName("object_id").HasMaxLength(100);
            entity.Property(e => e.Action).HasColumnName("action").HasMaxLength(50).IsRequired();
            entity.Property(e => e.ChangedByUserId).HasColumnName("changed_by_user_id");
            entity.Property(e => e.ChangedAt).HasColumnName("changed_at").IsRequired();
            entity.Property(e => e.ChangeDetails).HasColumnName("change_details");
            entity.HasOne(e => e.ChangedByUser).WithMany(u => u.AuditLogs).HasForeignKey(e => e.ChangedByUserId);
        });
    }
}
