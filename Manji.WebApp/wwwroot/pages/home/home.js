import { getFirstName, mountAppHeader, renderAppHeader } from "/js/app-header.js";
import { loadDailyTrack } from "/js/daily-track.js";
import { getAuthenticatedUser } from "/js/session.js";
import { openDailyMemory } from "/pages/home/daily-memory.js";

const LOGIN_PAGE = "/login";

const TODAY_FORMAT = new Intl.DateTimeFormat("pt-BR", { weekday: "long", day: "numeric", month: "long", year: "numeric" });

const loadError = document.querySelector("[data-load-error]");

mountAppHeader(document.querySelector("[data-app-header]"), { current: "home" });

document.querySelector("[data-retry]").addEventListener("click", initialize);

initialize();

async function initialize() {
    loadError.hidden = true;

    try {
        const user = await getAuthenticatedUser();

        if (!user) {
            location.replace(LOGIN_PAGE);
            return;
        }

        renderAppHeader(user);
        renderGreeting(user);
        loadDailyTrack({ onCreateMemory: openDailyMemory });
    } catch (error) {
        document.querySelector("[data-load-error-message]").textContent = error.message;
        document.body.removeAttribute("aria-busy");
        loadError.hidden = false;
    }
}

function renderGreeting(user) {
    document.querySelector("[data-user-first-name]").textContent = getFirstName(user.name, user.email);
    document.querySelector("[data-today]").textContent = TODAY_FORMAT.format(new Date()).toUpperCase();
}
