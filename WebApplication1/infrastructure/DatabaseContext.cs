using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt) {
    public DbSet<ComponentManufacturers> ComponentManufacturers { get; set; }
    public DbSet<Components> Components { get; set; }
    public DbSet<ComponentTypes> ComponentTypes { get; set; }
    public DbSet<PCComponents> PCComponents { get; set; }
    public DbSet<PCs> PCs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ComponentTypes>().HasData(
            new ComponentTypes {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Procesor"
            },
            new ComponentTypes {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Karta graficzna"
            },
            new ComponentTypes {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Pamięć RAM"
            }
        );

        modelBuilder.Entity<ComponentManufacturers>().HasData(
            new ComponentManufacturers {
                Id = 1,
                Abbreviation = "INTC",
                FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturers {
                Id = 2,
                Abbreviation = "NVDA",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            },
            new ComponentManufacturers {
                Id = 3,
                Abbreviation = "KING",
                FullName = "Kingston Technology",
                FoundationDate = new DateTime(1987, 10, 17)
            }
        );

        modelBuilder.Entity<Components>().HasData(
            new Components {
                Code = "CPU0000001",
                Name = "Intel Core i7",
                Description = "Procesor 8-rdzeniowy",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Components {
                Code = "GPU0000001",
                Name = "RTX 4070",
                Description = "Karta graficzna gamingowa",
                ComponentManufacturersId = 2,
                ComponentTypesId = 2
            },
            new Components {
                Code = "RAM0000001",
                Name = "Kingston Fury 16GB",
                Description = "Pamięć DDR4 16GB",
                ComponentManufacturersId = 3,
                ComponentTypesId = 3
            }
        );

        modelBuilder.Entity<PCs>().HasData(
            new PCs {
                Id = 1,
                Name = "Gaming Beast",
                Weight = 12.5f,
                Warranty = 24,
                CreatedAt = new DateTime(2024, 1, 10, 12, 0, 0),
                Stock = 5
            },
            new PCs {
                Id = 2,
                Name = "Office Pro",
                Weight = 8.2f,
                Warranty = 36,
                CreatedAt = new DateTime(2024, 2, 15, 9, 30, 0),
                Stock = 10
            },
            new PCs {
                Id = 3,
                Name = "Mini PC",
                Weight = 4.7f,
                Warranty = 12,
                CreatedAt = new DateTime(2024, 3, 20, 15, 45, 0),
                Stock = 7
            }
        );

        modelBuilder.Entity<PCComponents>().HasData(
            new PCComponents {
                PCId = 1,
                ComponentCode = "CPU0000001",
                Amount = 1
            },
            new PCComponents {
                PCId = 1,
                ComponentCode = "GPU0000001",
                Amount = 1
            },
            new PCComponents {
                PCId = 2,
                ComponentCode = "RAM0000001",
                Amount = 2
            }
        );
    }
}