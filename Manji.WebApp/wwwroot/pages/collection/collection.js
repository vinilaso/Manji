import { getJson, postForm, postJson, putJson } from "/js/api.js";
import { mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { searchTracks } from "/js/deezer.js";
import { clearErrors, field, focusFirstInvalid, setBusy, showApiError, showFieldError, showFormError } from "/js/forms.js";
import { fillGroupSelect, getMyGroups } from "/js/groups.js";
import { MemoryPlayer } from "/js/memory-player.js";
import { formIsBusy, setupModal } from "/js/modal.js";
import { getAuthenticatedUser } from "/js/session.js";

const LOGIN_PAGE = "/login";
const GALLERY_PAGE = "/gallery";
const COLLECTIONS_ENDPOINT = "/gallery/collections";
const FILES_ENDPOINT = "/files";

const SEARCH_DELAY_MS = 350;
const MIN_QUERY_LENGTH = 2;
const SEARCH_LIMIT = 10;
const SAMPLE_VOLUME = 0.6;
const MAX_CAPTION_LENGTH = 1000;
const MEGABYTE = 1024 * 1024;
const SWIPE_MIN_DISTANCE = 50;

const FILE_RULES = {
    Photo: { maxBytes: 20 * MEGABYTE, types: ["image/jpeg", "image/png", "image/webp", "image/heic", "image/heif"], extensions: ["jpg", "jpeg", "png", "webp", "heic", "heif"] },
    Video: { maxBytes: 95 * MEGABYTE, types: ["video/mp4", "video/quicktime", "video/webm"], extensions: ["mp4", "m4v", "mov", "webm"] },
};

const DATE_FORMAT = new Intl.DateTimeFormat("pt-BR", { day: "numeric", month: "long", year: "numeric", timeZone: "America/Sao_Paulo" });

const OUTLINE_BUTTON_CLASSES = "inline-flex min-h-11 shrink-0 cursor-pointer items-center gap-2.5 rounded-full border border-[#5C5146] bg-transparent px-4 text-sm text-ivory transition-colors hover:border-ivory focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-not-allowed disabled:opacity-50 disabled:hover:border-[#5C5146]";
const TILE_CLASSES = "group relative block aspect-square w-full cursor-pointer overflow-hidden rounded-[14px] sm:rounded-[20px] border border-umber bg-relic p-0 text-left transition-colors hover:border-[#5C5146] focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome";
const BADGE_CLASSES = "absolute flex items-center gap-1.5 rounded-full bg-ink/85 px-2 py-0.5 font-mono text-[10px] tracking-[0.06em] text-ivory sm:px-2.5 sm:py-1 sm:text-[11px] sm:tracking-[0.08em]";

const collectionId = new URLSearchParams(location.search).get("id");

const elements = {
    loadError: document.querySelector("[data-load-error]"),
    loadErrorTitle: document.querySelector("[data-load-error-title]"),
    loadErrorMessage: document.querySelector("[data-load-error-message]"),
    retry: document.querySelector("[data-retry]"),
    name: document.querySelector("[data-collection-name]"),
    description: document.querySelector("[data-collection-description]"),
    meta: document.querySelector("[data-collection-meta]"),
    toggleEdit: document.querySelector("[data-toggle-edit]"),
    editForm: document.querySelector("[data-edit-form]"),
    editDialog: document.querySelector("[data-edit-collection-dialog]"),
    cancelEdit: document.querySelector("[data-cancel-edit]"),
    toggleMemory: document.querySelector("[data-toggle-memory]"),
    memoryForm: document.querySelector("[data-memory-form]"),
    memoryDialog: document.querySelector("[data-add-memory-dialog]"),
    cancelMemory: document.querySelector("[data-cancel-memory]"),
    memoryStatus: document.querySelector("[data-memory-status]"),
    fileInput: document.querySelector("[data-file-input]"),
    filePlaceholder: document.querySelector("[data-file-placeholder]"),
    filePreviewImage: document.querySelector("[data-file-preview-image]"),
    filePreviewVideo: document.querySelector("[data-file-preview-video]"),
    fileName: document.querySelector("[data-file-name]"),
    uploadProgress: document.querySelector("[data-upload-progress]"),
    uploadBar: document.querySelector("[data-upload-bar]"),
    uploadPercent: document.querySelector("[data-upload-percent]"),
    caption: document.querySelector("[data-caption]"),
    captionCount: document.querySelector("[data-caption-count]"),
    trackId: document.querySelector("[data-track-id]"),
    trackSearchArea: document.querySelector("[data-track-search-area]"),
    trackSearch: document.querySelector("[data-track-search]"),
    trackStatus: document.querySelector("[data-track-status]"),
    trackResults: document.querySelector("[data-track-results]"),
    selectedTrack: document.querySelector("[data-selected-track]"),
    selectedCover: document.querySelector("[data-selected-cover]"),
    selectedTitle: document.querySelector("[data-selected-title]"),
    selectedArtist: document.querySelector("[data-selected-artist]"),
    removeTrack: document.querySelector("[data-remove-track]"),
    memories: document.querySelector("[data-memories]"),
    memoriesEmpty: document.querySelector("[data-memories-empty]"),
    memoriesCount: document.querySelector("[data-memories-count]"),
    viewer: document.querySelector("[data-viewer]"),
    viewerCounter: document.querySelector("[data-viewer-counter]"),
    viewerClose: document.querySelector("[data-viewer-close]"),
    viewerPrevious: document.querySelector("[data-viewer-previous]"),
    viewerNext: document.querySelector("[data-viewer-next]"),
    viewerMedia: document.querySelector("[data-viewer-media]"),
    viewerCaption: document.querySelector("[data-viewer-caption]"),
    viewerTrack: document.querySelector("[data-viewer-track]"),
    viewerCover: document.querySelector("[data-viewer-cover]"),
    viewerTitle: document.querySelector("[data-viewer-title]"),
    viewerArtist: document.querySelector("[data-viewer-artist]"),
    viewerTrackStatus: document.querySelector("[data-viewer-track-status]"),
    viewerPlay: document.querySelector("[data-viewer-play]"),
    viewerEdit: document.querySelector("[data-viewer-edit]"),
    editGroup: document.querySelector("[data-edit-group]"),
    memoryFormTitle: document.querySelector("[data-memory-form-title]"),
    memorySubmit: document.querySelector("[data-memory-submit]"),
    fileSection: document.querySelector("[data-file-section]"),
    editPreview: document.querySelector("[data-edit-preview]"),
    editMedia: document.querySelector("[data-edit-media]"),
};

const player = new MemoryPlayer({
    onBlocked: () => { elements.viewerPlay.hidden = false; },
    onUnavailable: () => showViewerTrackStatus("PRÉVIA INDISPONÍVEL"),
});

let collection = null;
let memories = [];
let viewerIndex = -1;
let currentUserId = null;
let editingMemory = null;
let selectedTrack = null;
let uploadedFile = null;
let filePreviewUrl = null;
let searchTimer = null;
let searchSequence = 0;
let sample = null;
let touchStart = null;

mountAppHeader(document.querySelector("[data-app-header]"), { current: "gallery" });

elements.retry.addEventListener("click", initialize);
const editModal = setupModal(elements.editDialog, {
    onClose: resetEditForm,
    isBusy: formIsBusy(elements.editForm),
});

const memoryModal = setupModal(elements.memoryDialog, {
    onClose: () => {
        stopSample();
        resetMemoryForm();
        elements.toggleMemory.setAttribute("aria-expanded", "false");
    },
    isBusy: formIsBusy(elements.memoryForm),
});

elements.toggleEdit.addEventListener("click", openEditForm);
elements.cancelEdit.addEventListener("click", () => editModal.close());
elements.editForm.addEventListener("submit", updateCollection);
elements.toggleMemory.addEventListener("click", openMemoryForm);
elements.viewerEdit.addEventListener("click", () => startEditing(memories[viewerIndex]));
elements.cancelMemory.addEventListener("click", () => memoryModal.close());
elements.memoryForm.addEventListener("submit", saveMemory);
elements.fileInput.addEventListener("change", onFileChanged);
elements.caption.addEventListener("input", renderCaptionCount);
elements.trackSearch.addEventListener("input", onTrackSearchInput);
elements.trackSearch.addEventListener("keydown", event => {
    if (event.key === "Enter") {
        event.preventDefault();
        clearTimeout(searchTimer);
        runTrackSearch(elements.trackSearch.value.trim());
    }
});
elements.removeTrack.addEventListener("click", () => selectTrack(null));
elements.viewerClose.addEventListener("click", () => elements.viewer.close());
elements.viewerPrevious.addEventListener("click", () => showMemoryAt(viewerIndex - 1));
elements.viewerNext.addEventListener("click", () => showMemoryAt(viewerIndex + 1));
elements.viewerPlay.addEventListener("click", resumeMusic);
elements.viewer.addEventListener("close", onViewerClosed);
elements.viewer.addEventListener("keydown", onViewerKeyDown);
elements.viewerMedia.addEventListener("touchstart", onViewerTouchStart, { passive: true });
elements.viewerMedia.addEventListener("touchend", onViewerTouchEnd, { passive: true });

initialize();

async function initialize() {
    elements.loadError.hidden = true;

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        if (!collectionId) {
            showLoadError("Coleção não informada.", "Abra uma coleção a partir da galeria.", false);
            return;
        }

        collection = await getJson(`${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collectionId)}`);
        memories = sortNewestFirst(collection.memories ?? []);

        currentUserId = user.id;
        renderAppHeader(user);
        renderCollection();
        renderMemories();
        renderCaptionCount();
        openMemoryFromUrl();
    } catch (error) {
        if (error.status === 404 || error.status === 400)
            showLoadError("Coleção não encontrada.", "Ela pode ter sido removida, ou o endereço está incompleto.", false);
        else
            showLoadError("Não foi possível carregar a coleção.", error.message, true);
    }
}

