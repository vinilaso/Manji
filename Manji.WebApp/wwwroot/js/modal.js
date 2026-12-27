/**
 * Shows a form in a modal <dialog>.
 * Markup: <dialog> with the content inside one wrapper element and a [data-modal-close] button.
 * Esc, the close button and a click outside the box close the modal, except while isBusy() is true.
 * onClose runs every time it closes, so the page can reset the form.
 */
export function setupModal(dialog, { onClose = () => { }, isBusy = () => false } = {}) {
    let pressedOutside = false;

    dialog.addEventListener("pointerdown", event => {
        pressedOutside = event.target === dialog;
    });

    dialog.addEventListener("click", event => {
        if (event.target === dialog && pressedOutside && !isBusy())
            dialog.close();

        pressedOutside = false;
    });

    dialog.addEventListener("cancel", event => {
        if (isBusy())
            event.preventDefault();
    });

    for (const button of dialog.querySelectorAll("[data-modal-close]"))
        button.addEventListener("click", () => {
            if (!isBusy())
                dialog.close();
        });

    dialog.addEventListener("close", () => {
        document.documentElement.classList.remove("overflow-hidden");
        onClose();
    });

    return {
        open() {
            if (dialog.open)
                return;

            dialog.showModal();
            document.documentElement.classList.add("overflow-hidden");
        },

        close() {
            if (dialog.open)
                dialog.close();
        },

        get isOpen() {
            return dialog.open;
        },
    };
}

/**
 * Busy check for setupModal: the form is saving.
 */
export function formIsBusy(form) {
    return () => form.getAttribute("aria-busy") === "true";
}
