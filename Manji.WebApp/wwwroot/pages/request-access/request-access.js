import { mountArtPanel } from "/js/art-panel.js";
import { postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";

const REQUEST_ACCESS_ENDPOINT = "/identity/access-request";

mountArtPanel(document.querySelector("[data-art-panel]"));

const form = document.querySelector("[data-request-access-form]");
const formView = document.querySelector('[data-view="form"]');
const sentView = document.querySelector('[data-view="sent"]');

form.addEventListener("submit", async event => {
    event.preventDefault();
    clearErrors(form);

    const email = field(form, "email");
    const name = field(form, "name");

    email.value = email.value.trim();
    name.value = name.value.trim();

    if (!validate(email, name)) {
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        await postJson(REQUEST_ACCESS_ENDPOINT, { email: email.value, name: name.value });
        showSent();
    } catch (error) {
        setBusy(form, false);
        showApiError(form, error);
        focusFirstInvalid(form);
    }
});

function validate(email, name) {
    const emailMessage = emailError(email);
    const nameMessage = nameError(name);

    if (emailMessage)
        showFieldError(form, "email", emailMessage);

    if (nameMessage)
        showFieldError(form, "name", nameMessage);

    return !emailMessage && !nameMessage;
}

function emailError(input) {
    if (input.validity.valueMissing)
        return "Informe seu e-mail.";

    if (input.validity.typeMismatch)
        return "Informe um e-mail válido.";

    if (input.validity.tooLong)
        return "O e-mail pode ter no máximo 256 caracteres.";

    return null;
}

function nameError(input) {
    if (input.validity.valueMissing)
        return "Informe seu nome.";

    if (input.validity.tooLong)
        return "O nome pode ter no máximo 255 caracteres.";

    return null;
}

function showSent() {
    formView.hidden = true;
    sentView.hidden = false;
    sentView.focus();
}
