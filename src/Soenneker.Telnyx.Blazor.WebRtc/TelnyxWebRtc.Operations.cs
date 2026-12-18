using Microsoft.JSInterop;
using Soenneker.Extensions.CancellationTokens;
using Soenneker.Extensions.ValueTask;
using Soenneker.Telnyx.Blazor.WebRtc.Abstract;
using Soenneker.Telnyx.Blazor.WebRtc.Configuration;
using Soenneker.Telnyx.Blazor.WebRtc.Dtos;
using Soenneker.Utils.Json;
using System;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Telnyx.Blazor.WebRtc;

public partial class TelnyxWebRtc
{
    public ValueTask Call(TelnyxCallOptions callOptions, CancellationToken cancellationToken = default) => Session.Call(callOptions, cancellationToken);
    public ValueTask Answer(TelnyxAnswerOptions? options = null, CancellationToken cancellationToken = default) => Session.Answer(options, cancellationToken);
    public ValueTask Hangup(TelnyxHangupOptions? options = null, CancellationToken cancellationToken = default) => Session.Hangup(options, cancellationToken);
    public ValueTask MuteAudio(CancellationToken cancellationToken = default) => Session.MuteAudio(cancellationToken);
    public ValueTask UnmuteAudio(CancellationToken cancellationToken = default) => Session.UnmuteAudio(cancellationToken);
    public ValueTask ToggleAudioMute(CancellationToken cancellationToken = default) => Session.ToggleAudioMute(cancellationToken);
    public ValueTask MuteVideo(CancellationToken cancellationToken = default) => Session.MuteVideo(cancellationToken);
    public ValueTask UnmuteVideo(CancellationToken cancellationToken = default) => Session.UnmuteVideo(cancellationToken);
    public ValueTask ToggleVideoMute(CancellationToken cancellationToken = default) => Session.ToggleVideoMute(cancellationToken);
    public ValueTask Deaf(CancellationToken cancellationToken = default) => Session.Deaf(cancellationToken);
    public ValueTask Undeaf(CancellationToken cancellationToken = default) => Session.Undeaf(cancellationToken);
    public ValueTask ToggleDeaf(CancellationToken cancellationToken = default) => Session.ToggleDeaf(cancellationToken);
    public ValueTask Hold(CancellationToken cancellationToken = default) => Session.Hold(cancellationToken);
    public ValueTask Unhold(CancellationToken cancellationToken = default) => Session.Unhold(cancellationToken);
    public ValueTask ToggleHold(CancellationToken cancellationToken = default) => Session.ToggleHold(cancellationToken);
    public ValueTask Dtmf(string digit, CancellationToken cancellationToken = default) => Session.Dtmf(digit, cancellationToken);
    public ValueTask Message(string to, string body, CancellationToken cancellationToken = default) => Session.Message(to, body, cancellationToken);
    public ValueTask SetAudioInDevice(string deviceId, CancellationToken cancellationToken = default) => Session.SetAudioInDevice(deviceId, cancellationToken);
    public ValueTask SetVideoDevice(string deviceId, CancellationToken cancellationToken = default) => Session.SetVideoDevice(deviceId, cancellationToken);
    public ValueTask SetAudioOutDevice(string deviceId, CancellationToken cancellationToken = default) => Session.SetAudioOutDevice(deviceId, cancellationToken);
    public ValueTask StartScreenShare(TelnyxScreenShareOptions? options = null, CancellationToken cancellationToken = default) => Session.StartScreenShare(options, cancellationToken);
    public ValueTask StopScreenShare(CancellationToken cancellationToken = default) => Session.StopScreenShare(cancellationToken);
    public ValueTask SetAudioBandwidth(int bps, CancellationToken cancellationToken = default) => Session.SetAudioBandwidth(bps, cancellationToken);
    public ValueTask SetVideoBandwidth(int bps, CancellationToken cancellationToken = default) => Session.SetVideoBandwidth(bps, cancellationToken);
    public ValueTask<List<MediaDeviceInfo>> GetDevices(CancellationToken cancellationToken = default) => Session.GetDevices(cancellationToken);
    public ValueTask<List<MediaDeviceInfo>> GetVideoDevices(CancellationToken cancellationToken = default) => Session.GetVideoDevices(cancellationToken);
    public ValueTask<List<MediaDeviceInfo>> GetAudioInDevices(CancellationToken cancellationToken = default) => Session.GetAudioInDevices(cancellationToken);
    public ValueTask<List<MediaDeviceInfo>> GetAudioOutDevices(CancellationToken cancellationToken = default) => Session.GetAudioOutDevices(cancellationToken);
    public ValueTask<bool> CheckPermissions(bool audio = true, bool video = true, CancellationToken cancellationToken = default) => Session.CheckPermissions(audio, video, cancellationToken);
    public ValueTask<bool> SetAudioSettings(TelnyxAudioSettings settings, CancellationToken cancellationToken = default) => Session.SetAudioSettings(settings, cancellationToken);
    public ValueTask<bool> SetVideoSettings(TelnyxVideoSettings settings, CancellationToken cancellationToken = default) => Session.SetVideoSettings(settings, cancellationToken);
    public ValueTask EnableMicrophone(CancellationToken cancellationToken = default) => Session.EnableMicrophone(cancellationToken);
    public ValueTask DisableMicrophone(CancellationToken cancellationToken = default) => Session.DisableMicrophone(cancellationToken);
    public ValueTask EnableWebcam(CancellationToken cancellationToken = default) => Session.EnableWebcam(cancellationToken);
    public ValueTask DisableWebcam(CancellationToken cancellationToken = default) => Session.DisableWebcam(cancellationToken);
    public ValueTask ToggleAudio(bool enabled, CancellationToken cancellationToken = default) => Session.ToggleAudio(enabled, cancellationToken);
    public ValueTask ToggleVideo(bool enabled, CancellationToken cancellationToken = default) => Session.ToggleVideo(enabled, cancellationToken);
    public ValueTask Disconnect(CancellationToken cancellationToken = default) => Session.Disconnect(cancellationToken);
    public ValueTask Reconnect(CancellationToken cancellationToken = default) => Session.Reconnect(cancellationToken);
    public ValueTask Connect(CancellationToken cancellationToken = default) => Session.Connect(cancellationToken);
    public ValueTask<string?> GetCallStats(CancellationToken cancellationToken = default) => Session.GetCallStats(cancellationToken);
    public ValueTask<List<TelnyxWebRtcCall>> GetActiveCalls(CancellationToken cancellationToken = default) => Session.GetActiveCalls(cancellationToken);
    public ValueTask<bool> GetIsRegistered(CancellationToken cancellationToken = default) => Session.GetIsRegistered(cancellationToken);
    public ValueTask<JsonElement?> SpeedTest(int bytes, CancellationToken cancellationToken = default) => Session.SpeedTest(bytes, cancellationToken);
    public ValueTask<string?> ValidateDeviceId(string deviceId, string label, string kind, CancellationToken cancellationToken = default) => Session.ValidateDeviceId(deviceId, label, kind, cancellationToken);
    public ValueTask<List<TelnyxDeviceResolution>> GetDeviceResolutions(string deviceId, CancellationToken cancellationToken = default) => Session.GetDeviceResolutions(deviceId, cancellationToken);
    public ValueTask<JsonElement?> GetMediaConstraints(CancellationToken cancellationToken = default) => Session.GetMediaConstraints(cancellationToken);
    public ValueTask<List<TelnyxIceServer>> GetIceServers(CancellationToken cancellationToken = default) => Session.GetIceServers(cancellationToken);
    public ValueTask SetIceServers(List<TelnyxIceServer> servers, CancellationToken cancellationToken = default) => Session.SetIceServers(servers, cancellationToken);
    public ValueTask<string?> GetSpeaker(CancellationToken cancellationToken = default) => Session.GetSpeaker(cancellationToken);
    public ValueTask SetSpeaker(string deviceId, CancellationToken cancellationToken = default) => Session.SetSpeaker(deviceId, cancellationToken);
    public ValueTask SetLocalElement(string elementId, CancellationToken cancellationToken = default) => Session.SetLocalElement(elementId, cancellationToken);
    public ValueTask SetRemoteElement(string elementId, CancellationToken cancellationToken = default) => Session.SetRemoteElement(elementId, cancellationToken);
    public ValueTask SetLocalElement(IJSObjectReference element, CancellationToken cancellationToken = default) => Session.SetLocalElement(element, cancellationToken);
    public ValueTask SetRemoteElement(IJSObjectReference element, CancellationToken cancellationToken = default) => Session.SetRemoteElement(element, cancellationToken);
    public ValueTask Login(TelnyxLoginOptions? options = null, CancellationToken cancellationToken = default) => Session.Login(options, cancellationToken);
    public ValueTask Logout(CancellationToken cancellationToken = default) => Session.Logout(cancellationToken);
    public ValueTask<bool> HasActiveCall(CancellationToken cancellationToken = default) => Session.HasActiveCall(cancellationToken);
    public ValueTask<bool> PrepareConnection(TelnyxConnectionOptions? options = null, CancellationToken cancellationToken = default) =>
        Session.PrepareConnection(options, cancellationToken);