function showLoadError(title, message, canRetry) {
    elements.loadErrorTitle.textContent = title;
    elements.loadErrorMessage.textContent = message;
    elements.retry.hidden = !canRetry;

    if (!canRetry && !elements.loadError.querySelector("[data-back-to-gallery]")) {
        const link = document.createElement("a");
        link.href = GALLERY_PAGE;
        link.dataset.backToGallery = "";
        link.className = "inline-flex w-fit items-center justify-center rounded-sm bg-ivory px-6 py-3 font-mono text-xs tracking-[0.18em] text-ink no-underline transition-colors hover:bg-linen";
        link.textContent = "VOLTAR PARA A GALERIA";
        elements.loadError.append(link);
    }

    document.querySelector("[data-page]").hidden = true;
    document.body.removeAttribute("aria-busy");
    elements.loadError.hidden = false;
}

/* Collection */

function renderCollection() {
    document.title = `${collection.name} · Manji`;
    elements.name.textContent = collection.name;
    elements.description.textContent = collection.description ?? "";
    elements.description.hidden = !collection.description;

    const parts = [
        collection.group ? `GRUPO ${collection.group.name.toUpperCase()}` : "SEM GRUPO",
        DATE_FORMAT.format(new Date(collection.createdAt)).toUpperCase(),
    ];

    if (collection.createdBy?.name)
        parts.push(`POR ${collection.createdBy.name.toUpperCase()}`);

    elements.meta.textContent = parts.join(" · ");
}

