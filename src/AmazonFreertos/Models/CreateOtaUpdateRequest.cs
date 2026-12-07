using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonFreertos.Core.Extensions;
using AmazonFreertos.Core.Models;
using AmazonFreertos.Models.Enums;

namespace AmazonFreertos.Models;

public record CreateOtaUpdateRequest
{
    [JsonPropertyName("otaUpdateId")]
    public required string OtaUpdateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public IReadOnlyList<string>? Protocols { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetSelection")]
    public TargetSelection? TargetSelection { get; init; }

    [JsonPropertyName("files")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Files
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateOtaUpdateRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OtaUpdateId.ValueEquals(other.OtaUpdateId)
            && Description.ValueEquals(other.Description)
            && Targets.ValueEquals(other.Targets)
            && Protocols.ValueEquals(other.Protocols)
            && TargetSelection.ValueEquals(other.TargetSelection)
            && Files.ValueEquals(other.Files)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OtaUpdateId);
        hash.AddValue(Description);
        hash.AddValue(Targets);
        hash.AddValue(Protocols);
        hash.AddValue(TargetSelection);
        hash.AddValue(Files);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
