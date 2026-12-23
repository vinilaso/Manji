import { getJson, putJson } from "/js/api.js";
import { getInitials, mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { getGenres, searchArtists } from "/js/deezer.js";
import { getAuthenticatedUser } from "/js/session.js";

const PREFERENCES_ENDPOINT = "/me/music-preferences";
const LOGIN_PAGE = "/login";

const MAX_ARTISTS = 10;
const MAX_GENRES = 5;
const SEARCH_DELAY_MS = 350;
const MIN_QUERY_LENGTH = 2;
const SEARCH_LIMIT = 8;
const UNSAVED_MESSAGE = "Há alterações não salvas.";

const ICONS = {
    add: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" aria-hidden="true"><path d="M12 5v14" /><path d="M5 12h14" /></svg>',
    check: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M5 12l5 5 9-10" /></svg>',
    remove: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" aria-hidden="true"><path d="M6 6l12 12" /><path d="M18 6L6 18" /></svg>',
};

const GENRE_CLASSES = Object.freeze({
    base: "inline-flex min-h-11 cursor-pointer items-center gap-2 rounded-full border px-4 text-sm transition-colors focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-not-allowed disabled:opacity-50",
    selected: "border-ivory bg-ivory text-ink hover:bg-white",
    unselected: "border-[#5C5146] bg-transparent text-linen hover:border-ivory hover:text-ivory",
});

mountAppHeader(document.querySelector("[data-app-header]"), { current: "preferences" });

const views = document.querySelectorAll("[data-view]");
const form = document.querySelector('[data-view="form"]');

const elements = {
    search: document.querySelector("[data-artist-search]"),
    artistStatus: document.querySelector("[data-artist-status]"),
    results: document.querySelector("[data-artist-results]"),
    addManualArtist: document.querySelector("[data-add-manual-artist]"),
    artists: document.querySelector("[data-artists]"),
    artistsEmpty: document.querySelector("[data-artists-empty]"),
    artistsCount: document.querySelector("[data-artists-count]"),
    artistTemplate: document.querySelector("[data-artist-template]"),

    genres: document.querySelector("[data-genres]"),
    genresStatus: document.querySelector("[data-genres-status]"),
    genresRetry: document.querySelector("[data-genres-retry]"),
    genresCount: document.querySelector("[data-genres-count]"),
    genreInput: document.querySelector("[data-genre-input]"),
    addGenre: document.querySelector("[data-add-genre]"),
    genreStatus: document.querySelector("[data-genre-status]"),

    save: document.querySelector("[data-save]"),
    saveStatus: document.querySelector("[data-save-status]"),
};

const state = {
    artists: [],
    genres: [],
    catalogGenres: [],
    searchResults: [],
    query: "",
    searchTimer: null,
    searchToken: 0,
    saved: "",
    saving: false,
};

elements.search.addEventListener("input", onSearchInput);
elements.search.addEventListener("keydown", event => submitOnEnter(event, () => runSearchNow()));
elements.addManualArtist.addEventListener("click", addManualArtist);
elements.genresRetry.addEventListener("click", loadGenres);
elements.addGenre.addEventListener("click", addManualGenre);
elements.genreInput.addEventListener("keydown", event => submitOnEnter(event, addManualGenre));
form.addEventListener("submit", save);
document.querySelector("[data-retry]").addEventListener("click", initialize);

window.addEventListener("beforeunload", event => {
    if (hasChanges())
        event.preventDefault();
});

initialize();

async function initialize() {
    showView("loading");

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        renderAppHeader(user);

        applyPreferences(await getJson(PREFERENCES_ENDPOINT));
        showView("form");
    } catch (error) {
        if (error.status === 401) {
            location.replace(LOGIN_PAGE);
            return;
        }

        document.querySelector("[data-error-message]").textContent = error.message;
        document.body.removeAttribute("aria-busy");
        showView("error");
        return;
    }

    await loadGenres();
}

function applyPreferences(preferences) {
    state.artists = (preferences?.artists ?? []).map(artist => ({
        externalId: artist.externalId ?? null,
        name: artist.name,
        pictureUrl: artist.pictureUrl ?? null,
    }));

    state.genres = (preferences?.genres ?? []).map(genre => ({
        externalId: genre.externalId ?? null,
        title: genre.title,
    }));

    state.saved = snapshot();
    render();
}

// ---------- Artistas

function onSearchInput() {
    clearTimeout(state.searchTimer);
    state.query = elements.search.value.trim();

    if (state.query.length < MIN_QUERY_LENGTH) {
        state.searchToken++;
        state.searchResults = [];
        setStatus(elements.artistStatus, state.query.length === 0 ? "" : `DIGITE PELO MENOS ${MIN_QUERY_LENGTH} LETRAS.`);
        render();
        return;
    }

    state.searchTimer = setTimeout(() => runSearch(state.query), SEARCH_DELAY_MS);
}

