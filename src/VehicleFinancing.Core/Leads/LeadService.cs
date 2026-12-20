using System.Net.Mail;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VehicleFinancing.Core.Data;

namespace VehicleFinancing.Core.Leads;

public sealed class LeadService(FinancingDbContext db)
{
    public const int MaxResults = 20;

    private const int SqliteUniqueConstraintError = 2067;

    public async Task<Lead> CreateAsync(
        string fullName, string email, string? phone, int? vehicleId, CancellationToken cancellationToken)
    {
        fullName = fullName.Trim();
        email = email.Trim().ToLowerInvariant();

        if (fullName.Length is 0 or > 200)
            throw new DomainException("fullName must have between 1 and 200 characters.");
        if (email.Length > 254 || !MailAddress.TryCreate(email, out var parsed) || parsed.Address != email)
            throw new DomainException("email is not a valid address.");
        if (phone?.Length > 30)
            throw new DomainException("phone must have at most 30 characters.");
        if (vehicleId is not null && !await db.Vehicles.AnyAsync(v => v.Id == vehicleId, cancellationToken))
            throw new DomainException($"Vehicle {vehicleId} does not exist.");

        var lead = new Lead
        {
            FullName = fullName,
            Email = email,
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            VehicleId = vehicleId,
            CreatedAtUtc = DateTime.UtcNow
        };
        db.Leads.Add(lead);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        // The unique index is the single source of truth, so concurrent calls cannot create duplicates.
        catch (DbUpdateException ex)
            when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: SqliteUniqueConstraintError })
        {
            throw new DomainException("A lead with this email already exists.");
        }

        return lead;
    }

    public async Task<IReadOnlyList<Lead>> ListAsync(LeadStatus? status, CancellationToken cancellationToken)
    {
        var query = db.Leads.AsNoTracking();

        if (status is not null)
            query = query.Where(l => l.Status == status);

        return await query
            .OrderByDescending(l => l.Id)
            .Take(MaxResults)
            .ToListAsync(cancellationToken);
    }
}