async function openEditForm() {
    const form = elements.editForm;
    clearErrors(form);

    field(form, "name").value = collection.name;
    field(form, "description").value = collection.description ?? "";

    elements.toggleEdit.setAttribute("aria-expanded", "true");
    editModal.open();
    field(form, "name").focus();

    await fillEditGroups();
}

function resetEditForm() {
    clearErrors(elements.editForm);
    setBusy(elements.editForm, false);
    elements.toggleEdit.setAttribute("aria-expanded", "false");
}

async function fillEditGroups() {
    let groups = [];

    try {
        groups = await getMyGroups();
    } catch {
        // Without the list, the collection stays in its current group.
    }

    const current = collection.group;
    const options = current && !groups.some(group => group.id === current.id) ? [current, ...groups] : groups;

    fillGroupSelect(elements.editGroup, options, {
        emptyLabel: current ? null : "Sem grupo",
        selected: current?.id ?? "",
    });
}

async function updateCollection(event) {
    event.preventDefault();

    const form = elements.editForm;
    clearErrors(form);

    const name = field(form, "name").value.trim();
    const description = field(form, "description").value.trim();
    const groupId = field(form, "groupId").value;

    if (!name) {
        showFieldError(form, "name", "Informe o nome da coleção.");
        focusFirstInvalid(form);
        return;
    }

    setBusy(form, true);

    try {
        const updated = await putJson(`${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collectionId)}`, { name, description: description || null });
        collection = { ...collection, name: updated.name, description: updated.description };
        renderCollection();
    } catch (error) {
        setBusy(form, false);

        if (error.status === 409)
            showFieldError(form, "name", error.message);
        else
            showApiError(form, error);

        focusFirstInvalid(form);
        return;
    }

    if (groupId && groupId !== collection.group?.id) {
        try {
            const moved = await putJson(`${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collectionId)}/group`, { groupId });
            collection = { ...collection, group: moved.group };
            renderCollection();
        } catch (error) {
            setBusy(form, false);
            showFieldError(form, "groupId", error.message);
            focusFirstInvalid(form);
            return;
        }
    }

    setBusy(form, false);
    editModal.close();
}

