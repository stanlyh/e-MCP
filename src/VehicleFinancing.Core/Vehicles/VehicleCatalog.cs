using Microsoft.EntityFrameworkCore;
using VehicleFinancing.Core.Data;

namespace VehicleFinancing.Core.Vehicles;

public sealed class VehicleCatalog(FinancingDbContext db)
{
    public const int MaxResults = 20;

    public async Task<IReadOnlyList<Vehicle>> SearchAsync(
        VehicleCategory? category, string? make, decimal? maxPrice, CancellationToken cancellationToken)
    {
        if (maxPrice <= 0)
            throw new DomainException("maxPrice must be greater than 0.");

        var query = db.Vehicles.AsNoTracking();

        if (category is not null)
            query = query.Where(v => v.Category == category);
        if (!string.IsNullOrWhiteSpace(make))
        {
            var normalizedMake = make.Trim().ToLowerInvariant();
            query = query.Where(v => v.Make.ToLower() == normalizedMake);
        }
        if (maxPrice is not null)
            query = query.Where(v => v.Price <= maxPrice);

        return await query
            .OrderBy(v => v.Price)
            .ThenBy(v => v.Id)
            .Take(MaxResults)
            .ToListAsync(cancellationToken);
    }
}
