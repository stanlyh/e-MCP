using System.ComponentModel;
using ModelContextProtocol.Server;
using VehicleFinancing.Core.Quotes;

namespace VehicleFinancing.McpServer.Tools;

[McpServerToolType]
public sealed class QuoteTools(QuoteCalculator calculator)
{
    [McpServerTool(Name = "calculate_quote", ReadOnly = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Calculates the fixed monthly payment for a vehicle loan. Does not save anything.")]
    public Task<QuoteResult> CalculateQuote(
        [Description("Vehicle price")] decimal price,
        [Description("Down payment, lower than the price")] decimal downPayment,
        [Description("Annual interest rate as a percentage, e.g. 12.5")] decimal annualRate,
        [Description("Term in months, 6 to 84")] int months) =>
        ToolErrors.TranslateAsync(() =>
            Task.FromResult(calculator.Calculate(price, downPayment, annualRate, months)));
}
