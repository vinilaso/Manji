import { getJson, postJson } from "/js/api.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError } from "/js/forms.js";
import { createFilePreview, uploadFile, validateFile } from "/js/memory-upload.js";
import { formIsBusy, setupModal } from "/js/modal.js";

const COLLECTIONS_ENDPOINT = "/gallery/collections";
const COLLECTION_PAGE = "/collection";
const MAX_COLLECTIONS = 100;
const MAX_CAPTION_LENGTH = 1000;
const UNGROUPED_LABEL = "Sem grupo";

const elements = {
    dialog: document.querySelector("[data-daily-memory-dialog]"),
    form: document.querySelector("[data-daily-memory-form]"),
    trackCover: document.querySelector("[data-memory-track-cover]"),
    trackTitle: document.querySelector("[data-memory-track-title]"),
    trackArtist: document.querySelector("[data-memory-track-artist]"),
    fileInput: document.querySelector("[data-daily-memory-form] [data-file-input]"),
    collection: document.querySelector("[data-memory-collection]"),
    noCollections: document.querySelector("[data-no-collections]"),
    caption: document.querySelector("[data-daily-memory-form] [data-caption]"),
    captionCount: document.querySelector("[data-daily-memory-form] [data-caption-count]"),
    uploadProgress: document.querySelector("[data-daily-memory-form] [data-upload-progress]"),
    uploadBar: document.querySelector("[data-daily-memory-form] [data-upload-bar]"),
    uploadPercent: document.querySelector("[data-daily-memory-form] [data-upload-percent]"),
    status: document.querySelector("[data-daily-memory-form] [data-memory-status]"),
    created: document.querySelector("[data-memory-created]"),
    createdText: document.querySelector("[data-memory-created-text]"),
    createdLink: document.querySelector("[data-memory-created-link]"),
};

const preview = createFilePreview({
    image: elements.form.querySelector("[data-file-preview-image]"),
    video: elements.form.querySelector("[data-file-preview-video]"),
    placeholder: elements.form.querySelector("[data-file-placeholder]"),
    placeholderTitle: elements.form.querySelector("[data-file-placeholder-title]"),
    fileName: elements.form.querySelector("[data-file-name]"),
});

const modal = setupModal(elements.dialog, {
    onClose: reset,
    isBusy: formIsBusy(elements.form),
});

let track = null;
let uploadedFile = null;

elements.fileInput.addEventListener("change", onFileChanged);
elements.caption.addEventListener("input", renderCaptionCount);
elements.form.addEventListener("submit", save);

/**
 * Opens the form to create a memory with the daily track, in a collection the user picks.
 */
export async function openDailyMemory(dailyTrack) {
    track = dailyTrack;
    reset();
    renderTrack();

    modal.open();
    elements.fileInput.focus();

    await loadCollections();
}

function renderTrack() {
    elements.trackTitle.textContent = track.title;
    elements.trackArtist.textContent = [track.artist?.name, track.album?.title].filter(Boolean).join(" · ");

    const cover = track.album?.pictureUrl ?? track.artist?.pictureUrl;

    if (cover?.startsWith("https://")) {
        elements.trackCover.src = cover;
        elements.trackCover.classList.remove("invisible");
    } else {
        elements.trackCover.removeAttribute("src");
        elements.trackCover.classList.add("invisible");
    }
}

async function loadCollections() {
    const select = elements.collection;
    select.replaceChildren(new Option("Carregando coleções…", ""));
    select.disabled = true;

    try {
        const page = await getJson(`${COLLECTIONS_ENDPOINT}?pageSize=${MAX_COLLECTIONS}`);
        fillCollections(page.items);
    } catch (error) {
        select.replaceChildren(new Option("Não foi possível carregar as coleções", ""));
        showFieldError(elements.form, "collectionId", error.message);
    }
}

/**
 * Collections grouped by group name, most recent first inside each group.
 */
