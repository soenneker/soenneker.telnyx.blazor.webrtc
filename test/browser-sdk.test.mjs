import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';
import test from 'node:test';

const root = new URL('../src/Soenneker.Telnyx.Blazor.WebRtc/wwwroot/js/', import.meta.url);
const source = await readFile(new URL('interop/telnyxwebrtcinterop.js', root));
const bridge = await import('data:text/javascript;base64,' + source.toString('base64'));

test('the bundled SDK warms the requested endpoint and stops repeated requests', async t => {
    globalThis.window = globalThis;
    globalThis.TelnyxWebRTC = (await import(new URL('bundle.js', root))).default;
    const fetch = t.mock.method(globalThis, 'fetch', async () => ({}));
    const timer = t.mock.method(globalThis, 'setInterval', () => 42);
    const clear = t.mock.method(globalThis, 'clearInterval', () => {});
    assert.equal(await bridge.prepareConnection('{"region":"sv"}'), true);
    assert.equal(fetch.mock.calls[0].arguments[0], 'https://sv.rtc.telnyx.com');
    const handle = bridge.keepConnectionWarm('{"region":"sy"}', 15000);
    assert.equal(fetch.mock.calls[1].arguments[0], 'https://sy.rtc.telnyx.com');
    assert.equal(timer.mock.calls[0].arguments[1], 15000);
    handle.stop();
    assert.deepEqual(clear.mock.calls[0].arguments, [42]);
});

test('outbound calls retain the link and codec preferences in snapshots', async () => {
    const handlers = new Map();
    globalThis.TelnyxWebRTC = { TelnyxRTC: class {
        on(name, handler) { handlers.set(name, handler); }
        async connect() { handlers.get('telnyx.ready')(); }
        newCall(options) { return { id: 'agent', options }; }
    } };
    await bridge.create('phone', '{"initOptions":{}}', { invokeMethodAsync: async () => {} });
    const codecs = [{ mimeType: 'audio/opus', clockRate: 48000 }];
    bridge.call('phone', JSON.stringify({ linkTo: 'v3:customer', preferred_codecs: codecs }));
    const snapshot = JSON.parse(bridge.getCurrentCall('phone'));
    assert.equal(snapshot.linkTo, 'v3:customer');
    assert.deepEqual(snapshot.preferredCodecs, codecs);
});
