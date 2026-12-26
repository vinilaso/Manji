import { mountArtPanel } from "/js/art-panel.js";
import { postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";

const REQUEST_ENDPOINT = "/identity/reset-password/request";
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
const EMAIL_MAX_LENGTH = 256;

mountArtPanel(document.querySelector("[data-art-panel]"));

const views = document.querySelectorAll("[data-view]");
const form = document.querySelector("[data-forgot-form]");

form.addEventListener("submit", requestReset);

async function requestReset(event) {
    event.preventDefault();
    clearErrors(form);

    const email = field(form, "email").value.trim();
    const problem = emailError(email);

    if (problem) {
        showFieldError(form, "email", problem);
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        await postJson(REQUEST_ENDPOINT, { email });

        document.querySelector("[data-sent-email]").textContent = email;
        showView("sent");
        document.querySelector('[data-view="sent"]').focus();
    } catch (error) {
        showApiError(form, error);
        focusFirstInvalid(form);
    } finally {
        setBusy(form, false);
    }
}

function emailError(email) {
    if (!email)
        return "Informe seu e-mail.";

    if (email.length > EMAIL_MAX_LENGTH)
        return `O e-mail pode ter no máximo ${EMAIL_MAX_LENGTH} caracteres.`;

    if (!EMAIL_PATTERN.test(email))
        return "Informe um e-mail válido.";

    return null;
}

function showView(name) {
    for (const view of views)
        view.hidden = view.dataset.view !== name;
}
