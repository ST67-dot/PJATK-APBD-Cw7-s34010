using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt) {
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<PcComponent> PCComponents { get; set; }
    public DbSet<Pc> PCs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Procesor"
            },
            new ComponentType {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Karta graficzna"
            },
            new ComponentType {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Pamięć RAM"
            }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer {
                Id = 1,
                Abbreviation = "INTC",
                FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturer {
                Id = 2,
                Abbreviation = "NVDA",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturer {
                Id = 3,
                Abbreviation = "KING",
                FullName = "Kingston Technology",
                FoundationDate = new DateTime(1987, 10, 17)
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component {
                Code = "CPU0000001",
                Name = "Intel Core i7",
                Description = "Procesor 8-rdzeniowy",
                ComponentManufacturerId = 1,
                ComponentTypeId = 1
            },
            new Component {
                Code = "GPU0000001",
                Name = "RTX 4070",
                Description = "Karta graficzna gamingowa",
                ComponentManufacturerId = 2,
                ComponentTypeId = 2
            },
            new Component {
                Code = "RAM0000001",
                Name = "Kingston Fury 16GB",
                Description = "Pamięć DDR4 16GB",
                ComponentManufacturerId = 3,
                ComponentTypeId = 3
            }
        );

        modelBuilder.Entity<Pc>().HasData(
            new Pc {
                Id = 1,
                Name = "Gaming Beast",
                Weight = 12.5f,
                Warranty = 24,
                CreatedAt = new DateTime(2024, 1, 10, 12, 0, 0),
                Stock = 5
            },
            new Pc {
                Id = 2,
                Name = "Office Pro",
                Weight = 8.2f,
                Warranty = 36,
                CreatedAt = new DateTime(2024, 2, 15, 9, 30, 0),
                Stock = 10
            },
            new Pc {
                Id = 3,
                Name = "Mini PC",
                Weight = 4.7f,
                Warranty = 12,
                CreatedAt = new DateTime(2024, 3, 20, 15, 45, 0),
                Stock = 7
            }
        );

        modelBuilder.Entity<PcComponent>().HasData(
            new PcComponent {
                PCId = 1,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PcComponent {
                PCId = 1,
                ComponentCode = "GPU0000001",
                Amount = 1
            },
            new PcComponent {
                PCId = 2,
                ComponentCode = "RAM0000001",
                Amount = 2
            }
        );
    }
}