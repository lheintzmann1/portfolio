import { dotnet } from './_framework/dotnet.js';

const isBrowser = typeof window !== 'undefined';
if (!isBrowser) throw new Error('Expected to be running in a browser');

const video = document.getElementById('blackhole-video');
if (video) {
    video.muted = true;
    video.defaultMuted = true;
    const played = video.play();
    if (played && typeof played.catch === 'function') {
        played.catch(() => { /* autoplay refused; poster frame stays */ });
    }
}

const videoLayer = document.getElementById('hero-video-layer');
globalThis.__syncHeroVideo = (scrollY, viewportHeight) => {
    if (!videoLayer) return;
    const h = Math.max(600, viewportHeight || window.innerHeight);
    videoLayer.style.height = `${h}px`;
    videoLayer.style.transform = `translate3d(0, ${-scrollY}px, 0)`;
};

const dotnetRuntime = await dotnet
    .withDiagnosticTracing(false)
    .withApplicationArgumentsFromQuery()
    .create();

const config = dotnetRuntime.getConfig();

await dotnetRuntime.runMain(config.mainAssemblyName, [globalThis.location.href]);
