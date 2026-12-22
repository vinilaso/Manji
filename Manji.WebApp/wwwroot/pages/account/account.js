import { mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { mountArtPanel } from "/js/art-panel.js";
import { getAuthenticatedUser, signOut } from "/js/session.js";

const LOGIN_PAGE = "/login";

const ROLE_LABELS = {
    Member: "Membro",
    Admin: "Administrador",
};

const DATE_FORMAT = new Intl.DateTimeFormat("pt-BR", { dateStyle: "long", timeStyle: "short" });

mountAppHeader(document.querySelector("[data-app-header]"), { current: "account" });
mountArtPanel(document.querySelector("[data-art-panel]"));

const views = document.querySelectorAll("[data-view]");
const signOutButton = document.querySelector("[data-sign-out]");
const signOutError = document.querySelector("[data-sign-out-error]");

document.querySelector("[data-retry]").addEventListener("click", loadUser);
signOutButton.addEventListener("click", endSession);

loadUser();

async function loadUser() {
    showView("loading");

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        renderAppHeader(user);
        showUser(user);
    } catch (error) {
        document.querySelector("[data-error-message]").textContent = error.message;
        showView("error");
    }
}

function showUser(user) {
    setUserField("name", user.name);
    setUserField("email", user.email);
    setUserField("role", ROLE_LABELS[user.role] ?? user.role);
    setUserField("createdAt", formatDate(user.createdAt));

    document.querySelector("[data-admin-link]").hidden = user.role !== "Admin";
    document.querySelector("[data-user-greeting]").textContent = `Olá, ${firstName(user.name)}`;
    document.title = `Manji — ${user.name}`;

    showView("account");
}

async function endSession() {
    signOutError.hidden = true;
    setButtonBusy(signOutButton, true);

    try {
        await signOut();
        location.replace(LOGIN_PAGE);
    } catch (error) {
        signOutError.textContent = error.message;
        signOutError.hidden = false;
        setButtonBusy(signOutButton, false);
    }
}

function setUserField(key, value) {
    document.querySelector(`[data-user="${key}"]`).textContent = value ?? "—";
}

function firstName(name) {
    return name?.trim().split(/\s+/)[0] ?? "";
}

function formatDate(value) {
    return value ? DATE_FORMAT.format(new Date(value)) : null;
}

function showView(name) {
    for (const view of views)
        view.hidden = view.dataset.view !== name;
}

function setButtonBusy(button, busy) {
    button.dataset.idleLabel ??= button.textContent;
    button.disabled = busy;
    button.textContent = busy ? button.dataset.busyLabel : button.dataset.idleLabel;
}
