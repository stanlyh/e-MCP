using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VehicleFinancing.Core.Data;
using VehicleFinancing.Core.Leads;
using VehicleFinancing.Core.Quotes;
using VehicleFinancing.Core.Vehicles;

var builder = Host.CreateApplicationBuilder(args);

// stdout is reserved for the MCP protocol, so logs go to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

// The MCP client decides the working directory, so the default path must be absolute.
// Override it with the VehicleFinancing__DatabasePath environment variable.
var databasePath = Path.GetFullPath(
    builder.Configuration["VehicleFinancing:DatabasePath"]
    ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "VehicleFinancing",
        "vehicle-financing.db"));
Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

var connectionString = new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString();
builder.Services.AddDbContext<FinancingDbContext>(o => o.UseSqlite(connectionString));
builder.Services.AddScoped<VehicleCatalog>();
builder.Services.AddScoped<LeadService>();
builder.Services.AddSingleton<QuoteCalculator>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

var host = builder.Build();

await using (var scope = host.Services.CreateAsyncScope())
{
    // Creates the schema and sample vehicles on first run. It does not apply later model changes.
    await scope.ServiceProvider.GetRequiredService<FinancingDbContext>().Database.EnsureCreatedAsync();
}

await host.RunAsync();
