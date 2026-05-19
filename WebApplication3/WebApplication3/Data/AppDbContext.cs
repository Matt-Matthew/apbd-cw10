using Microsoft.EntityFrameworkCore;
using WebApplication3.Entities;
namespace WebApplication3.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    
    public DbSet<PC> Pcs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PCComponent>().HasKey(pc => new {pc.PCId, pc.ComponentCode});
        
        modelBuilder.Entity<ComponentManufacturer>().HasData(new List<ComponentManufacturer>()
        {
            new ComponentManufacturer()
            {
                Id = 1, Abbreviation = "AMD", FullName = "Advance Micro Devices",
                FoundationDate = new DateTime(1970, 03, 21)
            },
            new ComponentManufacturer()
            {
                Id = 2, Abbreviation = "NVIDIA", FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1990, 02, 3)
            },
            new ComponentManufacturer()
            {
                Id = 3, Abbreviation = "Intel", FullName = "Intel Corporation",
                FoundationDate = new DateTime(1975, 01, 25)
            }

        });
        
        modelBuilder.Entity<ComponentType>().HasData(new List<ComponentType>()
        {
            new ComponentType() { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType() { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType() { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        });
        
        modelBuilder.Entity<PC>().HasData(new List<PC>()
        {
            new PC()
            {
                Id = 1, Name = "PC 1", Weight = 12.5, Warranty = 24, CreatedAt = new DateTime(2021, 05, 25),
                Stock = 1000
            },
            new PC()
            {
                Id = 2, Name = "PC 2", Weight = 20, Warranty = 36, CreatedAt = new DateTime(2023, 03, 20), Stock = 400
            },
            new PC()
            {
                Id = 3, Name = "PC 3", Weight = 40, Warranty = 60, CreatedAt = new DateTime(2025, 03, 21), Stock = 10
            }
        });
        modelBuilder.Entity<Component>().HasData(new List<Component>()
        {
            new Component()
            {
                Code = "CPU01", Name = "Ryzen 9 9950X3D", Description = "Gaming processor 16 cores",
                ComponentManufacturersId = 1, ComponentTypesId = 1
            },
            new Component()
            {
                Code = "GPU01", Name = "RTX 5090", Description = "Gamin GPU",
                ComponentManufacturersId = 2, ComponentTypesId = 2
            },
            new Component()
            {
                Code = "RAM01", Name = "DDR5 8000 MT/s", Description = "Gaming ram 128 GB",
                ComponentManufacturersId = 3, ComponentTypesId = 3
            }
        });
        
        modelBuilder.Entity<PCComponent>().HasData(new List<PCComponent>()
        {
            new PCComponent() { PCId = 1, ComponentCode = "CPU01", Amount = 1 },
            new PCComponent() { PCId = 2, ComponentCode = "GPU01", Amount = 1 },
            new PCComponent() { PCId = 3, ComponentCode = "RAM01", Amount = 4 },
        });
    }
}