/* Memories grid */

function renderMemories() {
    elements.memories.replaceChildren(...memories.map(createMemoryTile));
    elements.memoriesEmpty.hidden = memories.length > 0;
    elements.memoriesCount.textContent = memories.length === 1 ? "1 MEMÓRIA" : `${memories.length} MEMÓRIAS`;
}

function createMemoryTile(memory, index) {
    const item = document.createElement("li");
    const button = document.createElement("button");
    button.type = "button";
    button.className = TILE_CLASSES;
    button.setAttribute("aria-label", `Abrir ${describeMemory(memory)}`);
    button.addEventListener("click", () => openViewer(index));

    if (memory.file.kind === "Video") {
        const video = document.createElement("video");
        video.src = `${memory.file.url}#t=0.1`;
        video.muted = true;
        video.preload = "metadata";
        video.playsInline = true;
        video.className = "pointer-events-none h-full w-full object-cover";
        video.setAttribute("aria-hidden", "true");
        button.append(video, createBadge("top-2 right-2 sm:top-3 sm:right-3", "VÍDEO"));
    } else {
        const image = document.createElement("img");
        image.src = memory.file.url;
        image.alt = "";
        image.loading = "lazy";
        image.decoding = "async";
        image.className = "h-full w-full object-cover transition-transform duration-500 group-hover:scale-[1.03]";
        button.append(image);
    }

    if (memory.track)
        button.append(createBadge("bottom-2 left-2 max-w-[calc(100%-16px)] sm:bottom-3 sm:left-3 sm:max-w-[calc(100%-24px)]", `♪ ${memory.track.title}`));

    item.append(button);
    return item;
}

function createBadge(position, text) {
    const badge = document.createElement("span");
    badge.className = `${BADGE_CLASSES} ${position}`;
    badge.setAttribute("aria-hidden", "true");

    const label = document.createElement("span");
    label.className = "truncate";
    label.textContent = text;
    badge.append(label);

    return badge;
}

function describeMemory(memory) {
    let description = memory.file.kind === "Video" ? "Vídeo" : "Foto";

    if (memory.caption)
        description += `: ${memory.caption}`;

    if (memory.track)
        description += `, com a música ${memory.track.title}, de ${memory.track.artist.name}`;

    return description;
}

function sortNewestFirst(list) {
    return [...list].sort((first, second) => new Date(second.createdAt) - new Date(first.createdAt));
}

/* Viewer */

function openViewer(index) {
    if (!elements.viewer.open)
        elements.viewer.showModal();

    showMemoryAt(index);
}

function openMemoryFromUrl() {
    const memoryId = new URLSearchParams(location.search).get("memory");
    const index = memories.findIndex(memory => memory.id === memoryId);

    if (index >= 0)
        openViewer(index);
}

function showMemoryAt(index) {
    if (index < 0 || index >= memories.length)
        return;

    viewerIndex = index;
    const memory = memories[index];

    stopViewerMedia();

    const media = createViewerMedia(memory);
    elements.viewerMedia.replaceChildren(media);

    elements.viewerCounter.textContent = `${index + 1} / ${memories.length}`;
    elements.viewerEdit.hidden = !canEdit(memory);
    elements.viewerPrevious.disabled = index === 0;
    elements.viewerNext.disabled = index === memories.length - 1;
    elements.viewerCaption.textContent = memory.caption ?? "";
    elements.viewer.setAttribute("aria-label", describeMemory(memory));

    renderViewerTrack(memory.track);
    setMemoryInUrl(memory.id);

    if (media instanceof HTMLVideoElement)
        media.play().catch(() => { });

    player.start(memory, media);
}

