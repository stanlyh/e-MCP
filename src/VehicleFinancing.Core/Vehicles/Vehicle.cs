using System.Text.Json.Serialization;

namespace VehicleFinancing.Core.Vehicles;

[JsonConverter(typeof(JsonStringEnumConverter<VehicleCategory>))]
public enum VehicleCategory
{
    Sedan,
    Suv,
    Pickup,
    Hatchback
}

public sealed class Vehicle
{
    public int Id { get; init; }
    public required string Make { get; init; }
    public required string Model { get; init; }
    public required int Year { get; init; }
    public required VehicleCategory Category { get; init; }
    public required decimal Price { get; init; }
}
