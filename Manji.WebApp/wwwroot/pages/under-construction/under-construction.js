import { animateCables } from "/js/cables.js";

const SPHERE_OFF_THRESHOLD = 2;

const art = document.querySelector("[data-cables-art]");
const sphere = art.querySelector("[data-sphere]");

animateCables(art, {
    unplug: true,
    onDisconnectedChange: disconnected => {
        sphere.dataset.state = disconnected >= SPHERE_OFF_THRESHOLD ? "off" : "on";
    },
});
