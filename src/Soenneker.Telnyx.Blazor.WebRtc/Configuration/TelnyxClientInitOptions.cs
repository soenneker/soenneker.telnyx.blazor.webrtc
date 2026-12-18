using System.Collections.Generic;
using System.Text.Json.Serialization;
using Soenneker.Telnyx.Blazor.WebRtc.Enums;

namespace Soenneker.Telnyx.Blazor.WebRtc.Configuration;

/// <summary>
/// Represents configuration options for initializing a Telnyx WebRTC client.
/// </summary>
public sealed class TelnyxClientInitOptions
{
    // ----- Authentication -----

    /// <summary>
    /// The username to authenticate with your SIP Connection. 'Login' and 'Password' take precedence over 'LoginToken'.
    /// </summary>
    [JsonPropertyName("login")]
    public string? Login { get; set; }

    /// <summary>
    /// The password to authenticate with your SIP Connection.
    /// </summary>
    [JsonPropertyName("password")]
    public string? Password { get; set; }

    /// <summary>
    /// Alternative password field (interchangeable with Password).
    /// </summary>
    [JsonPropertyName("passwd")]
    public string? Passwd { get; set; }

    /// <summary>
    /// A JWT token used for authentication instead of username/password.
    /// </summary>
    [JsonPropertyName("login_token")]
    public string? LoginToken { get; set; }

    [JsonPropertyName("project")]
    public string? Project { get; set; }

    [JsonPropertyName("token")]
    public string? Token { get; set; }

    /// <summary>
    /// Anonymous login options if not using authentication credentials.
    /// </summary>
    [JsonPropertyName("anonymous_login")]
    public TelnyxAnonymousLoginOptions? AnonymousLogin { get; set; }

    // ----- Connection -----

    /// <summary>
    /// The WebSocket host to connect to. Defaults to "wss://rtc.telnyx.com".
    /// </summary>
    [JsonPropertyName("host")]
    public string? Host { get; set; }

    /// <summary>
    /// The environment to use ("production" or "development").
    /// </summary>
    [JsonPropertyName("env")]
    public TelnyxEnvironment Environment { get; set; } = TelnyxEnvironment.Production;

    /// <summary>
    /// The signaling region. See <see cref="TelnyxRegion"/> for supported values.
    /// </summary>
    [JsonPropertyName("region")]
    public string? Region { get; set; }

    /// <summary>
    /// Requests push notifications while the client is active.
    /// </summary>
    [JsonPropertyName("pushWhenActive")]
    public bool? PushWhenActive { get; set; }

    /// <summary>
    /// Whether the client should attempt to reconnect after being disconnected.
    /// </summary>
    [JsonPropertyName("autoReconnect")]
    public bool? AutoReconnect { get; set; }

    // ----- WebRTC and Media -----

    /// <summary>
    /// Custom ICE servers to use for the peer connection.
    /// </summary>
    [JsonPropertyName("iceServers")]
    public List<TelnyxIceServer>? IceServers { get; set; }

    [JsonPropertyName("video")]
    public bool? Video { get; set; }

    /// <summary>
    /// Enable debug logging.
    /// </summary>
    [JsonPropertyName("debug")]
    public bool? Debug { get; set; }

    /// <summary>
    /// Output mode for debug logs ("socket" or "file").
    /// </summary>
    [JsonPropertyName("debugOutput")]
    public string? DebugOutput { get; set; }

    /// <summary>
    /// Minimum SDK log level: "debug", "info", "warn", or "error".
    /// </summary>
    [JsonPropertyName("debugLogLevel")]
    public string? DebugLogLevel { get; set; }

    /// <summary>
    /// Maximum number of SDK log entries retained in memory.
    /// </summary>
    [JsonPropertyName("debugLogMaxEntries")]
    public int? DebugLogMaxEntries { get; set; }

    /// <summary>
    /// Enables prefetching ICE candidates before offer creation.
    /// </summary>
    [JsonPropertyName("prefetchIceCandidates")]
    public bool? PrefetchIceCandidates { get; set; }

    /// <summary>
    /// Forces use of only relay ICE candidates.
    /// </summary>
    [JsonPropertyName("forceRelayCandidate")]
    public bool? ForceRelayCandidate { get; set; }

    /// <summary>
    /// Enables trickle ICE candidate signaling.
    /// </summary>
    [JsonPropertyName("trickleIce")]
    public bool? TrickleIce { get; set; }

    /// <summary>
    /// Keeps active peer connections alive while the signaling socket reconnects.
    /// </summary>
    [JsonPropertyName("keepConnectionAliveOnSocketClose")]
    public bool? KeepConnectionAliveOnSocketClose { get; set; }

    /// <summary>
    /// Hangs up active calls when the page receives the browser beforeunload event.
    /// </summary>
    [JsonPropertyName("hangupOnBeforeUnload")]
    public bool? HangupOnBeforeUnload { get; set; }

    /// <summary>
    /// Starts calls with the microphone muted.
    /// </summary>
    [JsonPropertyName("mutedMicOnStart")]
    public bool? MutedMicOnStart { get; set; }

