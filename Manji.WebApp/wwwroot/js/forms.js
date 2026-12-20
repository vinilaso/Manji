/**
 * Form helpers. Markup: each field error is an element with data-error-for="<field name>" and an id;
 * the general form error is an element with data-form-error; the submit button may have data-busy-label.
 */

export function field(form, name) {
    return form.elements.namedItem(name);
}

export function clearErrors(form) {
    for (const error of form.querySelectorAll("[data-error-for], [data-form-error]")) {
        error.textContent = "";
        error.hidden = true;
    }

    for (const input of form.querySelectorAll("[aria-invalid]"))
        input.removeAttribute("aria-invalid");
}

export function showFieldError(form, name, message) {
    const input = field(form, name);
    const error = form.querySelector(`[data-error-for="${name}"]`);

    if (!input || !error)
        return false;

    input.setAttribute("aria-invalid", "true");
    input.setAttribute("aria-describedby", error.id);
    error.textContent = message;
    error.hidden = false;

    return true;
}

export function showFormError(form, message) {
    const error = form.querySelector("[data-form-error]");

    if (!error)
        return;

    error.textContent = message;
    error.hidden = false;
}

/**
 * Shows the validation errors of an ApiError next to their fields, or the general message when no field matches.
 */
export function showApiError(form, error) {
    let shownOnField = false;

    for (const [key, messages] of Object.entries(error.fieldErrors ?? {})) {
        const name = key.charAt(0).toLowerCase() + key.slice(1);

        if (showFieldError(form, name, [messages].flat()[0]))
            shownOnField = true;
    }

    if (!shownOnField)
        showFormError(form, error.message);
}

export function focusFirstInvalid(form) {
    form.querySelector('[aria-invalid="true"]')?.focus();
}

export function setBusy(form, busy) {
    for (const element of form.elements)
        element.disabled = busy;

    form.setAttribute("aria-busy", String(busy));

    const button = form.querySelector('button[type="submit"]');

    if (!button)
        return;

    button.dataset.idleLabel ??= button.textContent;
    button.textContent = busy ? (button.dataset.busyLabel ?? button.dataset.idleLabel) : button.dataset.idleLabel;
}
