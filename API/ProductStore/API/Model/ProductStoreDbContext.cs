using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API.Model;

public partial class ProductStoreDbContext : DbContext
{
    public ProductStoreDbContext()
    {
    }

    public ProductStoreDbContext(DbContextOptions<ProductStoreDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Menu> Menus { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // 1. Đọc từ file appsettings.json nếu có
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // 2. Nếu không thấy trong json, dùng chuỗi mặc định trỏ vào .\SQLEXPRESS01
            if (string.IsNullOrEmpty(connectionString))
            {
                connectionString = "Data Source=DESKTOP-VFNTOVA;Initial Catalog=ProductStoreDb;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=30;Encrypt=True;";
            }

            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC07656F5634");

            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Menu).WithMany(p => p.Categories)
                .HasForeignKey(d => d.MenuId)
                .HasConstraintName("FK__Categorie__MenuI__267ABA7A");
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Menus__3214EC075FD14BDB");

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Products__3214EC070515AD52");

            entity.Property(e => e.HoverImageUrl).HasMaxLength(500);
            entity.Property(e => e.MainImageUrl).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK__Products__Catego__29572725");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