function createViewerMedia(memory) {
    if (memory.file.kind === "Video") {
        const video = document.createElement("video");
        video.src = memory.file.url;
        video.controls = true;
        video.playsInline = true;
        video.preload = "auto";
        video.volume = 1;
        video.className = "max-h-full max-w-full rounded-[12px] bg-black";
        return video;
    }

    const image = document.createElement("img");
    image.src = memory.file.url;
    image.alt = memory.caption ?? "";
    image.decoding = "async";
    image.className = "max-h-full max-w-full rounded-[12px] object-contain";
    return image;
}

function renderViewerTrack(track) {
    elements.viewerPlay.hidden = true;
    elements.viewerTrackStatus.hidden = true;
    elements.viewerTrack.hidden = !track;

    if (!track)
        return;

    elements.viewerTitle.textContent = track.title;
    elements.viewerArtist.textContent = track.artist.name;
    setImage(elements.viewerCover, track.album?.pictureUrl ?? track.artist.pictureUrl);
}

function showViewerTrackStatus(text) {
    elements.viewerTrackStatus.textContent = text;
    elements.viewerTrackStatus.hidden = false;
    elements.viewerPlay.hidden = true;
}

async function resumeMusic() {
    const video = elements.viewerMedia.querySelector("video");
    video?.play().catch(() => { });

    if (await player.resume())
        elements.viewerPlay.hidden = true;
}

function stopViewerMedia() {
    player.stop();

    const video = elements.viewerMedia.querySelector("video");

    if (video) {
        video.pause();
        video.removeAttribute("src");
        video.load();
    }

    elements.viewerMedia.replaceChildren();
}

function onViewerClosed() {
    stopViewerMedia();
    viewerIndex = -1;
    setMemoryInUrl(null);
}

function onViewerKeyDown(event) {
    if (event.target instanceof HTMLVideoElement)
        return;

    if (event.key === "ArrowLeft") {
        event.preventDefault();
        showMemoryAt(viewerIndex - 1);
    } else if (event.key === "ArrowRight") {
        event.preventDefault();
        showMemoryAt(viewerIndex + 1);
    }
}

/* Swipe left or right on the photo or video to change memory. */
function onViewerTouchStart(event) {
    const touch = event.changedTouches[0];
    touchStart = touch ? { x: touch.clientX, y: touch.clientY } : null;
}

function onViewerTouchEnd(event) {
    const touch = event.changedTouches[0];

    if (!touchStart || !touch)
        return;

    const deltaX = touch.clientX - touchStart.x;
    const deltaY = touch.clientY - touchStart.y;
    touchStart = null;

    if (Math.abs(deltaX) < SWIPE_MIN_DISTANCE || Math.abs(deltaX) < Math.abs(deltaY) * 1.5)
        return;

    showMemoryAt(viewerIndex + (deltaX < 0 ? 1 : -1));
}

function setMemoryInUrl(memoryId) {
    const params = new URLSearchParams(location.search);

    if (memoryId)
        params.set("memory", memoryId);
    else
        params.delete("memory");

    history.replaceState(null, "", `${location.pathname}?${params}`);
}

/* New memory form */

function openMemoryForm() {
    resetMemoryForm();
    elements.memoryStatus.textContent = "";
    elements.toggleMemory.setAttribute("aria-expanded", "true");
    memoryModal.open();
    elements.fileInput.focus();
}

function resetMemoryForm() {
    const form = elements.memoryForm;
    form.reset();
    clearErrors(form);
    clearFilePreview();
    selectTrack(null);
    uploadedFile = null;
    elements.trackSearch.value = "";
    elements.trackResults.replaceChildren();
    elements.trackResults.hidden = true;
    setTrackStatus("");
    renderCaptionCount();
    editingMemory = null;
    elements.editMedia.replaceChildren();
    setFormMode(null);
}

/* Editing a memory: the same form, without the file field. */

function canEdit(memory) {
    return currentUserId !== null && memory.createdById === currentUserId;
}

function startEditing(memory) {
    if (!memory || !canEdit(memory))
        return;

    if (elements.viewer.open)
        elements.viewer.close();

    resetMemoryForm();
    editingMemory = memory;
    setFormMode(memory);

    elements.editMedia.replaceChildren(createEditPreviewMedia(memory));
    elements.caption.value = memory.caption ?? "";
    renderCaptionCount();
    selectTrack(memory.track ? toSelectedTrack(memory.track) : null);

    memoryModal.open();
    elements.caption.focus();
}