function runSearchNow() {
    clearTimeout(state.searchTimer);

    if (state.query.length >= MIN_QUERY_LENGTH)
        runSearch(state.query);
}

async function runSearch(query) {
    const token = ++state.searchToken;
    setStatus(elements.artistStatus, "BUSCANDO NO DEEZER…");

    try {
        const artists = await searchArtists(query, SEARCH_LIMIT);

        if (token !== state.searchToken)
            return;

        state.searchResults = artists;
        setStatus(elements.artistStatus, artists.length === 0
            ? "NENHUM ARTISTA ENCONTRADO NO DEEZER."
            : `${artists.length} ${artists.length === 1 ? "RESULTADO" : "RESULTADOS"}`);
    } catch {
        if (token !== state.searchToken)
            return;

        state.searchResults = [];
        setStatus(elements.artistStatus, "NÃO FOI POSSÍVEL BUSCAR NO DEEZER. TENTE DE NOVO.", "error");
    }

    render();
}

function addArtist(artist) {
    if (isArtistSelected(artist) || state.artists.length >= MAX_ARTISTS)
        return;

    state.artists.push(artist);
    onSelectionChanged();
}

function addManualArtist() {
    const name = state.query;

    if (name.length < MIN_QUERY_LENGTH)
        return;

    addArtist({ externalId: null, name, pictureUrl: null });
    elements.search.value = "";
    onSearchInput();
    setStatus(elements.artistStatus, `${name} adicionado à mão.`);
    elements.search.focus();
}

function removeArtist(artist) {
    state.artists = state.artists.filter(selected => !sameArtist(selected, artist));
    onSelectionChanged();
}

function isArtistSelected(artist) {
    return state.artists.some(selected => sameArtist(selected, artist));
}

function sameArtist(first, second) {
    if (first.externalId || second.externalId)
        return first.externalId === second.externalId;

    return sameText(first.name, second.name);
}

// ---------- Gêneros

async function loadGenres() {
    setStatus(elements.genresStatus, "Carregando gêneros do Deezer…");
    elements.genresStatus.hidden = false;
    elements.genresRetry.hidden = true;

    try {
        state.catalogGenres = await getGenres();
        elements.genresStatus.hidden = true;
    } catch {
        setStatus(elements.genresStatus, "Não foi possível carregar os gêneros do Deezer.", "error");
        elements.genresRetry.hidden = false;
    }

    render();
}

function toggleGenre(genre) {
    if (isGenreSelected(genre)) {
        state.genres = state.genres.filter(selected => !sameGenre(selected, genre));
    } else {
        if (state.genres.length >= MAX_GENRES)
            return;

        state.genres.push({ externalId: genre.externalId ?? null, title: genre.title });
    }

    onSelectionChanged();
}

function addManualGenre() {
    const title = elements.genreInput.value.trim();

    if (!title) {
        setStatus(elements.genreStatus, "Digite o nome do gênero.", "error");
        elements.genreInput.focus();
        return;
    }

    const fromCatalog = state.catalogGenres.find(genre => sameText(genre.title, title));
    const genre = fromCatalog ?? { externalId: null, title };

    if (isGenreSelected(genre)) {
        setStatus(elements.genreStatus, `${genre.title} já está na sua lista.`, "error");
        return;
    }

    if (state.genres.length >= MAX_GENRES)
        return;

    toggleGenre(genre);
    elements.genreInput.value = "";
    setStatus(elements.genreStatus, fromCatalog ? `${genre.title} selecionado.` : `${genre.title} adicionado à mão.`);
    elements.genreInput.focus();
}

function isGenreSelected(genre) {
    return state.genres.some(selected => sameGenre(selected, genre));
}

function sameGenre(first, second) {
    if (first.externalId && second.externalId)
        return first.externalId === second.externalId;

    return sameText(first.title, second.title);
}

// ---------- Salvar

async function save(event) {
    event.preventDefault();

    if (state.saving || !hasChanges())
        return;

    state.saving = true;
    setStatus(elements.saveStatus, "Salvando…");
    render();

    try {
        applyPreferences(await putJson(PREFERENCES_ENDPOINT, {
            artists: state.artists,
            genres: state.genres,
        }));

        setStatus(elements.saveStatus, "Preferências salvas.", "success");
    } catch (error) {
        if (error.status === 401) {
            location.replace(LOGIN_PAGE);
            return;
        }

        setStatus(elements.saveStatus, error.message, "error");
    } finally {
        state.saving = false;
        render();
    }
}

function hasChanges() {
    return snapshot() !== state.saved;
}

function snapshot() {
    return JSON.stringify({
        artists: state.artists.map(artist => [artist.externalId, artist.name.toLowerCase()]),
        genres: state.genres.map(genre => [genre.externalId, genre.title.toLowerCase()]),
    });
}

// ---------- Renderização

