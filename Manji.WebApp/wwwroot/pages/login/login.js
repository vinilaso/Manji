import { mountArtPanel } from "/js/art-panel.js";
import { postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError, showFormError } from "/js/forms.js";

const SIGN_IN_ENDPOINT = "/identity/login";
const SIGN_OUT_ENDPOINT = "/identity/logout";

mountArtPanel(document.querySelector("[data-art-panel]"));

const form = document.querySelector("[data-login-form]");
const formView = document.querySelector('[data-view="form"]');
const signedInView = document.querySelector('[data-view="signed-in"]');
const signOutButton = document.querySelector("[data-sign-out]");
const signOutError = document.querySelector("[data-sign-out-error]");

form.addEventListener("submit", signIn);
signOutButton.addEventListener("click", signOut);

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

        setBusy(form, false);
        form.reset();
        showSignedIn();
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

async function signOut() {
    signOutError.hidden = true;
    setButtonBusy(signOutButton, true);

    try {
        await postJson(SIGN_OUT_ENDPOINT, {});
        showForm();
    } catch (error) {
        if (error.status === 401) {
            showForm();
            return;
        }

        signOutError.textContent = error.message;
        signOutError.hidden = false;
    } finally {
        setButtonBusy(signOutButton, false);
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

function showSignedIn() {
    formView.hidden = true;
    signedInView.hidden = false;
    signedInView.focus();
}

function showForm() {
    signedInView.hidden = true;
    formView.hidden = false;
    field(form, "email").focus();
}

function setButtonBusy(button, busy) {
    button.dataset.idleLabel ??= button.textContent;
    button.disabled = busy;
    button.textContent = busy ? button.dataset.busyLabel : button.dataset.idleLabel;
}
