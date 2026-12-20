using Microsoft.EntityFrameworkCore;
using VehicleFinancing.Core.Leads;
using VehicleFinancing.Core.Vehicles;

namespace VehicleFinancing.Core.Data;

public sealed class FinancingDbContext(DbContextOptions<FinancingDbContext> options) : DbContext(options)
{
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Lead> Leads => Set<Lead>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Vehicle>(vehicle =>
        {
            vehicle.Property(v => v.Category).HasConversion<string>();
            vehicle.HasData(SampleVehicles);
        });

        modelBuilder.Entity<Lead>(lead =>
        {
            lead.Property(l => l.Status).HasConversion<string>();
            lead.HasIndex(l => l.Email).IsUnique();

            // SQLite does not store the DateTime kind, so restore it when reading.
            lead.Property(l => l.CreatedAtUtc)
                .HasConversion(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
        });
    }

    private static readonly Vehicle[] SampleVehicles =
    [
        new() { Id = 1, Make = "Toyota", Model = "Corolla", Year = 2024, Category = VehicleCategory.Sedan, Price = 22500 },
        new() { Id = 2, Make = "Toyota", Model = "RAV4", Year = 2023, Category = VehicleCategory.Suv, Price = 29800 },
        new() { Id = 3, Make = "Toyota", Model = "Hilux", Year = 2023, Category = VehicleCategory.Pickup, Price = 36500 },
        new() { Id = 4, Make = "Hyundai", Model = "Tucson", Year = 2022, Category = VehicleCategory.Suv, Price = 24500 },
        new() { Id = 5, Make = "Hyundai", Model = "Accent", Year = 2023, Category = VehicleCategory.Sedan, Price = 16900 },
        new() { Id = 6, Make = "Kia", Model = "Sportage", Year = 2022, Category = VehicleCategory.Suv, Price = 23900 },
        new() { Id = 7, Make = "Kia", Model = "Rio", Year = 2023, Category = VehicleCategory.Hatchback, Price = 15800 },
        new() { Id = 8, Make = "Nissan", Model = "Frontier", Year = 2022, Category = VehicleCategory.Pickup, Price = 31200 },
        new() { Id = 9, Make = "Nissan", Model = "Kicks", Year = 2024, Category = VehicleCategory.Suv, Price = 21700 },
        new() { Id = 10, Make = "Mazda", Model = "CX-5", Year = 2024, Category = VehicleCategory.Suv, Price = 32400 }
    ];
}
