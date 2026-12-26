import { getJson, postJsonForLocation } from "/js/api.js";
import { mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";
import { getAuthenticatedUser } from "/js/session.js";

const LOGIN_PAGE = "/login";
const COLLECTION_PAGE = "/collection";
const COLLECTIONS_ENDPOINT = "/gallery/collections";
const PAGE_SIZE = 12;
const DEFAULT_ORDER = "Descending";

const DATE_FORMAT = new Intl.DateTimeFormat("pt-BR", { day: "numeric", month: "short", year: "numeric", timeZone: "America/Sao_Paulo" });

const CARD_CLASSES = "group flex h-full flex-col gap-4 rounded-[28px] border border-umber bg-soot p-4 no-underline transition-colors hover:border-[#5C5146] focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome";

const elements = {
    loadError: document.querySelector("[data-load-error]"),
    toggleCreate: document.querySelector("[data-toggle-create]"),
    createForm: document.querySelector("[data-create-form]"),
    cancelCreate: document.querySelector("[data-cancel-create]"),
    searchForm: document.querySelector("[data-search-form]"),
    results: document.querySelector("[data-results]"),
    resultsStatus: document.querySelector("[data-results-status]"),
    resultsCount: document.querySelector("[data-results-count]"),
    pagination: document.querySelector("[data-pagination]"),
    previousPage: document.querySelector("[data-previous-page]"),
    nextPage: document.querySelector("[data-next-page]"),
    pageLabel: document.querySelector("[data-page-label]"),
};

let currentPage = 1;
let searchSequence = 0;

mountAppHeader(document.querySelector("[data-app-header]"), { current: "gallery" });

document.querySelector("[data-retry]").addEventListener("click", initialize);
elements.toggleCreate.addEventListener("click", () => toggleCreateForm(elements.createForm.hidden));
elements.cancelCreate.addEventListener("click", () => toggleCreateForm(false));
elements.createForm.addEventListener("submit", createCollection);
elements.searchForm.addEventListener("submit", event => {
    event.preventDefault();
    loadCollections(1);
});
elements.previousPage.addEventListener("click", () => loadCollections(currentPage - 1));
elements.nextPage.addEventListener("click", () => loadCollections(currentPage + 1));

initialize();

async function initialize() {
    elements.loadError.hidden = true;

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        renderAppHeader(user);
        applyFiltersFromUrl();
        loadCollections(currentPage);
    } catch (error) {
        document.querySelector("[data-load-error-message]").textContent = error.message;
        document.body.removeAttribute("aria-busy");
        elements.loadError.hidden = false;
    }
}

function applyFiltersFromUrl() {
    const params = new URLSearchParams(location.search);
    const form = elements.searchForm;

    field(form, "text").value = params.get("text") ?? "";
    field(form, "from").value = params.get("from") ?? "";
    field(form, "to").value = params.get("to") ?? "";
    field(form, "order").value = params.get("order") === "Ascending" ? "Ascending" : DEFAULT_ORDER;

    const page = Number.parseInt(params.get("page") ?? "1", 10);
    currentPage = Number.isFinite(page) && page > 0 ? page : 1;
}

function readFilters() {
    const form = elements.searchForm;
    const filters = new URLSearchParams();

    const text = field(form, "text").value.trim();
    const from = field(form, "from").value;
    const to = field(form, "to").value;
    const order = field(form, "order").value;

    if (text)
        filters.set("text", text);

    if (from)
        filters.set("from", from);

    if (to)
        filters.set("to", to);

    if (order !== DEFAULT_ORDER)
        filters.set("order", order);

    return filters;
}

async function loadCollections(page) {
    const form = elements.searchForm;
    clearErrors(form);

    const from = field(form, "from").value;
    const to = field(form, "to").value;

    if (from && to && from > to) {
        showFieldError(form, "to", "A data final precisa ser igual ou posterior à data inicial.");
        focusFirstInvalid(form);
        return;
    }

    const sequence = ++searchSequence;
    const filters = readFilters();

    if (page > 1)
        filters.set("page", String(page));

    history.replaceState(null, "", filters.size ? `?${filters}` : location.pathname);

    const query = new URLSearchParams(filters);
    query.set("page", String(page));
    query.set("pageSize", String(PAGE_SIZE));

    elements.results.setAttribute("aria-busy", "true");
    setResultsStatus("Buscando coleções…");

    try {
        const result = await getJson(`${COLLECTIONS_ENDPOINT}?${query}`);

        if (sequence !== searchSequence)
            return;

        if (result.items.length === 0 && result.page > 1 && result.totalPages > 0) {
            loadCollections(result.totalPages);
            return;
        }

        currentPage = result.page;
        renderResults(result, filters.has("text") || filters.has("from") || filters.has("to"));
    } catch (error) {
        if (sequence !== searchSequence)
            return;

        elements.results.replaceChildren();
        elements.pagination.hidden = true;
        elements.resultsCount.textContent = "";
        setResultsStatus(error.message, "error");
    } finally {
        if (sequence === searchSequence)
            elements.results.setAttribute("aria-busy", "false");
    }
}

