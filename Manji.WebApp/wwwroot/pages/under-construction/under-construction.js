import { animateCables } from "/js/cables.js";

const SPHERE_OFF_RATIO = 0.5;

const art = document.querySelector("[data-cables-art]");
const sphere = art.querySelector("[data-sphere]");

animateCables(art, {
    unplug: true,
    onDisconnectedChange: (disconnected, total) => {
        sphere.dataset.state = disconnected >= total * SPHERE_OFF_RATIO ? "off" : "on";
    },
});
