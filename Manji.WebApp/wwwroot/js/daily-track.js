import { getJson, postJson } from "/js/api.js";

const DAILY_TRACK_ENDPOINT = "/music/daily-track";
const REPLACE_DAILY_TRACK_ENDPOINT = "/music/daily-track/replace";
const PREVIEW_VOLUME = 0.5;

const OUTLINE_BUTTON_CLASSES = "inline-flex min-h-11 cursor-pointer items-center gap-2.5 self-start rounded-full border border-[#5C5146] bg-transparent px-5 text-sm text-ivory transition-colors hover:border-ivory focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-wait disabled:opacity-50";
const PRIMARY_LINK_CLASSES = "inline-flex min-h-11 items-center self-start rounded-full bg-ivory px-5 text-[15px] font-medium text-ink no-underline transition-colors hover:bg-white focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome";

/** Buttons under the daily track: same size, side by side, and stacked when they do not fit. */
const ACTION_BUTTON_CLASSES = "inline-flex min-h-11 flex-[1_1_140px] cursor-pointer items-center justify-center rounded-full border px-5 text-sm transition-colors focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-wait disabled:opacity-50";

let createMemoryHandler = null;

const elements = {
    container: document.querySelector("[data-daily-track]"),
    cover: document.querySelector("[data-daily-track-cover]"),
};

/**
 * Shows today's track on the home page card, generating it when it does not exist yet.
 * onCreateMemory(track), when given, adds a button to create a memory with the track.
 */
export async function loadDailyTrack({ onCreateMemory } = {}) {
    if (onCreateMemory)
        createMemoryHandler = onCreateMemory;

    setBusy(true);

    try {
        renderTrack(await getJson(DAILY_TRACK_ENDPOINT));
    } catch (error) {
        if (error.status === 404) {
            await generateDailyTrack();
            return;
        }

        renderError(error, loadDailyTrack);
    } finally {
        setBusy(false);
    }
}

async function generateDailyTrack() {
    await requestTrack(DAILY_TRACK_ENDPOINT, "Escolhendo a música de hoje…", generateDailyTrack);
}

async function replaceDailyTrack() {
    await requestTrack(REPLACE_DAILY_TRACK_ENDPOINT, "Escolhendo outra música…", replaceDailyTrack);
}

async function requestTrack(endpoint, message, retry) {
    setBusy(true);
    renderMessage(message, "Isso pode levar alguns segundos.");

    try {
        renderTrack(await postJson(endpoint, {}));
    } catch (error) {
        renderError(error, retry);
    } finally {
        setBusy(false);
    }
}

function renderTrack(dailyTrack) {
    const { track } = dailyTrack;
    showCover(track.album?.pictureUrl ?? track.artist.pictureUrl);

    const details = ["HOJE"];

    if (track.durationInSeconds)
        details.push(formatDuration(track.durationInSeconds));

    if (track.album?.title)
        details.push(track.album.title.toUpperCase());

    const children = [
        createText("p", "font-mono text-xs tracking-[0.16em] text-ash", details.join(" · ")),
        createText("p", "font-display text-[34px] leading-[1.1] text-ivory", track.title),
        createText("p", "text-[15px] leading-relaxed text-linen", track.artist.name),
    ];

    if (track.previewUrl) {
        const audio = document.createElement("audio");
        audio.controls = true;
        audio.preload = "none";
        audio.src = track.previewUrl;
        audio.volume = PREVIEW_VOLUME;
        audio.className = "mt-2 w-full max-w-[420px] [color-scheme:dark]";
        audio.setAttribute("aria-label", `Prévia de 30 segundos de ${track.title}, de ${track.artist.name}`);
        children.push(audio);
    }

    if (isSafeUrl(track.url)) {
        const link = document.createElement("a");
        link.href = track.url;
        link.target = "_blank";
        link.rel = "noopener noreferrer";
        link.className = "inline-flex w-fit items-center gap-1.5 text-sm text-dust underline underline-offset-4 hover:text-ivory focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome";
        link.textContent = "Ouvir completa no Deezer";
        link.append(createText("span", "", "↗"));
        link.lastChild.setAttribute("aria-hidden", "true");
        children.push(link);
    }

    const actions = document.createElement("div");
    actions.className = "mt-3 flex w-full max-w-[420px] flex-wrap gap-3";

    if (createMemoryHandler) {
        const create = document.createElement("button");
        create.type = "button";
        create.className = `${ACTION_BUTTON_CLASSES} border-ivory bg-ivory font-medium text-ink hover:bg-white`;
        create.textContent = "Criar memória";
        create.setAttribute("aria-label", `Criar memória com ${track.title}`);
        create.setAttribute("aria-haspopup", "dialog");
        create.addEventListener("click", () => createMemoryHandler(track));
        actions.append(create);
    }

    const replace = document.createElement("button");
    replace.type = "button";
    replace.className = `${ACTION_BUTTON_CLASSES} border-[#5C5146] bg-transparent text-ivory hover:border-ivory`;
    replace.textContent = "Sugerir outra";
    replace.setAttribute("aria-label", "Sugerir outra música do dia");
    replace.addEventListener("click", replaceDailyTrack);
    actions.append(replace);

    children.push(actions);

    elements.container.replaceChildren(...children);
}

function renderError(error, retry) {
    if (error.status === 400) {
        const link = document.createElement("a");
        link.href = "/preferences";
        link.className = PRIMARY_LINK_CLASSES;
        link.textContent = "Escolher preferências";

        renderMessage("Conte do que você gosta.", "Escolha alguns artistas e gêneros favoritos para receber a música do dia.", link);
        return;
    }

    if (error.status === 429) {
        renderMessage("Calma, uma música de cada vez.", error.message, createButton("Tentar de novo", retry));
        return;
    }

    renderMessage(
        "Não deu para escolher a música agora.",
        "O serviço de recomendação está ocupado. Tente de novo em alguns instantes.",
        createButton("Tentar de novo", retry));
}

function renderMessage(title, description, action = null) {
    showCover(null);

    const children = [
        createText("p", "font-display text-[34px] leading-[1.1] text-ivory", title),
        createText("p", "text-[15px] leading-relaxed text-dust", description),
    ];

    if (action)
        children.push(action);

    elements.container.replaceChildren(...children);
}

function showCover(url) {
    if (!isSafeUrl(url)) {
        elements.cover.hidden = true;
        elements.cover.removeAttribute("src");
        return;
    }

    elements.cover.addEventListener("error", () => { elements.cover.hidden = true; }, { once: true });
    elements.cover.src = url;
    elements.cover.hidden = false;
}

function createText(tagName, className, text) {
    const element = document.createElement(tagName);
    element.className = className;
    element.textContent = text;
    return element;
}

function createButton(label, onClick) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = OUTLINE_BUTTON_CLASSES;
    button.textContent = label;
    button.addEventListener("click", onClick);
    return button;
}

function setBusy(busy) {
    elements.container.setAttribute("aria-busy", String(busy));

    for (const button of elements.container.querySelectorAll("button"))
        button.disabled = busy;
}

function formatDuration(totalSeconds) {
    const minutes = Math.floor(totalSeconds / 60);
    const seconds = String(totalSeconds % 60).padStart(2, "0");
    return `${minutes}:${seconds}`;
}

function isSafeUrl(value) {
    if (!value)
        return false;

    try {
        return new URL(value).protocol === "https:";
    } catch {
        return false;
    }
}