function renderResults(result, filtered) {
    elements.results.replaceChildren(...result.items.map(createCollectionCard));
    elements.resultsCount.textContent = result.totalCount === 1 ? "1 COLEÇÃO" : `${result.totalCount} COLEÇÕES`;

    if (result.items.length === 0)
        setResultsStatus(filtered
            ? "Nenhuma coleção atende aos filtros. Tente outros termos ou datas."
            : "Nenhuma coleção criada ainda. Use “Nova coleção” para criar a primeira.");
    else
        setResultsStatus("");

    elements.pagination.hidden = result.totalPages <= 1;
    elements.previousPage.disabled = !result.hasPreviousPage;
    elements.nextPage.disabled = !result.hasNextPage;
    elements.pageLabel.textContent = `PÁGINA ${result.page} DE ${result.totalPages}`;
}

function createCollectionCard(collection) {
    const item = document.createElement("li");
    const link = document.createElement("a");
    link.href = `${COLLECTION_PAGE}?id=${encodeURIComponent(collection.id)}`;
    link.className = CARD_CLASSES;

    const details = document.createElement("div");
    details.className = "flex min-w-0 flex-col gap-1.5 px-1 pb-1";
    details.append(
        createText("p", "font-mono text-[11px] tracking-[0.16em] text-ash", formatMeta(collection)),
        createText("h3", "font-display text-[26px] leading-[1.15] break-words text-ivory group-hover:text-white", collection.name));

    if (collection.description)
        details.append(createText("p", "line-clamp-2 text-sm leading-relaxed text-dust", collection.description));

    link.append(createMosaic(collection.thumbnailLinks), details);
    item.append(link);
    return item;
}

function createMosaic(links) {
    const mosaic = document.createElement("div");
    mosaic.className = "grid aspect-[4/3] grid-cols-2 grid-rows-2 gap-0.5 overflow-hidden rounded-[20px] bg-relic";

    if (links.length === 0) {
        const empty = createText("span", "col-span-2 row-span-2 flex items-center justify-center font-mono text-[11px] tracking-[0.2em] text-ash", "SEM FOTOS");
        mosaic.append(empty);
        return mosaic;
    }

    links.forEach((link, index) => {
        const image = document.createElement("img");
        image.src = link;
        image.alt = "";
        image.loading = "lazy";
        image.decoding = "async";
        image.className = `h-full w-full object-cover ${thumbnailSpan(links.length, index)}`;
        image.addEventListener("error", () => image.classList.add("invisible"), { once: true });
        mosaic.append(image);
    });

    return mosaic;
}

function thumbnailSpan(count, index) {
    if (count === 1)
        return "col-span-2 row-span-2";

    if (count === 2 || (count === 3 && index === 0))
        return "row-span-2";

    return "";
}

function formatMeta(collection) {
    const memories = collection.memoryCount === 1 ? "1 MEMÓRIA" : `${collection.memoryCount} MEMÓRIAS`;
    const date = DATE_FORMAT.format(new Date(collection.createdAt)).replace(/\./g, "").toUpperCase();
    const parts = [memories, date];

    if (collection.createdBy)
        parts.push(`POR ${collection.createdBy.toUpperCase()}`);

    return parts.join(" · ");
}

function toggleCreateForm(open) {
    elements.createForm.hidden = !open;
    elements.toggleCreate.setAttribute("aria-expanded", String(open));

    if (open) {
        field(elements.createForm, "name").focus();
    } else {
        elements.createForm.reset();
        clearErrors(elements.createForm);
    }
}

async function createCollection(event) {
    event.preventDefault();

    const form = elements.createForm;
    clearErrors(form);

    const name = field(form, "name").value.trim();
    const description = field(form, "description").value.trim();

    if (!name) {
        showFieldError(form, "name", "Informe o nome da coleção.");
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        const address = await postJsonForLocation(COLLECTIONS_ENDPOINT, { name, description: description || null });
        const id = address?.split("/").filter(Boolean).pop();

        location.assign(id ? `${COLLECTION_PAGE}?id=${encodeURIComponent(id)}` : location.pathname);
    } catch (error) {
        setBusy(form, false);

        if (error.status === 409)
            showFieldError(form, "name", error.message);
        else
            showApiError(form, error);

        focusFirstInvalid(form);
    }
}

function setResultsStatus(message, tone = "info") {
    elements.resultsStatus.textContent = message;
    elements.resultsStatus.dataset.tone = tone;
    elements.resultsStatus.hidden = !message;
}

function createText(tagName, className, text) {
    const element = document.createElement(tagName);
    element.className = className;
    element.textContent = text;
    return element;
}
