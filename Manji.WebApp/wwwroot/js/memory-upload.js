import { postForm } from "/js/api.js";

const FILES_ENDPOINT = "/files";
const MEGABYTE = 1024 * 1024;

/** Same limits as the server (FileStorage settings). */
const FILE_RULES = {
    Photo: { maxBytes: 20 * MEGABYTE, types: ["image/jpeg", "image/png", "image/webp", "image/heic", "image/heif"], extensions: ["jpg", "jpeg", "png", "webp", "heic", "heif"] },
    Video: { maxBytes: 95 * MEGABYTE, types: ["video/mp4", "video/quicktime", "video/webm"], extensions: ["mp4", "m4v", "mov", "webm"] },
};

export function detectKind(file) {
    const type = file.type.toLowerCase();
    const extension = file.name.split(".").pop()?.toLowerCase() ?? "";
    const typeUnknown = !type || type === "application/octet-stream";

    for (const [kind, rules] of Object.entries(FILE_RULES)) {
        if (rules.types.includes(type) || (typeUnknown && rules.extensions.includes(extension)))
            return kind;
    }

    return null;
}

/**
 * Returns the reason the file cannot be sent, or null when it is fine.
 */
export function validateFile(file) {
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

export function formatSize(bytes) {
    if (bytes >= MEGABYTE)
        return `${(bytes / MEGABYTE).toLocaleString("pt-BR", { maximumFractionDigits: 1 })} MB`;

    return `${Math.max(1, Math.round(bytes / 1024))} KB`;
}

/**
 * Sends the file to POST /files and returns the stored file. onProgress receives the fraction sent (0 to 1).
 */
export function uploadFile(file, onProgress) {
    const formData = new FormData();
    formData.append("file", file, file.name);

    return postForm(FILES_ENDPOINT, formData, { onProgress });
}

/**
 * Preview of the chosen file inside the drop area.
 * elements: { image, video, placeholder, placeholderTitle, fileName }
 */
export function createFilePreview(elements) {
    let objectUrl = null;

    function clear() {
        if (objectUrl)
            URL.revokeObjectURL(objectUrl);

        objectUrl = null;

        for (const preview of [elements.image, elements.video]) {
            preview.hidden = true;
            preview.removeAttribute("src");
        }

        elements.video.load();
        elements.placeholder.hidden = false;
        elements.placeholderTitle.textContent = "Escolher arquivo";
        elements.fileName.textContent = "";
    }

    function show(file) {
        clear();
        elements.fileName.textContent = `${file.name} · ${formatSize(file.size)}`;

        const kind = detectKind(file);

        if (!kind)
            return;

        objectUrl = URL.createObjectURL(file);
        const target = kind === "Video" ? elements.video : elements.image;

        target.addEventListener("error", () => {
            target.hidden = true;
            elements.placeholder.hidden = false;
            elements.placeholderTitle.textContent = "Prévia indisponível neste navegador";
        }, { once: true });

        target.src = objectUrl;
        target.hidden = false;
        elements.placeholder.hidden = true;

        if (target instanceof HTMLVideoElement)
            target.play().catch(() => { });
    }

    return { show, clear };
}
