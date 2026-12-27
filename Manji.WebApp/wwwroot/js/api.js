const NETWORK_ERROR_MESSAGE = "Não foi possível falar com o servidor. Verifique sua conexão e tente novamente.";
const SERVER_ERROR_MESSAGE = "Algo deu errado do nosso lado. Tente novamente em instantes.";
const DEFAULT_ERROR_MESSAGE = "Não foi possível concluir a solicitação.";

/**
 * Error returned by the API. status is 0 when the server could not be reached.
 * problem holds the ProblemDetails body, when there is one.
 */
export class ApiError extends Error {
    constructor(status, message, { problem = null, retryAfterSeconds = null } = {}) {
        super(message);
        this.name = "ApiError";
        this.status = status;
        this.problem = problem;
        this.retryAfterSeconds = retryAfterSeconds;
    }

    get fieldErrors() {
        return this.problem?.errors ?? {};
    }
}

/**
 * Sends body as JSON with POST and returns the JSON response, or null when there is none.
 * Throws ApiError when the request fails.
 */
export function postJson(url, body) {
    return sendRequest(url, {
        method: "POST",
        headers: { "Content-Type": "application/json", Accept: "application/json" },
        body: JSON.stringify(body),
    });
}

/**
 * Sends body as JSON with PUT and returns the JSON response, or null when there is none.
 * Throws ApiError when the request fails.
 */
export function putJson(url, body) {
    return sendRequest(url, {
        method: "PUT",
        headers: { "Content-Type": "application/json", Accept: "application/json" },
        body: JSON.stringify(body),
    });
}

/**
 * Sends body as JSON with POST and returns the Location header of the response (the address of the created resource).
 * Throws ApiError when the request fails.
 */
export async function postJsonForLocation(url, body) {
    const { response } = await sendRequestWithResponse(url, {
        method: "POST",
        headers: { "Content-Type": "application/json", Accept: "application/json" },
        body: JSON.stringify(body),
    });

    return response.headers.get("Location");
}

/**
 * Sends formData as multipart/form-data with POST and returns the JSON response, or null when there is none.
 * onProgress receives the fraction already sent (0 to 1). Throws ApiError when the request fails.
 */
export function postForm(url, formData, { onProgress = null } = {}) {
    return new Promise((resolve, reject) => {
        const request = new XMLHttpRequest();
        request.open("POST", url);
        request.setRequestHeader("Accept", "application/json");

        if (onProgress) {
            request.upload.addEventListener("progress", event => {
                if (event.lengthComputable)
                    onProgress(event.loaded / event.total);
            });
        }

        request.addEventListener("load", () => {
            const response = { status: request.status, headers: { get: name => request.getResponseHeader(name) } };
            const payload = parseJson(request.getResponseHeader("Content-Type"), request.responseText);

            if (request.status >= 200 && request.status < 300)
                resolve(payload);
            else
                reject(createApiError(response, payload));
        });

        request.addEventListener("error", () => reject(new ApiError(0, NETWORK_ERROR_MESSAGE)));
        request.addEventListener("abort", () => reject(new ApiError(0, "O envio foi cancelado.")));

        request.send(formData);
    });
}

/**
 * Sends a DELETE and returns the JSON response, or null when there is none.
 * Throws ApiError when the request fails.
 */
export function deleteJson(url) {
    return sendRequest(url, {
        method: "DELETE",
        headers: { Accept: "application/json" },
    });
}

/**
 * Sends a GET and returns the JSON response, or null when there is none.
 * Throws ApiError when the request fails.
 */
export function getJson(url) {
    return sendRequest(url, {
        method: "GET",
        headers: { Accept: "application/json" },
    });
}

async function sendRequest(url, options) {
    const { payload } = await sendRequestWithResponse(url, options);
    return payload;
}

async function sendRequestWithResponse(url, options) {
    let response;

    try {
        response = await fetch(url, { ...options, credentials: "same-origin" });
    } catch {
        throw new ApiError(0, NETWORK_ERROR_MESSAGE);
    }

    const payload = await readJson(response);

    if (response.ok)
        return { response, payload };

    throw createApiError(response, payload);
}

function parseJson(contentType, text) {
    if (!(contentType ?? "").includes("json") || !text)
        return null;

    try {
        return JSON.parse(text);
    } catch {
        return null;
    }
}

async function readJson(response) {
    const contentType = response.headers.get("Content-Type") ?? "";

    if (!contentType.includes("json"))
        return null;

    try {
        return await response.json();
    } catch {
        return null;
    }
}

function createApiError(response, problem) {
    const status = response.status;

    if (status === 429) {
        const retryAfterSeconds = readRetryAfter(response);
        return new ApiError(status, tooManyRequestsMessage(retryAfterSeconds), { problem, retryAfterSeconds });
    }

    if (status >= 500)
        return new ApiError(status, SERVER_ERROR_MESSAGE, { problem });

    return new ApiError(status, problem?.detail ?? DEFAULT_ERROR_MESSAGE, { problem });
}

function readRetryAfter(response) {
    const value = response.headers.get("Retry-After");

    if (!value)
        return null;

    const seconds = Number(value);

    if (Number.isFinite(seconds))
        return Math.max(1, Math.ceil(seconds));

    const date = Date.parse(value);
    return Number.isNaN(date) ? null : Math.max(1, Math.ceil((date - Date.now()) / 1000));
}

function tooManyRequestsMessage(seconds) {
    if (seconds === null)
        return "Muitas tentativas seguidas. Aguarde um pouco e tente novamente.";

    return `Muitas tentativas seguidas. Tente novamente em ${formatWait(seconds)}.`;
}

function formatWait(seconds) {
    if (seconds < 60)
        return seconds === 1 ? "1 segundo" : `${seconds} segundos`;

    const minutes = Math.ceil(seconds / 60);
    return minutes === 1 ? "1 minuto" : `${minutes} minutos`;
}
