import { mountArtPanel } from "/js/art-panel.js";
import { getAuthenticatedUser } from "/js/session.js";

const HOME_PAGE = "/home";

mountArtPanel(document.querySelector("[data-art-panel]"), { unplug: true });
redirectWhenSignedIn();

async function redirectWhenSignedIn() {
    try {
        if (await getAuthenticatedUser())
            location.replace(HOME_PAGE);
    } catch {
        // Without the check, the buttons stay available.
    }
}
