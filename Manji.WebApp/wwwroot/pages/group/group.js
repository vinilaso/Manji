import { deleteJson, getJson, postJson, putJson } from "/js/api.js";
import { getInitials, mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError, showFormError } from "/js/forms.js";
import { MY_GROUPS_PAGE, ROLE_LABELS } from "/js/groups.js";
import { formIsBusy, setupModal } from "/js/modal.js";
import { getAuthenticatedUser } from "/js/session.js";

const LOGIN_PAGE = "/login";
const GALLERY_PAGE = "/gallery";
const GROUPS_ENDPOINT = "/groups";
const CONFIRM_TIMEOUT_MS = 5000;

const DATE_FORMAT = new Intl.DateTimeFormat("pt-BR", { day: "numeric", month: "short", year: "numeric", timeZone: "America/Sao_Paulo" });

const SMALL_BUTTON_CLASSES = "inline-flex min-h-11 shrink-0 cursor-pointer items-center rounded-full border border-[#5C5146] bg-transparent px-4 text-sm text-ivory transition-colors hover:border-ivory focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-not-allowed disabled:opacity-50 data-[confirm=true]:border-alert data-[confirm=true]:text-alert";

const groupId = new URLSearchParams(location.search).get("id");

const elements = {
    loadError: document.querySelector("[data-load-error]"),
    loadErrorTitle: document.querySelector("[data-load-error-title]"),
    loadErrorMessage: document.querySelector("[data-load-error-message]"),
    retry: document.querySelector("[data-retry]"),
    meta: document.querySelector("[data-group-meta]"),
    name: document.querySelector("[data-group-name]"),
    description: document.querySelector("[data-group-description]"),
    collectionsLink: document.querySelector("[data-group-collections]"),
    toggleEdit: document.querySelector("[data-toggle-edit]"),
    editForm: document.querySelector("[data-edit-form]"),
    cancelEdit: document.querySelector("[data-cancel-edit]"),
    addMemberForm: document.querySelector("[data-add-member-form]"),
    addMemberDialog: document.querySelector("[data-add-member-dialog]"),
    openAddMember: document.querySelector("[data-open-add-member]"),
    editDialog: document.querySelector("[data-edit-group-dialog]"),
    members: document.querySelector("[data-members]"),
    membersCount: document.querySelector("[data-members-count]"),
    membersStatus: document.querySelector("[data-members-status]"),
    dangerHint: document.querySelector("[data-danger-hint]"),
    dangerStatus: document.querySelector("[data-danger-status]"),
    leaveGroup: document.querySelector("[data-leave-group]"),
    deleteGroup: document.querySelector("[data-delete-group]"),
};

let currentUserId = null;
let group = null;

mountAppHeader(document.querySelector("[data-app-header]"), { current: "groups" });

elements.retry.addEventListener("click", initialize);
const editModal = setupModal(elements.editDialog, {
    onClose: () => {
        clearErrors(elements.editForm);
        setBusy(elements.editForm, false);
        elements.toggleEdit.setAttribute("aria-expanded", "false");
    },
    isBusy: formIsBusy(elements.editForm),
});

const addMemberModal = setupModal(elements.addMemberDialog, {
    onClose: () => {
        elements.addMemberForm.reset();
        clearErrors(elements.addMemberForm);
        setBusy(elements.addMemberForm, false);
    },
    isBusy: formIsBusy(elements.addMemberForm),
});

elements.toggleEdit.addEventListener("click", openEditForm);
elements.cancelEdit.addEventListener("click", () => editModal.close());
elements.openAddMember.addEventListener("click", () => {
    addMemberModal.open();
    field(elements.addMemberForm, "email").focus();
});
elements.editForm.addEventListener("submit", updateGroup);
elements.addMemberForm.addEventListener("submit", addMember);
elements.leaveGroup.addEventListener("click", () => confirmThen(elements.leaveGroup, "Confirmar saída", leaveGroup));
elements.deleteGroup.addEventListener("click", () => confirmThen(elements.deleteGroup, "Confirmar exclusão", deleteGroup));

initialize();

async function initialize() {
    elements.loadError.hidden = true;

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        if (!groupId) {
            showLoadError("Grupo não informado.", "Abra um grupo a partir da lista de grupos.", false);
            return;
        }

        currentUserId = user.id;
        group = await getJson(groupUrl());

        renderAppHeader(user);
        renderGroup();
    } catch (error) {
        if (error.status === 404 || error.status === 400)
            showLoadError("Grupo não encontrado.", "Ele pode ter sido excluído, ou você não faz parte dele.", false);
        else
            showLoadError("Não foi possível carregar o grupo.", error.message, true);
    }
}

