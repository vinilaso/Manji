import { getTrack } from "/js/deezer.js";

/** Music volume behind a video that has its own sound: the sound of the video stays in front. */
export const BACKGROUND_MUSIC_VOLUME = 0.25;
const FULL_VOLUME = 1;

/** Chrome only reports decoded audio after the video starts playing. */
const CHROME_AUDIO_CHECK_DELAY_MS = 700;

/** A preview address that expires within this margin is renewed before playing. */
const PREVIEW_EXPIRY_MARGIN_MS = 60_000;

/**
 * Plays the track of a memory while the memory is open:
 * full volume for photos and silent videos, background volume for videos with sound.
 */
export class MemoryPlayer {
    #audio = null;
    #session = 0;
    #onBlocked;
    #onUnavailable;

    /**
     * onBlocked: the browser refused to start the sound without a click; call resume() from a button.
     * onUnavailable: the track has no preview that can be played.
     */
    constructor({ onBlocked = () => { }, onUnavailable = () => { } } = {}) {
        this.#onBlocked = onBlocked;
        this.#onUnavailable = onUnavailable;
    }

    /**
     * Starts the track of the memory. mediaElement is the img or video showing the memory.
     * Call it from the click that opens the memory, so the browser allows the sound.
     */
    start(memory, mediaElement) {
        this.stop();

        const track = memory.track;

        if (!track)
            return;

        const session = this.#session;
        const audio = new Audio();
        audio.loop = true;
        audio.preload = "auto";
        this.#audio = audio;

        if (memory.file.kind === "Video") {
            audio.volume = BACKGROUND_MUSIC_VOLUME;
            this.#adjustVolumeForVideo(memory.file, mediaElement, session);
        } else {
            audio.volume = FULL_VOLUME;
        }

        this.#playPreview(track, session);
    }

    /** Tries again to start the sound, after the browser blocked it. Call it from a click. */
    resume() {
        return this.#audio?.play().then(() => true, () => false) ?? Promise.resolve(false);
    }

    stop() {
        this.#session++;

        if (!this.#audio)
            return;

        this.#audio.pause();
        this.#audio.removeAttribute("src");
        this.#audio.load();
        this.#audio = null;
    }

    #isCurrent(session) {
        return session === this.#session && this.#audio !== null;
    }

    async #adjustVolumeForVideo(file, video, session) {
        const hasAudio = typeof file.hasAudio === "boolean" ? file.hasAudio : await detectVideoAudio(video);

        if (this.#isCurrent(session))
            this.#audio.volume = hasAudio === false ? FULL_VOLUME : BACKGROUND_MUSIC_VOLUME;
    }

    async #playPreview(track, session) {
        let url = track.previewUrl;

        if ((!url || isExpired(url)) && track.externalId)
            url = await fetchFreshPreview(track.externalId) ?? url;

        if (!this.#isCurrent(session))
            return;

        if (!url) {
            this.#onUnavailable();
            return;
        }

        let outcome = await this.#tryPlay(url, session);

        if (outcome === "failed" && track.externalId) {
            const freshUrl = await fetchFreshPreview(track.externalId);

            if (freshUrl && freshUrl !== url && this.#isCurrent(session))
                outcome = await this.#tryPlay(freshUrl, session);
        }

        if (outcome === "failed" && this.#isCurrent(session))
            this.#onUnavailable();
    }

    async #tryPlay(url, session) {
        const audio = this.#audio;
        audio.src = url;

        try {
            await audio.play();
            return "playing";
        } catch (error) {
            if (!this.#isCurrent(session))
                return "stopped";

            if (error?.name === "NotAllowedError") {
                this.#onBlocked();
                return "blocked";
            }

            return "failed";
        }
    }
}

/**
 * Tells whether the video has an audio track: true, false, or null when the browser cannot tell.
 * Safari exposes audioTracks, Firefox mozHasAudio and Chrome webkitAudioDecodedByteCount (only after it starts playing).
 */
export function detectVideoAudio(video) {
    return new Promise(resolve => {
        function check() {
            if (video.audioTracks)
                return resolve(video.audioTracks.length > 0);

            if ("mozHasAudio" in video)
                return resolve(Boolean(video.mozHasAudio));

            if ("webkitAudioDecodedByteCount" in video) {
                const measure = () => setTimeout(() => resolve(video.webkitAudioDecodedByteCount > 0), CHROME_AUDIO_CHECK_DELAY_MS);

                if (!video.paused && video.currentTime > 0)
                    measure();
                else
                    video.addEventListener("playing", measure, { once: true });

                return;
            }

            resolve(null);
        }

        if (video.readyState >= HTMLMediaElement.HAVE_METADATA)
            check();
        else
            video.addEventListener("loadedmetadata", check, { once: true });

        video.addEventListener("error", () => resolve(null), { once: true });
    });
}

/** Deezer preview addresses carry their expiry time: hdnea=exp=<unix seconds>. */
function isExpired(url) {
    const match = /hdnea=exp=(\d+)/.exec(url);

    if (!match)
        return false;

    return Number(match[1]) * 1000 < Date.now() + PREVIEW_EXPIRY_MARGIN_MS;
}

async function fetchFreshPreview(externalId) {
    try {
        return (await getTrack(externalId)).previewUrl;
    } catch {
        return null;
    }
}
