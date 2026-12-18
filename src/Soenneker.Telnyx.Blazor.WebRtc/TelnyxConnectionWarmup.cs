using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;
using Soenneker.Blazor.Extensions.IJSObjectReferences;

namespace Soenneker.Telnyx.Blazor.WebRtc;

internal sealed class TelnyxConnectionWarmup(IJSObjectReference handle) : IAsyncDisposable
{
    private IJSObjectReference? _handle = handle;

    public async ValueTask DisposeAsync()
    {
        IJSObjectReference? reference = Interlocked.Exchange(ref _handle, null);
        if (reference is null) return;

        await using (reference)
        {
            await reference.InvokeVoidWithContextAsync("stop", CancellationToken.None);
        }
    }
}
