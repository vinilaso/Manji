import { signOut } from "/js/session.js";

const LOGIN_PAGE = "/login";

const TAB_CURRENT = "inline-flex shrink-0 min-h-11 items-center border-b-2 border-[#E6E8EA] text-ivory no-underline";
const TAB_LINK = "inline-flex shrink-0 min-h-11 items-center border-b-2 border-transparent text-dust no-underline transition-colors hover:text-ivory focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome";
const TAB_DISABLED = "inline-flex shrink-0 min-h-11 cursor-not-allowed items-center text-ash opacity-50";

const TABS = [
    { key: "home", label: "INÍCIO", href: "/home" },
    { key: "gallery", label: "GALERIA", href: "/gallery" },
    { key: "groups", label: "GRUPOS", href: "/my-groups" },
    { key: "preferences", label: "PREFERÊNCIAS", href: "/preferences" },
    { key: "admin", label: "ADMIN", href: "/admin", adminOnly: true },
];

/**
 * Replaces the placeholder (an element with data-app-header) with the header of the signed-in pages.
 * current is the key of the tab of the page ("home", "admin") or "account" for the account page.
 * The user data is filled later by renderAppHeader.
 */
export function mountAppHeader(container, { current } = {}) {
    container.outerHTML = `
<header class="sticky top-0 z-20 flex flex-wrap items-center justify-between gap-x-10 gap-y-1 border-b border-umber bg-ink/95 px-[clamp(16px,5vw,72px)] pt-3 backdrop-blur md:flex-nowrap md:py-6" data-app-header>
    <a href="/home" class="order-1 font-display text-[32px] font-medium italic leading-none text-ivory no-underline md:text-[40px]">Manji</a>
    <nav aria-label="Principal" class="order-3 -mx-[clamp(16px,5vw,72px)] flex w-[calc(100%+2*clamp(16px,5vw,72px))] gap-6 overflow-x-auto px-[clamp(16px,5vw,72px)] font-mono text-[12px] tracking-[0.14em] whitespace-nowrap [scrollbar-width:none] md:order-2 md:mx-0 md:mr-auto md:w-auto md:gap-7 md:overflow-visible md:px-0 md:text-[13px] md:tracking-[0.16em] [&::-webkit-scrollbar]:hidden">
        ${TABS.map(tab => renderTab(tab, current)).join("\n        ")}
    </nav>
    <div class="order-2 flex shrink-0 items-center gap-2 md:order-3 md:gap-3.5">
        <a href="/account" class="flex min-h-11 items-center gap-3.5 no-underline focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome" aria-label="Minha conta"${current === "account" ? ' aria-current="page"' : ""}>
            <span data-user-avatar aria-hidden="true" class="flex h-9 w-9 items-center justify-center rounded-full bg-ivory text-[13px] font-medium text-ink"></span>
            <span data-user-name class="hidden max-w-[220px] truncate text-sm text-linen hover:text-ivory lg:inline"></span>
        </a>
        <button data-sign-out type="button" class="inline-flex min-h-11 cursor-pointer items-center bg-transparent px-2 text-sm text-dust underline underline-offset-4 hover:text-ivory focus-visible:outline-2 focus-visible:outline-offset-[3px] focus-visible:outline-chrome disabled:cursor-wait disabled:opacity-60">Sair</button>
    </div>
</header>`;

    const signOutButton = document.querySelector("[data-app-header] [data-sign-out]");
    signOutButton.addEventListener("click", () => endSession(signOutButton));
}

/**
 * Fills the header with the signed-in user (name, initials, admin-only tabs) and reveals the page wrapper (data-page), if any.
 */
export function renderAppHeader(user) {
    const header = document.querySelector("[data-app-header]");

    header.querySelector("[data-user-name]").textContent = user.name || user.email;
    header.querySelector("[data-user-avatar]").textContent = getInitials(user.name, user.email);

    for (const element of header.querySelectorAll("[data-admin-only]"))
        element.hidden = user.role !== "Admin";

    document.body.removeAttribute("aria-busy");
    document.querySelector("[data-page]")?.removeAttribute("hidden");
}

export function getInitials(name, email) {
    const source = (name || email || "?").trim();
    const parts = source.split(/\s+/).filter(Boolean);
    const letters = parts.length > 1 ? parts[0][0] + parts[parts.length - 1][0] : source.slice(0, 2);

    return letters.toUpperCase();
}

export function getFirstName(name, email) {
    return (name || email || "").trim().split(/[\s@]/)[0];
}

function renderTab(tab, current) {
    const adminOnly = tab.adminOnly ? " data-admin-only hidden" : "";

    if (!tab.href)
        return `<span class="${TAB_DISABLED}" aria-disabled="true" title="Em breve">${tab.label}<span class="sr-only"> (em breve)</span></span>`;

    if (tab.key === current)
        return `<a href="${tab.href}" class="${TAB_CURRENT}" aria-current="page"${adminOnly}>${tab.label}</a>`;

    return `<a href="${tab.href}" class="${TAB_LINK}"${adminOnly}>${tab.label}</a>`;
}

async function endSession(button) {
    button.disabled = true;

    try {
        await signOut();
    } finally {
        location.replace(LOGIN_PAGE);
    }
}