function setFormMode(memory) {
    const editing = memory !== null;

    elements.memoryFormTitle.textContent = editing ? "EDITAR MEMÓRIA" : "NOVA MEMÓRIA";
    elements.fileSection.hidden = editing;
    elements.editPreview.hidden = !editing;

    const label = editing ? "Salvar alterações" : "Salvar memória";
    elements.memorySubmit.textContent = label;
    elements.memorySubmit.dataset.idleLabel = label;
}

function createEditPreviewMedia(memory) {
    if (memory.file.kind === "Video") {
        const video = document.createElement("video");
        video.src = `${memory.file.url}#t=0.1`;
        video.muted = true;
        video.preload = "metadata";
        video.playsInline = true;
        video.className = "absolute inset-0 h-full w-full object-contain";
        video.setAttribute("aria-hidden", "true");
        return video;
    }

    const image = document.createElement("img");
    image.src = memory.file.url;
    image.alt = memory.caption ?? "";
    image.className = "absolute inset-0 h-full w-full object-contain";
    return image;
}

/** Converts the track saved in the memory to the shape used by the track search. */
function toSelectedTrack(track) {
    return {
        manjiTrackId: track.id,
        externalId: track.externalId ?? null,
        title: track.title,
        artistName: track.artist.name,
        albumTitle: track.album?.title ?? null,
        coverUrl: track.album?.pictureUrl ?? track.artist.pictureUrl ?? null,
        previewUrl: null,
    };
}

async function updateMemory() {
    const form = elements.memoryForm;
    const memory = editingMemory;

    clearErrors(form);
    elements.memoryStatus.textContent = "";
    stopSample();
    setBusy(form, true);

    try {
        const updated = await putJson(
            `${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collectionId)}/memories/${encodeURIComponent(memory.id)}`,
            {
                caption: elements.caption.value.trim() || null,
                trackId: selectedTrack?.manjiTrackId ?? null,
                deezerTrackId: selectedTrack && !selectedTrack.manjiTrackId ? selectedTrack.externalId : null,
            });

        memories = sortNewestFirst(memories.map(item => item.id === updated.id ? updated : item));
        renderMemories();

        setBusy(form, false);
        memoryModal.close();
        openViewer(memories.findIndex(item => item.id === updated.id));
    } catch (error) {
        setBusy(form, false);

        if (error.status === 403)
            showFormError(form, "Só quem criou a memória pode editá-la.");
        else if (error.problem?.type === "Memory.NotFound")
            showFormError(form, "Esta memória não existe mais.");
        else
            showApiError(form, error);

        focusFirstInvalid(form);
    } finally {
        renderSelectedTrack();
    }
}

function onFileChanged() {
    const form = elements.memoryForm;
    clearErrors(form);
    elements.memoryStatus.textContent = "";
    clearFilePreview();

    const file = elements.fileInput.files[0];

    if (!file)
        return;

    elements.fileName.textContent = `${file.name} · ${formatSize(file.size)}`;

    const problem = validateFile(file);

    if (problem) {
        showFieldError(form, "fileId", problem);
        return;
    }

    showFilePreview(file);
}

function validateFile(file) {
    const kind = detectKind(file);

    if (!kind)
        return "Escolha uma foto (JPEG, PNG, WebP ou HEIC) ou um vídeo (MP4, MOV ou WebM).";

    const { maxBytes } = FILE_RULES[kind];

    if (file.size > maxBytes)
        return `${kind === "Video" ? "O vídeo" : "A foto"} pode ter no máximo ${formatSize(maxBytes)}.`;

    if (file.size === 0)
        return "O arquivo está vazio.";

    return null;
}

function detectKind(file) {
    const type = file.type.toLowerCase();
    const extension = file.name.split(".").pop()?.toLowerCase() ?? "";

    const typeUnknown = !type || type === "application/octet-stream";

    for (const [kind, rules] of Object.entries(FILE_RULES)) {
        if (rules.types.includes(type) || (typeUnknown && rules.extensions.includes(extension)))
            return kind;
    }

    return null;
}