    public ValueTask<IAsyncDisposable> KeepConnectionWarm(TelnyxConnectionOptions? options = null, int? intervalMs = null, CancellationToken cancellationToken = default) =>
        Session.KeepConnectionWarm(options, intervalMs, cancellationToken);

    public ValueTask<TelnyxWebRtcInfo?> GetWebRtcInfo(CancellationToken cancellationToken = default) => Session.GetWebRtcInfo(cancellationToken);
    public ValueTask<TelnyxPreCallDiagnosisReport?> RunPreCallDiagnosis(TelnyxPreCallDiagnosisOptions options, CancellationToken cancellationToken = default) => Session.RunPreCallDiagnosis(options, cancellationToken);
    public ValueTask<TelnyxWebRtcCall?> GetCurrentCall(CancellationToken cancellationToken = default) => Session.GetCurrentCall(cancellationToken);
    public ValueTask<IJSObjectReference?> GetLocalStream(CancellationToken cancellationToken = default) => Session.GetLocalStream(cancellationToken);
    public ValueTask<IJSObjectReference?> GetRemoteStream(CancellationToken cancellationToken = default) => Session.GetRemoteStream(cancellationToken);
    public ValueTask SendConversationMessage(string message, string[]? attachments = null, CancellationToken cancellationToken = default) => Session.SendConversationMessage(message, attachments, cancellationToken);
    public ValueTask SendAiConversationMessage(TelnyxFunctionCallOutput item, CancellationToken cancellationToken = default) => Session.SendAiConversationMessage(item, cancellationToken);
    public ValueTask SetAudioInDevice(string deviceId, bool? muted, CancellationToken cancellationToken = default) => Session.SetAudioInDevice(deviceId, muted, cancellationToken);
    public ValueTask StartScreenShare(TelnyxCallOptions options, CancellationToken cancellationToken = default) => Session.StartScreenShare(options, cancellationToken);
}