function fillCollections(collections) {
    const select = elements.collection;
    const byGroup = new Map();

    for (const collection of collections) {
        const groupName = collection.groupName ?? UNGROUPED_LABEL;

        if (!byGroup.has(groupName))
            byGroup.set(groupName, []);

        byGroup.get(groupName).push(collection);
    }

    const groupNames = [...byGroup.keys()].sort((first, second) =>
        first === UNGROUPED_LABEL ? 1 : second === UNGROUPED_LABEL ? -1 : first.localeCompare(second, "pt-BR"));

    const options = [new Option("Escolha uma coleção", "")];

    for (const groupName of groupNames) {
        const optionGroup = document.createElement("optgroup");
        optionGroup.label = groupName;
        optionGroup.append(...byGroup.get(groupName).map(collection => new Option(collection.name, collection.id)));
        options.push(optionGroup);
    }

    select.replaceChildren(...options);
    select.disabled = collections.length === 0;
    elements.noCollections.hidden = collections.length > 0;
}

function onFileChanged() {
    clearErrors(elements.form);
    uploadedFile = null;

    const file = elements.fileInput.files[0];

    if (!file) {
        preview.clear();
        return;
    }

    preview.show(file);

    const problem = validateFile(file);

    if (problem)
        showFieldError(elements.form, "fileId", problem);
}

async function save(event) {
    event.preventDefault();

    const form = elements.form;
    clearErrors(form);
    elements.status.textContent = "";

    const file = elements.fileInput.files[0];
    const collectionId = elements.collection.value;
    const caption = elements.caption.value.trim();

    const fileProblem = file ? validateFile(file) : "Escolha uma foto ou um vídeo.";

    if (fileProblem)
        showFieldError(form, "fileId", fileProblem);

    if (!collectionId)
        showFieldError(form, "collectionId", "Escolha a coleção da memória.");

    if (fileProblem || !collectionId) {
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        if (uploadedFile?.source !== file) {
            showProgress(0);
            const stored = await uploadFile(file, showProgress);
            uploadedFile = { source: file, id: stored.id };
        }

        elements.uploadProgress.hidden = true;
        elements.status.textContent = "Salvando a memória…";

        const memory = await postJson(`${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collectionId)}/memories`, {
            fileId: uploadedFile.id,
            caption: caption || null,
            trackId: track.id,
        });

        setBusy(form, false);
        showCreated(collectionId, memory);
    } catch (error) {
        setBusy(form, false);
        elements.uploadProgress.hidden = true;
        elements.status.textContent = "";

        if (error.status === 413)
            showFieldError(form, "fileId", "O arquivo passou do tamanho máximo aceito pelo Manji.");
        else if (error.problem?.type === "Collection.NotFound" || error.problem?.type === "Collection.EditNotAllowed")
            showFieldError(form, "collectionId", error.message);
        else
            showApiError(form, error);

        focusFirstInvalid(form);
    }
}

function showCreated(collectionId, memory) {
    const option = elements.collection.selectedOptions[0];

    elements.form.hidden = true;
    elements.createdText.textContent = `“${track.title}” agora acompanha a nova memória em ${option?.textContent ?? "sua coleção"}.`;
    elements.createdLink.href = `${COLLECTION_PAGE}?id=${encodeURIComponent(collectionId)}&memory=${encodeURIComponent(memory.id)}`;
    elements.created.hidden = false;
    elements.created.focus();
}

function showProgress(fraction) {
    elements.uploadProgress.hidden = false;
    elements.uploadBar.value = fraction;
    elements.uploadPercent.textContent = `${Math.round(fraction * 100)}%`;
    elements.status.textContent = fraction < 1 ? "Enviando o arquivo…" : "Processando o arquivo…";
}

function renderCaptionCount() {
    elements.captionCount.textContent = `${elements.caption.value.length}/${MAX_CAPTION_LENGTH}`;
}

function reset() {
    elements.form.reset();
    clearErrors(elements.form);
    setBusy(elements.form, false);
    preview.clear();
    uploadedFile = null;
    elements.uploadProgress.hidden = true;
    elements.status.textContent = "";
    elements.form.hidden = false;
    elements.created.hidden = true;
    renderCaptionCount();
}
