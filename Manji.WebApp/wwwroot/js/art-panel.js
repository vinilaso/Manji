import { animateCables } from "/js/cables.js";

const SPHERE_OFF_RATIO = 0.5;

const PANEL_MARKUP = `
    <svg viewBox="-80 220 800 700" preserveAspectRatio="xMidYMid meet" class="absolute inset-0 h-full w-full overflow-visible" data-cables-art>
        <defs>
            <linearGradient id="chrome" x1="0" y1="0" x2="1" y2="0">
                <stop offset="0" stop-color="#4A4D51" />
                <stop offset="0.22" stop-color="#F2F3F4" />
                <stop offset="0.45" stop-color="#9EA2A6" />
                <stop offset="0.7" stop-color="#E6E8EA" />
                <stop offset="1" stop-color="#3A3D41" />
            </linearGradient>
            <radialGradient id="bolt" cx="0.35" cy="0.3" r="0.8">
                <stop offset="0" stop-color="#FFFFFF" />
                <stop offset="0.5" stop-color="#A9ADB1" />
                <stop offset="1" stop-color="#2E3135" />
            </radialGradient>
        </defs>

        <circle cx="320" cy="570" r="190" fill="none" stroke="#3A3129" stroke-width="1" />
        <ellipse cx="320" cy="728" rx="130" ry="9" fill="#000" opacity="0.45" />
        <g class="sphere" data-sphere>
            <circle class="sphere-body" cx="320" cy="570" r="120" fill="#EFE8DA" />
            <path class="sphere-shade" d="M222 640 C 270 600, 370 600, 418 640" fill="none" stroke="#D6CBB6" stroke-width="1.2" />
        </g>

        <g fill="none" stroke-linecap="round">
            <g stroke="#050505" stroke-width="4">
                <path data-cable="0" d="M150 -3000 L150 -20 C 170 200, 280 300, 299 452" />
                <path data-cable="1" d="M250 -3000 L250 -20 C 260 180, 305 320, 313 452" />
                <path data-cable="2" d="M390 -3000 L390 -20 C 380 180, 335 320, 327 452" />
                <path data-cable="3" d="M490 -3000 L490 -20 C 470 200, 360 300, 341 452" />
                <path data-cable="4" d="M60 -3000 L60 -20 C 90 220, 250 290, 285 452" />
                <path data-cable="5" d="M580 -3000 L580 -20 C 550 220, 390 290, 355 452" />
            </g>
            <g stroke="#6A6A6A" stroke-width="1" stroke-opacity="0.55" transform="translate(-1 -1)">
                <path data-cable="0" d="M150 -3000 L150 -20 C 170 200, 280 300, 299 452" />
                <path data-cable="1" d="M250 -3000 L250 -20 C 260 180, 305 320, 313 452" />
                <path data-cable="2" d="M390 -3000 L390 -20 C 380 180, 335 320, 327 452" />
                <path data-cable="3" d="M490 -3000 L490 -20 C 470 200, 360 300, 341 452" />
                <path data-cable="4" d="M60 -3000 L60 -20 C 90 220, 250 290, 285 452" />
                <path data-cable="5" d="M580 -3000 L580 -20 C 550 220, 390 290, 355 452" />
            </g>
        </g>

        <rect x="274" y="442" width="92" height="20" rx="10" fill="url(#chrome)" />
        <g fill="#0D0B09" stroke="#1A1C1F" stroke-width="1">
            <circle data-socket cx="285" cy="452" r="3.6" />
            <circle data-socket cx="299" cy="452" r="3.6" />
            <circle data-socket cx="313" cy="452" r="3.6" />
            <circle data-socket cx="327" cy="452" r="3.6" />
            <circle data-socket cx="341" cy="452" r="3.6" />
            <circle data-socket cx="355" cy="452" r="3.6" />
        </g>
        <g fill="url(#bolt)" stroke="#1A1C1F" stroke-width="1">
            <circle data-plug="0" cx="299" cy="452" r="3.6" />
            <circle data-plug="1" cx="313" cy="452" r="3.6" />
            <circle data-plug="2" cx="327" cy="452" r="3.6" />
            <circle data-plug="3" cx="341" cy="452" r="3.6" />
            <circle data-plug="4" cx="285" cy="452" r="3.6" />
            <circle data-plug="5" cx="355" cy="452" r="3.6" />
        </g>
    </svg>

    <div class="absolute inset-x-9 top-8 flex justify-between font-mono text-xs tracking-[0.18em] text-dust">
        <span>MANJI</span>
        <span>N°01</span>
    </div>

`;

/**
 * Fills the art panel placeholder (an element with data-art-panel) with the Manji cables art and starts its animation.
 * With unplug, cables come loose over time and the sphere turns off when half of them are disconnected.
 */
export function mountArtPanel(container, { unplug = false } = {}) {
    container.innerHTML = PANEL_MARKUP;

    const art = container.querySelector("[data-cables-art]");
    const sphere = art.querySelector("[data-sphere]");

    animateCables(art, {
        unplug,
        onDisconnectedChange: (disconnected, total) => {
            sphere.dataset.state = disconnected >= total * SPHERE_OFF_RATIO ? "off" : "on";
        },
    });
}