function showLoadError(title, message, canRetry) {
    elements.loadErrorTitle.textContent = title;
    elements.loadErrorMessage.textContent = message;
    elements.retry.hidden = !canRetry;

    if (!canRetry && !elements.loadError.querySelector("[data-back-to-groups]")) {
        const link = document.createElement("a");
        link.href = MY_GROUPS_PAGE;
        link.dataset.backToGroups = "";
        link.className = "inline-flex w-fit items-center justify-center rounded-sm bg-ivory px-6 py-3 font-mono text-xs tracking-[0.18em] text-ink no-underline transition-colors hover:bg-linen";
        link.textContent = "VOLTAR PARA OS GRUPOS";
        elements.loadError.append(link);
    }

    document.querySelector("[data-page]").hidden = true;
    document.body.removeAttribute("aria-busy");
    elements.loadError.hidden = false;
}

function groupUrl(suffix = "") {
    return `${GROUPS_ENDPOINT}/${encodeURIComponent(groupId)}${suffix}`;
}

function isOwner() {
    return group?.myRole === "Owner";
}

/* Rendering */

function renderGroup() {
    document.title = `${group.name} · Manji`;
    elements.name.textContent = group.name;
    elements.description.textContent = group.description ?? "";
    elements.description.hidden = !group.description;
    elements.meta.textContent = ["GRUPO", `VOCÊ É ${(ROLE_LABELS[group.myRole] ?? group.myRole).toUpperCase()}`].join(" · ");
    elements.collectionsLink.href = `${GALLERY_PAGE}?groupId=${encodeURIComponent(group.id)}`;

    for (const element of document.querySelectorAll("[data-owner-only]"))
        element.hidden = !isOwner();

    renderMembers();
    renderDangerZone();
}

function renderMembers() {
    elements.members.replaceChildren(...group.members.map(createMemberRow));
    elements.membersCount.textContent = group.members.length === 1 ? "1 MEMBRO" : `${group.members.length} MEMBROS`;
}

function createMemberRow(member) {
    const isMe = member.userId === currentUserId;

    const item = document.createElement("li");
    item.className = "flex flex-wrap items-center gap-x-4 gap-y-3 border-t border-umber py-3.5";

    const avatar = createText("span", "flex h-11 w-11 shrink-0 items-center justify-center rounded-full bg-umber text-[13px] font-medium text-linen", getInitials(member.name, ""));
    avatar.setAttribute("aria-hidden", "true");

    const text = document.createElement("span");
    text.className = "flex min-w-[160px] flex-1 flex-col gap-0.5";
    text.append(
        createText("span", "truncate text-[15px] text-ivory", isMe ? `${member.name} (você)` : member.name),
        createText("span", "font-mono text-[11px] tracking-[0.16em] text-ash",
            `${(ROLE_LABELS[member.role] ?? member.role).toUpperCase()} · DESDE ${formatDate(member.joinedAt)}`));

    item.append(avatar, text);

    if (isOwner() && !isMe) {
        const actions = document.createElement("span");
        actions.className = "ml-auto flex flex-wrap gap-2";

        const nextRole = member.role === "Owner" ? "Member" : "Owner";
        const roleButton = createButton(nextRole === "Owner" ? "Tornar dono" : "Tornar membro", () => changeRole(member, nextRole, roleButton));
        roleButton.setAttribute("aria-label", `${roleButton.textContent}: ${member.name}`);

        const removeButton = createButton("Remover", () => confirmThen(removeButton, "Confirmar", () => removeMember(member, removeButton)));
        removeButton.setAttribute("aria-label", `Remover ${member.name} do grupo`);

        actions.append(roleButton, removeButton);
        item.append(actions);
    }

    return item;
}

function renderDangerZone() {
    const owners = group.members.filter(member => member.role === "Owner").length;
    const lastOwner = isOwner() && owners === 1;

    elements.leaveGroup.disabled = lastOwner;

    if (lastOwner) {
        elements.dangerHint.textContent = group.members.length > 1
            ? "Você é o único dono. Para sair, torne outro membro dono antes. Só é possível excluir um grupo sem coleções."
            : "Você é o único membro. Para deixar de usar o grupo, exclua-o. Só é possível excluir um grupo sem coleções.";
    } else if (isOwner()) {
        elements.dangerHint.textContent = "Ao sair, você deixa de ver as coleções deste grupo. Só é possível excluir um grupo sem coleções.";
    } else {
        elements.dangerHint.textContent = "Ao sair, você deixa de ver as coleções deste grupo.";
    }
}

