using System.Text.Json.Serialization;
using Soenneker.Telnyx.Blazor.WebRtc.Enums;

namespace Soenneker.Telnyx.Blazor.WebRtc.Configuration;

/// <summary>Signaling endpoint to warm before connecting. Match the intended client's settings.</summary>
public sealed class TelnyxConnectionOptions
{
    [JsonPropertyName("host")]
    public string? Host { get; set; }

    [JsonPropertyName("env")]
    public TelnyxEnvironment Environment { get; set; } = TelnyxEnvironment.Production;

    /// <summary>Optional signaling region from <see cref="TelnyxRegion"/>.</summary>
    [JsonPropertyName("region")]
    public TelnyxRegion? Region { get; set; }
}