    /// <summary>
    /// Maximum number of automatic signaling reconnect attempts.
    /// </summary>
    [JsonPropertyName("maxReconnectAttempts")]
    public int? MaxReconnectAttempts { get; set; }

    /// <summary>
    /// Enables Telnyx call-report collection.
    /// </summary>
    [JsonPropertyName("enableCallReports")]
    public bool? EnableCallReports { get; set; }

    /// <summary>
    /// Interval in milliseconds between call-report samples.
    /// </summary>
    [JsonPropertyName("callReportInterval")]
    public int? CallReportInterval { get; set; }

    /// <summary>
    /// Interval in milliseconds between intermediate call-report flushes.
    /// </summary>
    [JsonPropertyName("callReportFlushInterval")]
    public int? CallReportFlushInterval { get; set; }

    /// <summary>
    /// Enables client-side call recording collection.
    /// </summary>
    [JsonPropertyName("enableCallRecording")]
    public bool? EnableCallRecording { get; set; }

    /// <summary>
    /// Recording upload flush interval in milliseconds.
    /// </summary>
    [JsonPropertyName("callRecordingFlushIntervalMs")]
    public int? CallRecordingFlushIntervalMs { get; set; }

    /// <summary>
    /// Maximum buffered recording size in bytes.
    /// </summary>
    [JsonPropertyName("callRecordingMaxBufferBytes")]
    public int? CallRecordingMaxBufferBytes { get; set; }

    /// <summary>
    /// Recording sample rate in hertz.
    /// </summary>
    [JsonPropertyName("callRecordingSampleRate")]
    public int? CallRecordingSampleRate { get; set; }

    /// <summary>
    /// Recording tracks to collect. Supported values are "local" and "remote".
    /// </summary>
    [JsonPropertyName("callRecordingTracks")]
    public List<string>? CallRecordingTracks { get; set; }

    /// <summary>
    /// Endpoint used for call-recording uploads.
    /// </summary>
    [JsonPropertyName("callRecordingEndpoint")]
    public string? CallRecordingEndpoint { get; set; }

    /// <summary>
    /// Uses the Telnyx canary RTC server.
    /// </summary>
    [JsonPropertyName("useCanaryRtcServer")]
    public bool? UseCanaryRtcServer { get; set; }

    /// <summary>
    /// Skips reuse of the most recent voice SDK server identifier.
    /// </summary>
    [JsonPropertyName("skipLastVoiceSdkId")]
    public bool? SkipLastVoiceSdkId { get; set; }

    /// <summary>
    /// Skips trailing signaling behavior when supported by the server.
    /// </summary>
    [JsonPropertyName("skipTrailing")]
    public bool? SkipTrailing { get; set; }

    /// <summary>
    /// Overrides the RTC server IP address.
    /// </summary>
    [JsonPropertyName("rtcIp")]
    public string? RtcIp { get; set; }

    /// <summary>
    /// Overrides the RTC server port.
    /// </summary>
    [JsonPropertyName("rtcPort")]
    public int? RtcPort { get; set; }

    /// <summary>
    /// Controls automatic media-permission recovery.
    /// </summary>
    [JsonPropertyName("mediaPermissionsRecovery")]
    public TelnyxMediaPermissionsRecoveryOptions? MediaPermissionsRecovery { get; set; }

    // ----- Media Elements -----

    /// <summary>
    /// DOM element ID or reference for local media (video/audio).
    /// </summary>
    [JsonPropertyName("localElement")]
    public object? LocalElement { get; set; }

    /// <summary>
    /// DOM element ID or reference for remote media (video/audio).
    /// </summary>
    [JsonPropertyName("remoteElement")]
    public object? RemoteElement { get; set; }

    // ----- Audio/Video Device Settings -----

    /// <summary>
    /// Microphone device ID.
    /// </summary>
    [JsonPropertyName("micId")]
    public string? MicId { get; set; }

    /// <summary>
    /// Microphone label.
    /// </summary>
    [JsonPropertyName("micLabel")]
    public string? MicLabel { get; set; }

    /// <summary>
    /// Camera device ID.
    /// </summary>
    [JsonPropertyName("camId")]
    public string? CamId { get; set; }

    /// <summary>
    /// Camera label.
    /// </summary>
    [JsonPropertyName("camLabel")]
    public string? CamLabel { get; set; }

    /// <summary>
    /// Output device ID for audio playback (speakers).
    /// </summary>
    [JsonPropertyName("speaker")]
    public string? Speaker { get; set; }

    // ----- Sound files -----

    /// <summary>
    /// Path to ringtone sound file (for incoming calls).
    /// </summary>
    [JsonPropertyName("ringtoneFile")]
    public string? RingtoneFile { get; set; }

    /// <summary>
    /// Path to ringback sound file (played to caller while waiting).
    /// </summary>
    [JsonPropertyName("ringbackFile")]
    public string? RingbackFile { get; set; }

    // ----- Custom Session Data -----

    /// <summary>
    /// User-defined variables to attach to the client session.
    /// </summary>
    [JsonPropertyName("userVariables")]
    public Dictionary<string, object>? UserVariables { get; set; }
}
