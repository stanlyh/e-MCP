using System.Text.Json.Serialization;
using VehicleFinancing.Core.Vehicles;

namespace VehicleFinancing.Core.Leads;

[JsonConverter(typeof(JsonStringEnumConverter<LeadStatus>))]
public enum LeadStatus
{
    New,
    Contacted,
    Qualified,
    Proposal,
    Negotiation,
    Converted,
    Disqualified,
    Lost
}

public sealed class Lead
{
    public int Id { get; init; }
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public string? Phone { get; init; }
    public LeadStatus Status { get; init; } = LeadStatus.New;
    public int? VehicleId { get; init; }
    public Vehicle? Vehicle { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
