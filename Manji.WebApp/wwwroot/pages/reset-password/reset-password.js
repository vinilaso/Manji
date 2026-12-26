import { mountArtPanel } from "/js/art-panel.js";
import { postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";

const RESET_ENDPOINT = "/identity/reset-password";
const LINK_STORAGE_KEY = "manji.reset-password-link";
const INVALID_TOKEN_ERROR = "User.InvalidPasswordResetToken";
const PASSWORD_MAX_LENGTH = 128;
const TOKEN_MAX_LENGTH = 1024;

const PASSWORD_RULES = {
    length: password => password.length >= 6,
    upper: password => /[A-Z]/.test(password),
    lower: password => /[a-z]/.test(password),
    digit: password => /[0-9]/.test(password),
    symbol: password => /[^A-Za-z0-9]/.test(password),
};

mountArtPanel(document.querySelector("[data-art-panel]"));

const views = document.querySelectorAll("[data-view]");
const form = document.querySelector("[data-reset-form]");
const passwordRules = document.querySelectorAll("[data-rule]");

const link = readLink();

field(form, "password").addEventListener("input", event => updatePasswordRules(event.target.value));
form.addEventListener("submit", resetPassword);

if (link) {
    document.querySelector("[data-email]").textContent = link.email;
    document.querySelector("[data-username]").value = link.email;
    showView("form");
} else {
    showView("invalid");
}

/**
 * The e-mail link carries #email=...&token=... in the fragment, which the browser never sends to the server.
 * The fragment is removed from the address bar and kept in sessionStorage, so reloading the page still works.
 */
function readLink() {
    const fromHash = parseLink(location.hash.slice(1));

    if (location.hash)
        history.replaceState(null, "", location.pathname + location.search);

    if (fromHash) {
        storeLink(fromHash);
        return fromHash;
    }

    if (location.hash)
        forgetLink();

    return readStoredLink();
}

function parseLink(value) {
    if (!value)
        return null;

    const params = new URLSearchParams(value);
    const email = params.get("email")?.trim();
    const token = params.get("token")?.trim();

    if (!email || !token || token.length > TOKEN_MAX_LENGTH)
        return null;

    return { email, token };
}

async function resetPassword(event) {
    event.preventDefault();
    clearErrors(form);

    const password = field(form, "password").value;
    const confirmation = field(form, "passwordConfirmation").value;

    if (!validatePassword(password, confirmation)) {
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        await postJson(RESET_ENDPOINT, { email: link.email, token: link.token, password });

        forgetLink();
        form.reset();
        showView("completed");
        document.querySelector('[data-view="completed"]').focus();
    } catch (error) {
        setBusy(form, false);
        handleResetError(error);
    }
}

function handleResetError(error) {
    if (error.problem?.type === INVALID_TOKEN_ERROR) {
        forgetLink();
        showView("invalid");
        return;
    }

    if (error.status === 400 && error.problem?.type?.startsWith("Password")) {
        showFieldError(form, "password", error.message);
        focusFirstInvalid(form);
        return;
    }

    showApiError(form, error);
    focusFirstInvalid(form);
}

function validatePassword(password, confirmation) {
    const passwordMessage = passwordError(password);
    const confirmationMessage = confirmationError(password, confirmation);

    if (passwordMessage)
        showFieldError(form, "password", passwordMessage);

    if (confirmationMessage)
        showFieldError(form, "passwordConfirmation", confirmationMessage);

    return !passwordMessage && !confirmationMessage;
}

function passwordError(password) {
    if (!password)
        return "Crie uma senha.";

    if (password.length > PASSWORD_MAX_LENGTH)
        return `A senha pode ter no máximo ${PASSWORD_MAX_LENGTH} caracteres.`;

    if (!Object.values(PASSWORD_RULES).every(isMet => isMet(password)))
        return "A senha ainda não atende a todas as regras.";

    return null;
}

function confirmationError(password, confirmation) {
    if (!confirmation)
        return "Repita a senha.";

    if (confirmation !== password)
        return "As senhas não são iguais.";

    return null;
}

function updatePasswordRules(password) {
    for (const rule of passwordRules) {
        const met = PASSWORD_RULES[rule.dataset.rule](password);

        rule.dataset.met = String(met);
        rule.querySelector("[data-rule-marker]").textContent = met ? "●" : "○";
    }
}

function showView(name) {
    for (const view of views)
        view.hidden = view.dataset.view !== name;
}

function readStoredLink() {
    try {
        return parseLink(sessionStorage.getItem(LINK_STORAGE_KEY));
    } catch {
        return null;
    }
}

function storeLink(value) {
    try {
        sessionStorage.setItem(LINK_STORAGE_KEY, new URLSearchParams(value).toString());
    } catch {
        // Without storage, reloading the page asks for the link again.
    }
}

function forgetLink() {
    try {
        sessionStorage.removeItem(LINK_STORAGE_KEY);
    } catch {
        // Nothing stored to remove.
    }
}
