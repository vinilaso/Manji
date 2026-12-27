import { postJsonForLocation } from "/js/api.js";
import { mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";
import { getMyGroups, groupPageUrl, ROLE_LABELS } from "/js/groups.js";
import { formIsBusy, setupModal } from "/js/modal.js";
import { getAuthenticatedUser } from "/js/session.js";

const LOGIN_PAGE = "/login";
const GROUPS_ENDPOINT = "/groups";

const CARD_CLASSES = "group flex h-full flex-col gap-3 rounded-[28px] border border-umber bg-soot p-[clamp(20px,3vw,28px)] no-underline transition-colors hover:border-[#5C5146] focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome";

const elements = {
    loadError: document.querySelector("[data-load-error]"),
    toggleCreate: document.querySelector("[data-toggle-create]"),
    createForm: document.querySelector("[data-create-form]"),
    cancelCreate: document.querySelector("[data-cancel-create]"),
    groups: document.querySelector("[data-groups]"),
    groupsStatus: document.querySelector("[data-groups-status]"),
    groupsCount: document.querySelector("[data-groups-count]"),
    createDialog: document.querySelector("[data-create-group-dialog]"),
};

const createModal = setupModal(elements.createDialog, {
    onClose: resetCreateForm,
    isBusy: formIsBusy(elements.createForm),
});

mountAppHeader(document.querySelector("[data-app-header]"), { current: "groups" });

document.querySelector("[data-retry]").addEventListener("click", initialize);
elements.toggleCreate.addEventListener("click", openCreateForm);
elements.cancelCreate.addEventListener("click", () => createModal.close());
elements.createForm.addEventListener("submit", createGroup);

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
        loadGroups();
    } catch (error) {
        document.querySelector("[data-load-error-message]").textContent = error.message;
        document.body.removeAttribute("aria-busy");
        elements.loadError.hidden = false;
    }
}

async function loadGroups() {
    setStatus("Carregando seus grupos…");

    try {
        const groups = await getMyGroups({ refresh: true });
        renderGroups(groups);
    } catch (error) {
        elements.groups.replaceChildren();
        elements.groupsCount.textContent = "";
        setStatus(error.message, "error");
    }
}

function renderGroups(groups) {
    elements.groups.replaceChildren(...groups.map(createGroupCard));
    elements.groupsCount.textContent = groups.length === 1 ? "1 GRUPO" : `${groups.length} GRUPOS`;

    if (groups.length === 0) {
        setStatus("Você ainda não participa de nenhum grupo. Use “Novo grupo” para criar um e adicionar as pessoas com quem quer compartilhar coleções.");
    } else {
        setStatus("");
    }
}

function createGroupCard(group) {
    const item = document.createElement("li");
    const link = document.createElement("a");
    link.href = groupPageUrl(group.id);
    link.className = CARD_CLASSES;

    const meta = [
        (ROLE_LABELS[group.myRole] ?? group.myRole).toUpperCase(),
        group.memberCount === 1 ? "1 MEMBRO" : `${group.memberCount} MEMBROS`,
        group.collectionCount === 1 ? "1 COLEÇÃO" : `${group.collectionCount} COLEÇÕES`,
    ];

    link.append(
        createText("p", "font-mono text-[11px] tracking-[0.16em] text-ash", meta.join(" · ")),
        createText("h3", "font-display text-[28px] leading-[1.15] break-words text-ivory group-hover:text-white", group.name));

    if (group.description)
        link.append(createText("p", "line-clamp-3 text-sm leading-relaxed text-dust", group.description));

    item.append(link);
    return item;
}

function openCreateForm() {
    elements.toggleCreate.setAttribute("aria-expanded", "true");
    createModal.open();
    field(elements.createForm, "name").focus();
}

function resetCreateForm() {
    elements.createForm.reset();
    clearErrors(elements.createForm);
    setBusy(elements.createForm, false);
    elements.toggleCreate.setAttribute("aria-expanded", "false");
}

async function createGroup(event) {
    event.preventDefault();

    const form = elements.createForm;
    clearErrors(form);

    const name = field(form, "name").value.trim();
    const description = field(form, "description").value.trim();

    if (!name) {
        showFieldError(form, "name", "Informe o nome do grupo.");
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        const address = await postJsonForLocation(GROUPS_ENDPOINT, { name, description: description || null });
        const id = address?.split("/").filter(Boolean).pop();

        location.assign(id ? groupPageUrl(id) : location.pathname);
    } catch (error) {
        setBusy(form, false);
        showApiError(form, error);
        focusFirstInvalid(form);
    }
}

function setStatus(message, tone = "info") {
    elements.groupsStatus.textContent = message;
    elements.groupsStatus.dataset.tone = tone;
    elements.groupsStatus.hidden = !message;
}

function createText(tagName, className, text) {
    const element = document.createElement(tagName);
    element.className = className;
    element.textContent = text;
    return element;
}
