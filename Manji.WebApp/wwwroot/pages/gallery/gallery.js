import { getJson, postJsonForLocation, putJson } from "/js/api.js";
import { mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";
import { fillGroupSelect, getMyGroups } from "/js/groups.js";
import { formIsBusy, setupModal } from "/js/modal.js";
import { getAuthenticatedUser } from "/js/session.js";

const LOGIN_PAGE = "/login";
const COLLECTION_PAGE = "/collection";
const COLLECTIONS_ENDPOINT = "/gallery/collections";
const UNGROUPED_ENDPOINT = "/gallery/collections/ungrouped";
const MY_GROUPS_PAGE = "/my-groups";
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
    createGroup: document.querySelector("[data-create-group]"),
    noGroups: document.querySelector("[data-no-groups]"),
    searchGroup: document.querySelector("[data-search-group]"),
    ungrouped: document.querySelector("[data-ungrouped]"),
    ungroupedList: document.querySelector("[data-ungrouped-list]"),
    ungroupedCount: document.querySelector("[data-ungrouped-count]"),
    createDialog: document.querySelector("[data-create-collection-dialog]"),
    toggleFilters: document.querySelector("[data-toggle-filters]"),
    toggleFiltersLabel: document.querySelector("[data-toggle-filters-label]"),
    filtersCount: document.querySelector("[data-filters-count]"),
    clearFilters: document.querySelector("[data-clear-filters]"),
};

const createModal = setupModal(elements.createDialog, {
    onClose: resetCreateForm,
    isBusy: formIsBusy(elements.createForm),
});

let myGroups = [];

let currentPage = 1;
let searchSequence = 0;

mountAppHeader(document.querySelector("[data-app-header]"), { current: "gallery" });

document.querySelector("[data-retry]").addEventListener("click", initialize);
elements.toggleCreate.addEventListener("click", openCreateForm);
elements.cancelCreate.addEventListener("click", () => createModal.close());
elements.toggleFilters.addEventListener("click", () => setFiltersOpen(elements.searchForm.hidden));
elements.clearFilters.addEventListener("click", clearFilters);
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
        await loadGroups();
        applyFiltersFromUrl();
        loadCollections(currentPage);
        loadUngrouped();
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
    fillGroupSelect(elements.searchGroup, myGroups, { emptyLabel: "Todos os grupos", selected: params.get("groupId") ?? "" });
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
    const groupId = field(form, "groupId").value;
    const from = field(form, "from").value;
    const to = field(form, "to").value;
    const order = field(form, "order").value;

    if (text)
        filters.set("text", text);

    if (groupId)
        filters.set("groupId", groupId);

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
    renderFiltersSummary();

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
        renderResults(result, filters.has("text") || filters.has("groupId") || filters.has("from") || filters.has("to"));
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
    const parts = [collection.groupName ? collection.groupName.toUpperCase() : "SEM GRUPO", memories, date];

    if (collection.createdBy)
        parts.push(`POR ${collection.createdBy.toUpperCase()}`);

    return parts.join(" · ");
}

function openCreateForm() {
    fillGroupSelect(elements.createGroup, myGroups, { emptyLabel: "Escolha um grupo", selected: field(elements.searchForm, "groupId").value });
    elements.noGroups.hidden = myGroups.length > 0;
    elements.createGroup.disabled = myGroups.length === 0;

    elements.toggleCreate.setAttribute("aria-expanded", "true");
    createModal.open();
    field(elements.createForm, myGroups.length === 0 || elements.createGroup.value ? "name" : "groupId").focus();
}

function resetCreateForm() {
    elements.createForm.reset();
    clearErrors(elements.createForm);
    setBusy(elements.createForm, false);
    elements.toggleCreate.setAttribute("aria-expanded", "false");
}

/* Filters: hidden by default, with the number of active filters on the button. */

function setFiltersOpen(open) {
    elements.searchForm.hidden = !open;
    elements.toggleFilters.setAttribute("aria-expanded", String(open));
    elements.toggleFiltersLabel.textContent = open ? "Esconder filtros" : "Mostrar filtros";

    if (open)
        field(elements.searchForm, "text").focus();
}

function renderFiltersSummary() {
    const filters = readFilters();
    const count = filters.size;

    elements.filtersCount.textContent = String(count);
    elements.filtersCount.hidden = count === 0;
    elements.clearFilters.hidden = count === 0;
}

function clearFilters() {
    const form = elements.searchForm;

    field(form, "text").value = "";
    field(form, "groupId").value = "";
    field(form, "from").value = "";
    field(form, "to").value = "";
    field(form, "order").value = DEFAULT_ORDER;

    loadCollections(1);
}