function showFilePreview(file) {
    filePreviewUrl = URL.createObjectURL(file);
    const kind = detectKind(file);
    const target = kind === "Video" ? elements.filePreviewVideo : elements.filePreviewImage;

    target.addEventListener("error", () => {
        target.hidden = true;
        elements.filePlaceholder.hidden = false;
        elements.filePlaceholder.querySelector("span").textContent = "Prévia indisponível neste navegador";
    }, { once: true });

    target.src = filePreviewUrl;
    target.hidden = false;
    elements.filePlaceholder.hidden = true;

    if (target instanceof HTMLVideoElement)
        target.play().catch(() => { });
}

function clearFilePreview() {
    if (filePreviewUrl)
        URL.revokeObjectURL(filePreviewUrl);

    filePreviewUrl = null;

    for (const preview of [elements.filePreviewImage, elements.filePreviewVideo]) {
        preview.hidden = true;
        preview.removeAttribute("src");
    }

    elements.filePreviewVideo.load();
    elements.filePlaceholder.hidden = false;
    elements.filePlaceholder.querySelector("span").textContent = "Escolher arquivo";
    elements.fileName.textContent = "";
}

function renderCaptionCount() {
    elements.captionCount.textContent = `${elements.caption.value.length}/${MAX_CAPTION_LENGTH}`;
}

async function saveMemory(event) {
    event.preventDefault();

    if (editingMemory) {
        await updateMemory();
        return;
    }

    const form = elements.memoryForm;
    clearErrors(form);
    elements.memoryStatus.textContent = "";

    const file = elements.fileInput.files[0];
    const caption = elements.caption.value.trim();

    if (!file) {
        showFieldError(form, "fileId", "Escolha uma foto ou um vídeo.");
        focusFirstInvalid(form);
        return;
    }

    const problem = validateFile(file);

    if (problem) {
        showFieldError(form, "fileId", problem);
        focusFirstInvalid(form);
        return;
    }

    stopSample();
    setBusy(form, true);

    try {
        if (uploadedFile?.source !== file) {
            showUploadProgress(0);
            const formData = new FormData();
            formData.append("file", file, file.name);

            const stored = await postForm(FILES_ENDPOINT, formData, { onProgress: showUploadProgress });
            uploadedFile = { source: file, id: stored.id };
        }

        hideUploadProgress();
        elements.memoryStatus.textContent = "Salvando a memória…";

        const memory = await postJson(`${COLLECTIONS_ENDPOINT}/${encodeURIComponent(collectionId)}/memories`, {
            fileId: uploadedFile.id,
            caption: caption || null,
            deezerTrackId: selectedTrack?.externalId ?? null,
        });

        memories = sortNewestFirst([memory, ...memories]);
        renderMemories();

        setBusy(form, false);
        memoryModal.close();
    } catch (error) {
        setBusy(form, false);
        hideUploadProgress();
        elements.memoryStatus.textContent = "";

        if (error.status === 413)
            showFieldError(form, "fileId", "O arquivo passou do tamanho máximo aceito pelo Manji.");
        else
            showApiError(form, error);

        focusFirstInvalid(form);
    } finally {
        renderSelectedTrack();
    }
}

function showUploadProgress(fraction) {
    elements.uploadProgress.hidden = false;
    elements.uploadBar.value = fraction;
    elements.uploadPercent.textContent = `${Math.round(fraction * 100)}%`;
    elements.memoryStatus.textContent = fraction < 1 ? "Enviando o arquivo…" : "Processando o arquivo…";
}

function hideUploadProgress() {
    elements.uploadProgress.hidden = true;
}

/* Track search */

function onTrackSearchInput() {
    clearTimeout(searchTimer);
    const query = elements.trackSearch.value.trim();

    if (query.length < MIN_QUERY_LENGTH) {
        searchSequence++;
        elements.trackResults.replaceChildren();
        elements.trackResults.hidden = true;
        setTrackStatus(query ? `Digite pelo menos ${MIN_QUERY_LENGTH} letras.` : "");
        return;
    }

    searchTimer = setTimeout(() => runTrackSearch(query), SEARCH_DELAY_MS);
}

async function runTrackSearch(query) {
    if (query.length < MIN_QUERY_LENGTH)
        return;

    const sequence = ++searchSequence;
    setTrackStatus("Buscando no Deezer…");

    try {
        const tracks = await searchTracks(query, SEARCH_LIMIT);

        if (sequence !== searchSequence)
            return;

        stopSample();
        elements.trackResults.replaceChildren(...tracks.map(createTrackResult));
        elements.trackResults.hidden = tracks.length === 0;
        setTrackStatus(tracks.length === 0 ? "Nenhuma música encontrada." : `${tracks.length} músicas encontradas.`);
    } catch (error) {
        if (sequence === searchSequence)
            setTrackStatus(error.message, "error");
    }
}

