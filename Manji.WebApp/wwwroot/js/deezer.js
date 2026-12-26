const DEEZER_API = "https://api.deezer.com";
const TIMEOUT_MS = 8000;
const ALL_GENRES_ID = 0;

let nextCallbackId = 0;
let genresRequest = null;

export class DeezerError extends Error {
}

/**
 * Calls the Deezer API with JSONP: the API does not allow CORS, so the response comes as a script.
 * The CSP must allow scripts from https://api.deezer.com.
 */
function requestJsonp(path, params = {}) {
    return new Promise((resolve, reject) => {
        const callbackName = `__manjiDeezer${Date.now()}${nextCallbackId++}`;
        const url = new URL(path, DEEZER_API);

        for (const [name, value] of Object.entries(params))
            url.searchParams.set(name, value);

        url.searchParams.set("output", "jsonp");
        url.searchParams.set("callback", callbackName);

        const script = document.createElement("script");
        const timer = setTimeout(() => finish(new DeezerError("O Deezer demorou para responder.")), TIMEOUT_MS);

        function finish(error, data) {
            clearTimeout(timer);
            window[callbackName] = () => { };
            script.remove();

            if (error)
                reject(error);
            else
                resolve(data);
        }

        window[callbackName] = data => data?.error
            ? finish(new DeezerError(data.error.message ?? "O Deezer recusou a consulta."))
            : finish(null, data);

        script.src = url.toString();
        script.referrerPolicy = "no-referrer";
        script.onerror = () => finish(new DeezerError("Não foi possível falar com o Deezer."));

        document.head.append(script);
    });
}

function toArtist(artist) {
    return {
        externalId: String(artist.id),
        name: artist.name,
        pictureUrl: artist.picture_medium || null,
    };
}

function toGenre(genre) {
    return {
        externalId: String(genre.id),
        title: genre.name,
    };
}

function toTrack(track) {
    return {
        externalId: String(track.id),
        title: track.title,
        artistName: track.artist?.name ?? "",
        albumTitle: track.album?.title || null,
        coverUrl: track.album?.cover_medium || null,
        previewUrl: track.preview || null,
        durationInSeconds: track.duration || null,
    };
}

export async function searchTracks(query, limit) {
    const response = await requestJsonp("/search/track", { q: query, limit });

    return (response?.data ?? [])
        .filter(track => track.id && track.title)
        .map(toTrack);
}

/**
 * Returns the track with a fresh preview address. The preview addresses of Deezer expire after some hours.
 */
export async function getTrack(externalId) {
    const response = await requestJsonp(`/track/${encodeURIComponent(externalId)}`);
    return toTrack(response);
}

export async function searchArtists(query, limit) {
    const response = await requestJsonp("/search/artist", { q: query, limit });

    return (response?.data ?? [])
        .filter(artist => artist.id && artist.name)
        .map(toArtist);
}

export function getGenres() {
    genresRequest ??= requestJsonp("/genre")
        .then(response => (response?.data ?? [])
            .filter(genre => genre.id !== ALL_GENRES_ID && genre.name)
            .map(toGenre))
        .catch(error => {
            genresRequest = null;
            throw error;
        });

    return genresRequest;
}
