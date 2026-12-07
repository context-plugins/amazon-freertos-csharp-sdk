using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonFreertos.Core.Extensions;
using AmazonFreertos.Core.Models;
using AmazonFreertos.Models.Enums;

namespace AmazonFreertos.Models;

/// <summary>
/// An over-the-air (OTA) firmware update job for FreeRTOS devices.
/// </summary>
public record OtaUpdate
{
    [JsonPropertyName("otaUpdateId")]
    public required string OtaUpdateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateArn")]
    public string? OtaUpdateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otaUpdateStatus")]
    public OtaUpdateStatus? OtaUpdateStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("targets")]
    public required IReadOnlyList<string> Targets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocols")]
    public IReadOnlyList<Protocol>? Protocols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobId")]
    public string? AwsIotJobId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsIotJobArn")]
    public string? AwsIotJobArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OtaUpdate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OtaUpdateId.ValueEquals(other.OtaUpdateId)
            && OtaUpdateArn.ValueEquals(other.OtaUpdateArn)
            && OtaUpdateStatus.ValueEquals(other.OtaUpdateStatus)
            && Description.ValueEquals(other.Description)
            && Targets.ValueEquals(other.Targets)
            && Protocols.ValueEquals(other.Protocols)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AwsIotJobId.ValueEquals(other.AwsIotJobId)
            && AwsIotJobArn.ValueEquals(other.AwsIotJobArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OtaUpdateId);
        hash.AddValue(OtaUpdateArn);
        hash.AddValue(OtaUpdateStatus);
        hash.AddValue(Description);
        hash.AddValue(Targets);
        hash.AddValue(Protocols);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AwsIotJobId);
        hash.AddValue(AwsIotJobArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
