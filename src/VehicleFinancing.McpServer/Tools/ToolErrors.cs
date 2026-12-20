using ModelContextProtocol;
using VehicleFinancing.Core;

namespace VehicleFinancing.McpServer.Tools;

/// <summary>
/// Turns business errors into <see cref="McpException"/>, whose message reaches the model so it can
/// correct the call. The SDK hides the message of any other exception.
/// </summary>
internal static class ToolErrors
{
    public static async Task<T> TranslateAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
        }
        catch (DomainException ex)
        {
            throw new McpException(ex.Message, ex);
        }
    }
}
