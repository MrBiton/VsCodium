using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyApp;

public partial class CtotoContext : DbContext
{
    public CtotoContext()
    {
    }

    public CtotoContext(DbContextOptions<CtotoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductsOrder> ProductsOrders { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=Ctoto;Username=postgres;Password=1234");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrders).HasName("orders_pkey");

            entity.ToTable("orders", "Bliki");

            entity.Property(e => e.IdOrders).HasColumnName("id_orders");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("create_date");
            entity.Property(e => e.DeliveryAddress)
                .HasMaxLength(175)
                .HasColumnName("delivery_address");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.IdUsers).HasColumnName("id_users");
            entity.Property(e => e.Status)
                .HasMaxLength(75)
                .HasColumnName("status");
            entity.Property(e => e.TypeOfPayment)
                .HasMaxLength(75)
                .HasColumnName("type_of_payment");

            entity.HasOne(d => d.IdUsersNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdUsers)
                .HasConstraintName("orders_id_users_fkey");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProducts).HasName("products_pkey");

            entity.ToTable("products", "Bliki");

            entity.Property(e => e.IdProducts).HasColumnName("id_products");
            entity.Property(e => e.Description)
                .HasMaxLength(175)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(75)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
        });

        modelBuilder.Entity<ProductsOrder>(entity =>
        {
            entity.HasKey(e => e.IdProductsOrders).HasName("products_orders_pkey");

            entity.ToTable("products_orders", "Bliki");

            entity.Property(e => e.IdProductsOrders).HasColumnName("id_products_orders");
            entity.Property(e => e.IdOrders).HasColumnName("id_orders");
            entity.Property(e => e.IdProducts).HasColumnName("id_products");

            entity.HasOne(d => d.IdOrdersNavigation).WithMany(p => p.ProductsOrders)
                .HasForeignKey(d => d.IdOrders)
                .HasConstraintName("products_orders_id_orders_fkey");

            entity.HasOne(d => d.IdProductsNavigation).WithMany(p => p.ProductsOrders)
                .HasForeignKey(d => d.IdProducts)
                .HasConstraintName("products_orders_id_products_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUsers).HasName("users_pkey");

            entity.ToTable("users", "Bliki");

            entity.Property(e => e.IdUsers).HasColumnName("id_users");
            entity.Property(e => e.Email)
                .HasMaxLength(75)
                .HasColumnName("email");
            entity.Property(e => e.Middlename)
                .HasMaxLength(75)
                .HasColumnName("middlename");
            entity.Property(e => e.Name)
                .HasMaxLength(75)
                .HasColumnName("name");
            entity.Property(e => e.Phone)
                .HasMaxLength(75)
                .HasColumnName("phone");
            entity.Property(e => e.Role)
                .HasMaxLength(75)
                .HasColumnName("role");
            entity.Property(e => e.Surname)
                .HasMaxLength(75)
                .HasColumnName("surname");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