async function createCollection(event) {
    event.preventDefault();

    const form = elements.createForm;
    clearErrors(form);

    const groupId = field(form, "groupId").value;
    const name = field(form, "name").value.trim();
    const description = field(form, "description").value.trim();

    if (!groupId)
        showFieldError(form, "groupId", myGroups.length === 0 ? "Crie um grupo antes de criar coleções." : "Escolha o grupo da coleção.");

    if (!name)
        showFieldError(form, "name", "Informe o nome da coleção.");

    if (!groupId || !name) {
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        const address = await postJsonForLocation(COLLECTIONS_ENDPOINT, { groupId, name, description: description || null });
        const id = address?.split("/").filter(Boolean).pop();

        location.assign(id ? `${COLLECTION_PAGE}?id=${encodeURIComponent(id)}` : location.pathname);
    } catch (error) {
        setBusy(form, false);

        if (error.status === 409)
            showFieldError(form, "name", error.message);
        else if (error.status === 404)
            showFieldError(form, "groupId", error.message);
        else
            showApiError(form, error);

        focusFirstInvalid(form);
    }
}

/* Groups */

async function loadGroups() {
    try {
        myGroups = await getMyGroups();
    } catch {
        myGroups = [];
    }
}

/* Collections created before the groups */

async function loadUngrouped() {
    let collections;

    try {
        collections = await getJson(UNGROUPED_ENDPOINT);
    } catch {
        elements.ungrouped.hidden = true;
        return;
    }

    renderUngrouped(collections);
}

function renderUngrouped(collections) {
    elements.ungrouped.hidden = collections.length === 0;
    elements.ungroupedCount.textContent = collections.length === 1 ? "1 COLEÇÃO" : `${collections.length} COLEÇÕES`;
    elements.ungroupedList.replaceChildren(...collections.map(createUngroupedItem));
}

function createUngroupedItem(collection) {
    const item = document.createElement("li");
    item.className = "flex flex-wrap items-center gap-x-4 gap-y-3 border-t border-umber py-3.5";

    const text = document.createElement("span");
    text.className = "flex min-w-[200px] flex-1 flex-col gap-0.5";

    const link = document.createElement("a");
    link.href = `${COLLECTION_PAGE}?id=${encodeURIComponent(collection.id)}`;
    link.className = "truncate text-[15px] text-ivory underline-offset-4 hover:underline";
    link.textContent = collection.name;

    const memories = collection.memoryCount === 1 ? "1 MEMÓRIA" : `${collection.memoryCount} MEMÓRIAS`;
    text.append(link, createText("span", "font-mono text-[11px] tracking-[0.16em] text-ash", [memories, `POR ${collection.createdBy.toUpperCase()}`].join(" · ")));
    item.append(text);

    const status = createText("p", "basis-full text-sm text-alert", "");
    status.setAttribute("role", "status");
    status.hidden = true;

    if (myGroups.length === 0) {
        const hint = document.createElement("a");
        hint.href = MY_GROUPS_PAGE;
        hint.className = "text-sm text-linen underline underline-offset-4 hover:text-ivory";
        hint.textContent = "Crie um grupo para associar";
        item.append(hint);
        return item;
    }

    const controls = document.createElement("span");
    controls.className = "flex flex-wrap items-center gap-2";

    const select = document.createElement("select");
    select.className = "min-h-11 min-w-[180px] cursor-pointer rounded-full border border-[#5C5146] bg-[#14110E] px-4 text-sm text-ivory [color-scheme:dark] focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:opacity-50";
    select.setAttribute("aria-label", `Grupo para ${collection.name}`);
    fillGroupSelect(select, myGroups, { emptyLabel: "Escolha um grupo" });

    const button = document.createElement("button");
    button.type = "button";
    button.className = "inline-flex min-h-11 shrink-0 cursor-pointer items-center rounded-full bg-ivory px-4 text-sm font-medium text-ink transition-colors hover:bg-white focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-not-allowed disabled:opacity-50";
    button.textContent = "Associar";
    button.addEventListener("click", () => assignToGroup(collection, select, button, status, item));

    controls.append(select, button);
    item.append(controls, status);
    return item;
}

async function assignToGroup(collection, select, button, status, item) {
    status.hidden = true;

    if (!select.value) {
        status.textContent = "Escolha um grupo.";
        status.hidden = false;
        select.focus();
        return;
    }

    select.disabled = true;
    button.disabled = true;

    try {
        await putJson(`${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collection.id)}/group`, { groupId: select.value });

        item.remove();
        const remaining = elements.ungroupedList.childElementCount;
        elements.ungrouped.hidden = remaining === 0;
        elements.ungroupedCount.textContent = remaining === 1 ? "1 COLEÇÃO" : `${remaining} COLEÇÕES`;

        loadCollections(currentPage);
    } catch (error) {
        select.disabled = false;
        button.disabled = false;
        status.textContent = error.message;
        status.hidden = false;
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
