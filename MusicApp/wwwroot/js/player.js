let audio = null;
let dotNet = null;

function ensureAudio() {
    if (audio) {
        return audio;
    }

    audio = new Audio();
    audio.preload = 'metadata';
    audio.volume = 0.8;

    audio.addEventListener('timeupdate', () => {
        if (dotNet) {
            dotNet.invokeMethodAsync('OnTimeUpdate', audio.currentTime);
        }
    });

    audio.addEventListener('ended', () => {
        if (dotNet) {
            dotNet.invokeMethodAsync('OnEnded');
        }
    });

    audio.addEventListener('loadedmetadata', () => {
        if (dotNet) {
            const duration = Number.isFinite(audio.duration) ? audio.duration : 0;
            dotNet.invokeMethodAsync('OnMetadata', duration);
        }
    });

    return audio;
}

export function init(dotNetRef) {
    dotNet = dotNetRef;
    ensureAudio();
}


export async function play(url) {
    const element = ensureAudio();
    const resolved = new URL(url, document.baseURI).href;

    if (element.src !== resolved) {
        element.src = url;
    }

    try {
        await element.play();
    } catch (error) {
        console.error('Не удалось воспроизвести аудио:', error);
    }
}

export function pause() {
    ensureAudio().pause();
}

export function seek(seconds) {
    const value = Number(seconds);
    if (Number.isFinite(value)) {
        ensureAudio().currentTime = Math.max(0, value);
    }
}

export function setVolume(value) {
    const volume = Number(value);
    if (Number.isFinite(volume)) {
        ensureAudio().volume = Math.min(1, Math.max(0, volume));
    }
}

export function dispose() {
    if (audio) {
        audio.pause();
        audio.removeAttribute('src');
        audio.load();
        audio = null;
    }

    dotNet = null;
}