function onSelectionChanged() {
    if (elements.saveStatus.dataset.tone === "error")
        setStatus(elements.saveStatus, "");

    render();
}

function render() {
    renderSearchResults();
    renderManualArtistButton();
    renderSelectedArtists();
    renderGenres();
    renderSaveState();
}

function renderSearchResults() {
    const full = state.artists.length >= MAX_ARTISTS;

    elements.results.hidden = state.searchResults.length === 0;
    elements.results.replaceChildren(...state.searchResults.map(artist => {
        const selected = isArtistSelected(artist);
        const label = selected ? `${artist.name} já está nos favoritos` : `Adicionar ${artist.name} aos favoritos`;

        return createArtistRow(artist, selected ? ICONS.check : ICONS.add, label, selected || full, () => addArtist(artist));
    }));
}

function renderManualArtistButton() {
    const name = state.query;
    const visible = name.length >= MIN_QUERY_LENGTH;
    const alreadySelected = isArtistSelected({ externalId: null, name });

    elements.addManualArtist.hidden = !visible;
    elements.addManualArtist.disabled = alreadySelected || state.artists.length >= MAX_ARTISTS;
    elements.addManualArtist.textContent = alreadySelected
        ? `“${name}” já está nos favoritos`
        : `Não achou? Adicionar “${name}” à mão`;
}

function renderSelectedArtists() {
    elements.artists.replaceChildren(...state.artists.map(artist =>
        createArtistRow(artist, ICONS.remove, `Remover ${artist.name}`, false, () => removeArtist(artist), true)));

    elements.artistsEmpty.hidden = state.artists.length > 0;
    elements.artistsCount.textContent = `${state.artists.length} DE ${MAX_ARTISTS}`;
}

function createArtistRow(artist, icon, label, disabled, onClick, showOrigin = false) {
    const item = elements.artistTemplate.content.firstElementChild.cloneNode(true);
    const picture = item.querySelector("[data-picture]");
    const initials = item.querySelector("[data-initials]");
    const origin = item.querySelector("[data-origin]");
    const action = item.querySelector("[data-action]");

    initials.textContent = getInitials(artist.name);

    if (artist.pictureUrl) {
        picture.addEventListener("error", () => {
            picture.hidden = true;
            initials.hidden = false;
        }, { once: true });

        picture.src = artist.pictureUrl;
        picture.hidden = false;
        initials.hidden = true;
    }

    item.querySelector("[data-name]").textContent = artist.name;

    if (showOrigin)
        origin.textContent = artist.externalId ? "DEEZER" : "CADASTRO MANUAL";
    else
        origin.remove();

    action.innerHTML = icon;
    action.setAttribute("aria-label", label);
    action.disabled = disabled;
    action.addEventListener("click", onClick);

    return item;
}

function renderGenres() {
    const catalog = state.catalogGenres;
    const outsideCatalog = state.genres.filter(selected => !catalog.some(genre => sameGenre(genre, selected)));
    const full = state.genres.length >= MAX_GENRES;

    elements.genres.replaceChildren(...[...catalog, ...outsideCatalog].map(genre => {
        const selected = isGenreSelected(genre);

        const button = document.createElement("button");
        button.type = "button";
        button.className = `${GENRE_CLASSES.base} ${selected ? GENRE_CLASSES.selected : GENRE_CLASSES.unselected}`;
        button.setAttribute("aria-pressed", String(selected));
        button.disabled = !selected && full;
        button.innerHTML = selected ? ICONS.check : "";
        button.append(genre.title);
        button.addEventListener("click", () => toggleGenre(genre));

        return button;
    }));

    elements.genresCount.textContent = `${state.genres.length} DE ${MAX_GENRES}`;
    elements.genreInput.disabled = full;
    elements.addGenre.disabled = full;

    if (full)
        setStatus(elements.genreStatus, `Limite de ${MAX_GENRES} gêneros atingido. Desmarque um para escolher outro.`);
    else if (elements.genreStatus.textContent.startsWith("Limite"))
        setStatus(elements.genreStatus, "");
}

function renderSaveState() {
    elements.save.disabled = state.saving || !hasChanges();

    if (state.saving || elements.saveStatus.dataset.tone === "error")
        return;

    if (hasChanges())
        setStatus(elements.saveStatus, UNSAVED_MESSAGE);
    else if (elements.saveStatus.textContent === UNSAVED_MESSAGE)
        setStatus(elements.saveStatus, "");
}

// ---------- Utilitários

function setStatus(element, message, tone = "info") {
    element.textContent = message;
    element.dataset.tone = tone;
}

function submitOnEnter(event, action) {
    if (event.key !== "Enter")
        return;

    event.preventDefault();
    action();
}

function sameText(first, second) {
    return first.localeCompare(second, "pt-BR", { sensitivity: "accent" }) === 0;
}

function showView(name) {
    for (const view of views)
        view.hidden = view.dataset.view !== name;
}
