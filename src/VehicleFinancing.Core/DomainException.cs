namespace VehicleFinancing.Core;

/// <summary>A business rule was broken. The message is safe to show to the caller.</summary>
public sealed class DomainException(string message) : Exception(message);
