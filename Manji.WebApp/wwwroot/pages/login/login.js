import { mountArtPanel } from "/js/art-panel.js";
import { postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError, showFormError } from "/js/forms.js";
import { getAuthenticatedUser } from "/js/session.js";

const SIGN_IN_ENDPOINT = "/identity/login";
const ACCOUNT_PAGE = "/account";

mountArtPanel(document.querySelector("[data-art-panel]"));

const form = document.querySelector("[data-login-form]");

form.addEventListener("submit", signIn);
redirectWhenSignedIn();

async function redirectWhenSignedIn() {
    try {
        if (await getAuthenticatedUser())
            location.replace(ACCOUNT_PAGE);
    } catch {
        // Without the check, the form stays available.
    }
}

async function signIn(event) {
    event.preventDefault();
    clearErrors(form);

    const email = field(form, "email");
    const password = field(form, "password");

    email.value = email.value.trim();

    if (!validate(email, password)) {
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        await postJson(SIGN_IN_ENDPOINT, { email: email.value, password: password.value });
        location.assign(ACCOUNT_PAGE);
    } catch (error) {
        setBusy(form, false);
        password.value = "";

        if (error.status === 401) {
            showFormError(form, "E-mail ou senha inválidos. Depois de 5 tentativas erradas, a conta fica bloqueada por 15 minutos.");
            password.focus();
            return;
        }

        showApiError(form, error);
        focusFirstInvalid(form);
    }
}

function validate(email, password) {
    const emailMessage = emailError(email);
    const passwordMessage = password.value ? null : "Informe sua senha.";

    if (emailMessage)
        showFieldError(form, "email", emailMessage);

    if (passwordMessage)
        showFieldError(form, "password", passwordMessage);

    return !emailMessage && !passwordMessage;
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
