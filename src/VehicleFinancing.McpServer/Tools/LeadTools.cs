using System.ComponentModel;
using ModelContextProtocol.Server;
using VehicleFinancing.Core.Leads;

namespace VehicleFinancing.McpServer.Tools;

/// <summary>Lead as seen by the model. Email and phone are left out on purpose.</summary>
public sealed record LeadSummary(int Id, string FullName, LeadStatus Status, int? VehicleId, DateTime CreatedAtUtc)
{
    public static LeadSummary From(Lead lead) =>
        new(lead.Id, lead.FullName, lead.Status, lead.VehicleId, lead.CreatedAtUtc);
}

[McpServerToolType]
public sealed class LeadTools(LeadService leads)
{
    [McpServerTool(Name = "create_lead", ReadOnly = false, Destructive = false, Idempotent = false,
        OpenWorld = false, UseStructuredContent = true)]
    [Description("Saves a new sales lead with status New. Fails if the email is already registered.")]
    public Task<LeadSummary> CreateLead(
        [Description("Full name of the person")] string fullName,
        [Description("Email address. Ask the user for it, never invent it")] string email,
        [Description("Phone number")] string? phone = null,
        [Description("Id of the vehicle of interest, from search_vehicles")] int? vehicleId = null,
        CancellationToken cancellationToken = default) =>
        ToolErrors.TranslateAsync(async () =>
            LeadSummary.From(await leads.CreateAsync(fullName, email, phone, vehicleId, cancellationToken)));

    [McpServerTool(Name = "list_leads", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Lists the 20 most recent leads, newest first. Contact details are not included.")]
    public Task<List<LeadSummary>> ListLeads(
        [Description("Only leads with this status")] LeadStatus? status = null,
        CancellationToken cancellationToken = default) =>
        ToolErrors.TranslateAsync(async () =>
            (await leads.ListAsync(status, cancellationToken)).Select(LeadSummary.From).ToList());
}
