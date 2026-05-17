using Microsoft.EntityFrameworkCore;
using pcs_management.Entities;

namespace pcs_management.data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {}
    
    public AppDbContext(DbContextOptions options) : base(options)
    {}
    
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }
    public DbSet<PC> PCs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComponentType>(ct =>
        {
            ct.HasKey(c => c.Id);
            ct.Property(c => c.Abbreviation).HasMaxLength(30).IsRequired();
            ct.Property(c => c.Name).HasMaxLength(150).IsRequired();

            ct.ToTable("ComponentTypes");
        });

        modelBuilder.Entity<ComponentManufacturer>(cm =>
        {
            cm.HasKey(c => c.Id);
            cm.Property(c => c.Abbreviation).HasMaxLength(30).IsRequired();
            cm.Property(c => c.FullName).HasMaxLength(300).IsRequired();
            cm.Property(c => c.FoundationDate).HasColumnType("date").IsRequired();

            cm.ToTable("ComponentManufacturers");
        });

        modelBuilder.Entity<Component>(com =>
        {
            com.HasKey(c => c.Code);
            com.Property(c => c.Code).HasColumnType("char(10)").IsRequired();
            com.Property(c => c.Name).HasMaxLength(300).IsRequired();
            com.Property(c => c.Description).HasColumnType("nvarchar(max)").IsRequired();
            
            com.HasOne(c => c.ComponentType)
                .WithMany(c => c.Components)
                .HasForeignKey(c => c.ComponentTypesId)
                .OnDelete(DeleteBehavior.Cascade);

            com.HasOne(c => c.ComponentManufacturer)
                .WithMany(c => c.Components)
                .HasForeignKey(c => c.ComponentManufacturersId)
                .OnDelete(DeleteBehavior.Cascade);
            
            com.ToTable("Components");

        });
        
        modelBuilder.Entity<PC>(pc =>
        {
            pc.HasKey(p => p.Id);
            pc.Property(p => p.Name).HasMaxLength(50).IsRequired();
            pc.Property(p => p.Weight).HasColumnType("float(5)").IsRequired();
            pc.Property(p => p.Warranty).IsRequired();
            pc.Property(p => p.CreatedAt).HasColumnType("date").IsRequired();
            pc.Property(p => p.Stock).IsRequired();
            
            pc.ToTable("PCs");
        });

        modelBuilder.Entity<PCComponent>(pcc =>
        {
            pcc.HasKey(pc => new { pc.PCId, pc.ComponentCode });
            pcc.Property(pc => pc.Amount).IsRequired();
            
            pcc.HasOne(pc => pc.PC)
                .WithMany(pc => pc.Components)
                .HasForeignKey(pc => pc.PCId)
                .OnDelete(DeleteBehavior.Cascade);;

            pcc.HasOne(pc => pc.Component)
                .WithMany(pc => pc.PCComponents)
                .HasForeignKey(pc => pc.ComponentCode)
                .OnDelete(DeleteBehavior.Cascade);;
            
            pcc.ToTable("PCComponents");
        });
        
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" },
            new ComponentType { Id = 4, Abbreviation = "SSD", Name = "Solid State Drive" }
        );
        
        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "Intel", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturer { Id = 3, Abbreviation = "NVIDIA", FullName = "NVIDIA Corporation", FoundationDate = new DateTime(1993, 4, 5) },
            new ComponentManufacturer { Id = 4, Abbreviation = "Samsung", FullName = "Samsung Electronics", FoundationDate = new DateTime(1969, 1, 13) }
        );
        
        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU0000001", Name = "Intel Core i9-13900K", Description = "High-end desktop processor, 24 cores", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component { Code = "CPU0000002", Name = "AMD Ryzen 9 7950X", Description = "High-end desktop processor, 16 cores", ComponentManufacturersId = 2, ComponentTypesId = 1 },
            new Component { Code = "GPU0000001", Name = "NVIDIA GeForce RTX 4090", Description = "Flagship consumer GPU", ComponentManufacturersId = 3, ComponentTypesId = 2 },
            new Component { Code = "RAM0000001", Name = "Samsung DDR5-6000 32GB", Description = "High-speed DDR5 memory kit", ComponentManufacturersId = 4, ComponentTypesId = 3 },
            new Component { Code = "SSD0000001", Name = "Samsung 990 Pro 2TB", Description = "NVMe PCIe 4.0 SSD", ComponentManufacturersId = 4, ComponentTypesId = 4 }
        );
        
        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "WorkStation Pro", Weight = 8.5, Warranty = 24, CreatedAt = new DateTime(2024, 1, 15), Stock = 10 },
            new PC { Id = 2, Name = "Gaming Beast X", Weight = 10.2, Warranty = 12, CreatedAt = new DateTime(2024, 3, 22), Stock = 5 },
            new PC { Id = 3, Name = "Office Basic", Weight = 5.1, Warranty = 36, CreatedAt = new DateTime(2023, 11, 5), Stock = 20 },
            new PC { Id = 4, Name = "Creator Studio", Weight = 9.0, Warranty = 24, CreatedAt = new DateTime(2024, 6, 1), Stock = 7 }
        );
        
        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PCComponent { PCId = 1, ComponentCode = "SSD0000001", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "CPU0000002", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "RAM0000001", Amount = 1 },
            new PCComponent { PCId = 4, ComponentCode = "CPU0000002", Amount = 1 },
            new PCComponent { PCId = 4, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 4, ComponentCode = "SSD0000001", Amount = 2 }
        );
        
        base.OnModelCreating(modelBuilder);
    }
}