import { mountArtPanel } from "/js/art-panel.js";
import { postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError, showFormError } from "/js/forms.js";

const STATUS_ENDPOINT = "/identity/access-request/status";
const COMPLETE_ENDPOINT = "/identity/access-request/complete";

const TOKEN_STORAGE_KEY = "manji.access-request-token";
const TOKEN_PATTERN = /^[A-Za-z0-9_-]{43}$/;
const PASSWORD_MAX_LENGTH = 128;

const PASSWORD_RULES = {
    length: password => password.length >= 6,
    upper: password => /[A-Z]/.test(password),
    lower: password => /[a-z]/.test(password),
    digit: password => /[0-9]/.test(password),
    symbol: password => /[^A-Za-z0-9]/.test(password),
};

const DATE_FORMAT = new Intl.DateTimeFormat("pt-BR", { dateStyle: "long", timeStyle: "short" });

mountArtPanel(document.querySelector("[data-art-panel]"));

const views = document.querySelectorAll("[data-view]");
const form = document.querySelector("[data-complete-form]");
const passwordRules = document.querySelectorAll("[data-rule]");

const token = readToken();

document.querySelector("[data-retry]").addEventListener("click", loadStatus);
field(form, "password").addEventListener("input", event => updatePasswordRules(event.target.value));
form.addEventListener("submit", completeAccessRequest);

if (token)
    loadStatus();
else
    showView("invalid");

function readToken() {
    const fromLink = readTokenFromLink();

    if (location.hash)
        history.replaceState(null, "", location.pathname + location.search);

    if (fromLink === null)
        return readStoredToken();

    if (!TOKEN_PATTERN.test(fromLink)) {
        forgetToken();
        return null;
    }

    storeToken(fromLink);
    return fromLink;
}

function readTokenFromLink() {
    if (!location.hash)
        return null;

    try {
        return decodeURIComponent(location.hash.slice(1)).trim();
    } catch {
        return "";
    }
}

async function loadStatus() {
    showView("loading");

    try {
        const accessRequest = await postJson(STATUS_ENDPOINT, { token });
        showStatus(accessRequest);
    } catch (error) {
        if (error.status === 400 || error.status === 404) {
            forgetToken();
            showView("invalid");
            return;
        }

        document.querySelector("[data-error-message]").textContent = error.message;
        showView("error");
    }
}

function showStatus(accessRequest) {
    switch (accessRequest?.status) {
        case "Pending":
            setText("[data-requested-at]", formatDate(accessRequest.requestedAt));
            showView("pending");
            break;

        case "Rejected":
            setText("[data-decided-at]", formatDate(accessRequest.decidedAt));
            showView("rejected");
            break;

        case "Approved":
            showView("approved");
            break;

        default:
            setText("[data-error-message]", "A situação do pedido não foi reconhecida.");
            showView("error");
    }
}

async function completeAccessRequest(event) {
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
        await postJson(COMPLETE_ENDPOINT, { token, password });

        forgetToken();
        form.reset();
        showView("completed");
        document.querySelector('[data-view="completed"]').focus();
    } catch (error) {
        setBusy(form, false);
        handleCompleteError(error);
    }
}

function handleCompleteError(error) {
    if (error.status === 404) {
        forgetToken();
        showView("invalid");
        return;
    }

    if (error.status === 409) {
        forgetToken();
        showFormError(form, "Esta conta já foi criada.");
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

function setText(selector, text) {
    document.querySelector(selector).textContent = text;
}

function formatDate(value) {
    return value ? DATE_FORMAT.format(new Date(value)) : "—";
}

function readStoredToken() {
    try {
        const stored = sessionStorage.getItem(TOKEN_STORAGE_KEY);
        return stored && TOKEN_PATTERN.test(stored) ? stored : null;
    } catch {
        return null;
    }
}

function storeToken(value) {
    try {
        sessionStorage.setItem(TOKEN_STORAGE_KEY, value);
    } catch {
        // Without storage, reloading the page asks for the link again.
    }
}

function forgetToken() {
    try {
        sessionStorage.removeItem(TOKEN_STORAGE_KEY);
    } catch {
        // Nothing stored to remove.
    }
}
