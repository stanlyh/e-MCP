using System.ComponentModel;
using ModelContextProtocol.Server;
using VehicleFinancing.Core.Vehicles;

namespace VehicleFinancing.McpServer.Tools;

[McpServerToolType]
public sealed class VehicleTools(VehicleCatalog catalog)
{
    [McpServerTool(Name = "search_vehicles", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Searches the vehicle catalog, cheapest first. Returns at most 20 vehicles.")]
    public Task<IReadOnlyList<Vehicle>> SearchVehicles(
        [Description("Vehicle category")] VehicleCategory? category = null,
        [Description("Exact make, case-insensitive, e.g. Toyota")] string? make = null,
        [Description("Maximum price, inclusive")] decimal? maxPrice = null,
        CancellationToken cancellationToken = default) =>
        ToolErrors.TranslateAsync(() => catalog.SearchAsync(category, make, maxPrice, cancellationToken));
}
