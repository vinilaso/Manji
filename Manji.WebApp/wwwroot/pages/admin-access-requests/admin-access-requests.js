import { getJson, postJson } from "/js/api.js";
import { mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { getAuthenticatedUser } from "/js/session.js";

const LIST_ENDPOINT = "/admin/access-requests";
const APPROVE_ENDPOINT = "/admin/access-request/approve";
const LOGIN_PAGE = "/login";

const DEFAULT_STATUS = "Pending";
const CONFIRMATION_TIMEOUT_MS = 5000;

const STATUSES = {
    Pending: { empty: "Nenhuma solicitação pendente.", one: "1 solicitação pendente", many: count => `${count} solicitações pendentes` },
    Approved: { empty: "Nenhuma solicitação aprovada.", one: "1 solicitação aprovada", many: count => `${count} solicitações aprovadas` },
    Rejected: { empty: "Nenhuma solicitação recusada.", one: "1 solicitação recusada", many: count => `${count} solicitações recusadas` },
};

const DATE_FORMAT = new Intl.DateTimeFormat("pt-BR", { dateStyle: "medium", timeStyle: "short" });

const views = document.querySelectorAll("[data-view]");
const statusButtons = document.querySelectorAll("[data-status]");
const list = document.querySelector("[data-requests]");
const template = document.querySelector("[data-request-template]");
const summary = document.querySelector("[data-summary]");
const empty = document.querySelector("[data-empty]");
const announcement = document.querySelector("[data-announcement]");

let currentStatus = readStatusFromUrl();

mountAppHeader(document.querySelector("[data-app-header]"), { current: "admin" });

document.querySelector("[data-retry]").addEventListener("click", () => loadRequests());

for (const button of statusButtons)
    button.addEventListener("click", () => selectStatus(button.dataset.status));

start();

async function start() {
    showView("loading");

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        renderAppHeader(user);

        if (user.role !== "Admin") {
            showView("restricted");
            return;
        }

        await loadRequests();
    } catch (error) {
        showError(error);
    }
}

async function selectStatus(status) {
    if (status === currentStatus)
        return;

    currentStatus = status;
    history.replaceState(null, "", `${location.pathname}?status=${status}`);
    hideAnnouncement();
    await loadRequests();
}

async function loadRequests() {
    updateStatusButtons();
    list.setAttribute("aria-busy", "true");

    try {
        const requests = await getJson(`${LIST_ENDPOINT}?status=${encodeURIComponent(currentStatus)}`);
        renderRequests(requests ?? []);
        showView("list");
    } catch (error) {
        if (error.status === 401) {
            location.replace(LOGIN_PAGE);
            return;
        }

        if (error.status === 403) {
            showView("restricted");
            return;
        }

        showError(error);
    } finally {
        list.removeAttribute("aria-busy");
    }
}

function renderRequests(requests) {
    list.replaceChildren(...requests.map(createRequestItem));
    updateSummary();
}

function createRequestItem(request) {
    const item = template.content.firstElementChild.cloneNode(true);

    item.querySelector('[data-field="name"]').textContent = request.name;
    item.querySelector('[data-field="email"]').textContent = request.email;
    item.querySelector('[data-field="dates"]').textContent = describeDates(request);

    if (request.status === "Pending")
        setUpApproval(item, request);

    return item;
}

function setUpApproval(item, request) {
    const actions = item.querySelector("[data-actions]");
    const approveButton = item.querySelector("[data-approve]");
    const cancelButton = item.querySelector("[data-cancel]");
    let confirmationTimer = null;

    actions.hidden = false;
    approveButton.setAttribute("aria-label", `Aprovar a solicitação de ${request.name}`);

    const resetConfirmation = () => {
        clearTimeout(confirmationTimer);
        delete approveButton.dataset.confirming;
        approveButton.textContent = "APROVAR";
        cancelButton.hidden = true;
    };

    cancelButton.addEventListener("click", () => {
        resetConfirmation();
        approveButton.focus();
    });

    approveButton.addEventListener("click", async () => {
        if (!approveButton.dataset.confirming) {
            approveButton.dataset.confirming = "true";
            approveButton.textContent = "CONFIRMAR APROVAÇÃO";
            cancelButton.hidden = false;
            confirmationTimer = setTimeout(resetConfirmation, CONFIRMATION_TIMEOUT_MS);
            return;
        }

        clearTimeout(confirmationTimer);
        await approve(item, request, approveButton, cancelButton, resetConfirmation);
    });
}

async function approve(item, request, approveButton, cancelButton, resetConfirmation) {
    approveButton.disabled = true;
    cancelButton.disabled = true;
    approveButton.textContent = "APROVANDO…";

    try {
        await postJson(APPROVE_ENDPOINT, { accessRequestId: request.id });

        item.remove();
        updateSummary();
        announce(`Solicitação de ${request.name} aprovada. O e-mail para criar a senha foi enviado.`);
    } catch (error) {
        if (error.status === 401) {
            location.replace(LOGIN_PAGE);
            return;
        }

        approveButton.disabled = false;
        cancelButton.disabled = false;
        resetConfirmation();

        if (error.status === 400 || error.status === 404) {
            announce(`${error.message} A lista foi atualizada.`, "error");
            await loadRequests();
            return;
        }

        announce(error.message, "error");
    }
}

function describeDates(request) {
    const requested = `Pedido em ${formatDate(request.requestedAt)}`;

    if (request.status === "Approved")
        return `${requested} · Aprovado em ${formatDate(request.decidedAt)}`;

    if (request.status === "Rejected")
        return `${requested} · Recusado em ${formatDate(request.decidedAt)}`;

    return requested;
}

function updateSummary() {
    const count = list.children.length;
    const texts = STATUSES[currentStatus];

    summary.textContent = count === 0 ? "" : count === 1 ? texts.one : texts.many(count);
    summary.hidden = count === 0;
    empty.textContent = texts.empty;
    empty.hidden = count > 0;
    list.hidden = count === 0;
}

function updateStatusButtons() {
    for (const button of statusButtons)
        button.setAttribute("aria-pressed", String(button.dataset.status === currentStatus));
}

function announce(message, tone = "info") {
    announcement.textContent = message;
    announcement.dataset.tone = tone;
    announcement.hidden = false;
}

function hideAnnouncement() {
    announcement.hidden = true;
    announcement.textContent = "";
}

function showError(error) {
    document.querySelector("[data-error-message]").textContent = error.message;
    showView("error");
}

function showView(name) {
    for (const view of views)
        view.hidden = view.dataset.view !== name;
}

function readStatusFromUrl() {
    const status = new URLSearchParams(location.search).get("status");
    return status in STATUSES ? status : DEFAULT_STATUS;
}

function formatDate(value) {
    return value ? DATE_FORMAT.format(new Date(value)) : "—";
}
