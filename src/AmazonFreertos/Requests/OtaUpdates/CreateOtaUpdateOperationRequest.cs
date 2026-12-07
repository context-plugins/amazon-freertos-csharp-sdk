using AmazonFreertos.Models;

namespace AmazonFreertos.Requests.OtaUpdates;

/// <summary>
/// The inputs of the CreateOtaUpdate operation.
/// </summary>
public sealed record CreateOtaUpdateOperationRequest
{
    public required CreateOtaUpdateRequest Body { get; init; }
}