/* Editing */

function openEditForm() {
    const form = elements.editForm;
    clearErrors(form);

    field(form, "name").value = group.name;
    field(form, "description").value = group.description ?? "";

    elements.toggleEdit.setAttribute("aria-expanded", "true");
    editModal.open();
    field(form, "name").focus();
}

async function updateGroup(event) {
    event.preventDefault();

    const form = elements.editForm;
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
        group = await putJson(groupUrl(), { name, description: description || null });
        renderGroup();
        setBusy(form, false);
        editModal.close();
    } catch (error) {
        setBusy(form, false);
        showApiError(form, error);
        focusFirstInvalid(form);
    }
}

/* Members */

async function addMember(event) {
    event.preventDefault();

    const form = elements.addMemberForm;
    clearErrors(form);
    setMembersStatus("");

    const email = field(form, "email").value.trim();

    if (!email || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
        showFieldError(form, "email", "Informe um e-mail válido.");
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        group = await postJson(groupUrl("/members"), { email });
        renderGroup();
        setBusy(form, false);
        addMemberModal.close();
        setMembersStatus("Membro adicionado.");
    } catch (error) {
        if (error.status === 404 || error.status === 409)
            showFieldError(form, "email", error.message);
        else
            showApiError(form, error);

        focusFirstInvalid(form);
    } finally {
        setBusy(form, false);
    }
}

async function changeRole(member, role, button) {
    button.disabled = true;
    setMembersStatus("");

    try {
        group = await putJson(groupUrl(`/members/${encodeURIComponent(member.userId)}`), { role });
        renderGroup();
        setMembersStatus(role === "Owner" ? `${member.name} agora é dono.` : `${member.name} agora é membro.`);
    } catch (error) {
        button.disabled = false;
        setMembersStatus(error.message, "error");
    }
}

async function removeMember(member, button) {
    button.disabled = true;
    setMembersStatus("");

    try {
        await deleteJson(groupUrl(`/members/${encodeURIComponent(member.userId)}`));
        group = { ...group, members: group.members.filter(item => item.userId !== member.userId) };
        renderGroup();
        setMembersStatus(`${member.name} foi removido do grupo.`);
    } catch (error) {
        button.disabled = false;
        setMembersStatus(error.message, "error");
    }
}

/* Leaving and deleting */

async function leaveGroup() {
    await runDangerAction(elements.leaveGroup, () => deleteJson(groupUrl(`/members/${encodeURIComponent(currentUserId)}`)));
}

async function deleteGroup() {
    await runDangerAction(elements.deleteGroup, () => deleteJson(groupUrl()));
}

async function runDangerAction(button, action) {
    button.disabled = true;
    elements.dangerStatus.hidden = true;

    try {
        await action();
        location.assign(MY_GROUPS_PAGE);
    } catch (error) {
        button.disabled = false;
        elements.dangerStatus.textContent = error.message;
        elements.dangerStatus.hidden = false;
    }
}

/**
 * Asks for a second click before running an action that cannot be undone.
 */
function confirmThen(button, confirmLabel, action) {
    if (button.dataset.confirm === "true") {
        clearTimeout(Number(button.dataset.confirmTimer));
        resetConfirm(button);
        action();
        return;
    }

    button.dataset.idleText = button.textContent;
    button.dataset.confirm = "true";
    button.textContent = confirmLabel;
    button.dataset.confirmTimer = String(setTimeout(() => resetConfirm(button), CONFIRM_TIMEOUT_MS));
}

function resetConfirm(button) {
    button.dataset.confirm = "false";

    if (button.dataset.idleText)
        button.textContent = button.dataset.idleText;
}

/* Helpers */

function setMembersStatus(message, tone = "info") {
    elements.membersStatus.textContent = message;
    elements.membersStatus.dataset.tone = tone;
}

function formatDate(value) {
    return DATE_FORMAT.format(new Date(value)).replace(/\./g, "").toUpperCase();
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
    button.className = SMALL_BUTTON_CLASSES;
    button.textContent = label;
    button.addEventListener("click", onClick);
    return button;
}