function createTrackResult(track) {
    const item = document.createElement("li");
    item.className = "flex items-center gap-3.5 border-t border-umber py-3";

    const cover = document.createElement("img");
    cover.alt = "";
    cover.loading = "lazy";
    cover.referrerPolicy = "no-referrer";
    cover.className = "h-12 w-12 shrink-0 rounded-lg bg-umber object-cover";
    setImage(cover, track.coverUrl);

    const text = document.createElement("span");
    text.className = "flex min-w-0 flex-1 flex-col gap-0.5";
    text.append(
        createText("span", "truncate text-[15px] text-ivory", track.title),
        createText("span", "truncate text-sm text-dust", [track.artistName, track.albumTitle].filter(Boolean).join(" · ")));

    item.append(cover, text);

    if (track.previewUrl) {
        const listen = createButton("Ouvir", () => toggleSample(track, listen));
        listen.setAttribute("aria-pressed", "false");
        listen.setAttribute("aria-label", `Ouvir prévia de ${track.title}`);
        item.append(listen);
    }

    const choose = createButton("Escolher", () => selectTrack(track));
    choose.setAttribute("aria-label", `Escolher ${track.title}, de ${track.artistName}`);
    item.append(choose);

    return item;
}

function toggleSample(track, button) {
    const playingThis = sample?.track === track;
    stopSample();

    if (playingThis)
        return;

    const audio = new Audio(track.previewUrl);
    audio.volume = SAMPLE_VOLUME;
    audio.addEventListener("ended", stopSample, { once: true });
    sample = { track, audio, button };

    button.textContent = "Parar";
    button.setAttribute("aria-pressed", "true");

    audio.play().catch(() => {
        stopSample();
        setTrackStatus("Não foi possível tocar a prévia.", "error");
    });
}

function stopSample() {
    if (!sample)
        return;

    sample.audio.pause();
    sample.button.textContent = "Ouvir";
    sample.button.setAttribute("aria-pressed", "false");
    sample = null;
}

function selectTrack(track) {
    stopSample();
    selectedTrack = track;
    elements.trackId.value = track?.externalId ?? "";
    renderSelectedTrack();

    if (track) {
        elements.trackResults.hidden = true;
        setTrackStatus("");
        elements.removeTrack.focus();
    } else if (elements.memoryDialog.open && document.activeElement === elements.removeTrack) {
        elements.trackSearch.focus();
    }
}

function renderSelectedTrack() {
    const track = selectedTrack;
    elements.selectedTrack.hidden = !track;
    elements.trackSearchArea.hidden = Boolean(track);

    if (!track) {
        elements.trackResults.hidden = elements.trackResults.childElementCount === 0;
        return;
    }

    elements.selectedTitle.textContent = track.title;
    elements.selectedArtist.textContent = [track.artistName, track.albumTitle].filter(Boolean).join(" · ");
    setImage(elements.selectedCover, track.coverUrl);
}

function setTrackStatus(message, tone = "info") {
    elements.trackStatus.textContent = message;
    elements.trackStatus.dataset.tone = tone;
}

/* Helpers */

function setImage(image, url) {
    if (!isSafeUrl(url)) {
        image.removeAttribute("src");
        image.classList.add("invisible");
        return;
    }

    image.classList.remove("invisible");
    image.addEventListener("error", () => image.classList.add("invisible"), { once: true });
    image.src = url;
}

function isSafeUrl(value) {
    if (!value)
        return false;

    try {
        return new URL(value).protocol === "https:";
    } catch {
        return false;
    }
}

function createText(tagName, className, text) {
    const element = document.createElement(tagName);
    element.className = className;
    element.textContent = text;
    return element;
}

function createButton(label, onClick) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = OUTLINE_BUTTON_CLASSES;
    button.textContent = label;
    button.addEventListener("click", onClick);
    return button;
}

function formatSize(bytes) {
    if (bytes >= MEGABYTE)
        return `${(bytes / MEGABYTE).toLocaleString("pt-BR", { maximumFractionDigits: 1 })} MB`;

    return `${Math.max(1, Math.round(bytes / 1024))} KB`;
}
