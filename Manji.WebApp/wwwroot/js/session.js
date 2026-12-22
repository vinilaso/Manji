import { getJson, postJson } from "/js/api.js";

const AUTHENTICATED_USER_ENDPOINT = "/identity/me";
const SIGN_OUT_ENDPOINT = "/identity/logout";

/**
 * Returns the signed-in user, or null when there is no active session.
 * Throws ApiError for any other failure.
 */
export async function getAuthenticatedUser() {
    try {
        return await getJson(AUTHENTICATED_USER_ENDPOINT);
    } catch (error) {
        if (error.status === 401 || error.status === 404)
            return null;

        throw error;
    }
}

/**
 * Ends the current session. A session that had already ended counts as success.
 */
export async function signOut() {
    try {
        await postJson(SIGN_OUT_ENDPOINT, {});
    } catch (error) {
        if (error.status !== 401)
            throw error;
    }
}
