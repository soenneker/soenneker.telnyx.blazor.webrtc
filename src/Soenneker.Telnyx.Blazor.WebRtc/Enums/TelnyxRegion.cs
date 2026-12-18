using Soenneker.Gen.EnumValues;

namespace Soenneker.Telnyx.Blazor.WebRtc.Enums;

/// <summary>Telnyx signaling and TURN region identifiers.</summary>
[EnumValue<string>]
public sealed partial class TelnyxRegion
{
    // Prevent JSON source generation from assuming an implicit public constructor.
    private TelnyxRegion() => throw new System.NotSupportedException("Use a declared enum value.");

    public static readonly TelnyxRegion Europe = new("eu");
    public static readonly TelnyxRegion UsCentral = new("us-central");
    public static readonly TelnyxRegion UsEast = new("us-east");
    public static readonly TelnyxRegion UsWest = new("us-west");
    public static readonly TelnyxRegion SiliconValley = new("sv");
    public static readonly TelnyxRegion CanadaCentral = new("ca-central");
    public static readonly TelnyxRegion AsiaPacific = new("apac");
    public static readonly TelnyxRegion Asia = new("asia");
    /// <summary>Deprecated by Telnyx. Use <see cref="Asia"/> instead.</summary>
    public static readonly TelnyxRegion SouthAsia = new("south-asia");
    public static readonly TelnyxRegion India = new("in");
    public static readonly TelnyxRegion Australia = new("au");
    public static readonly TelnyxRegion Sydney = new("sy");
    public static readonly TelnyxRegion MiddleEast = new("me");
}
