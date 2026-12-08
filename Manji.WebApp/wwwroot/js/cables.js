const TOP_DRIFT = 40;
const UPPER_CURVE_DRIFT = 55;
const LOWER_CURVE_DRIFT = 30;
const END_FOLLOW = 0.6;

const DANGLE_DRIFT = 18;
const DANGLE_OFFSET_X = [60, 120];
const DANGLE_RISE_Y = [20, 70];

const UNPLUG_DURATION = 900;
const PLUG_DURATION = 1100;
const DANGLE_TIME = [1500, 4000];
const UNPLUG_INTERVAL_PER_CABLE = [7200, 18000];
const MAX_UNPLUGGED_RATIO = 0.75;

const CableState = Object.freeze({
    Plugged: "plugged",
    Unplugging: "unplugging",
    Dangling: "dangling",
    Plugging: "plugging",
});

/**
 * Animates the hanging cables of the Manji art.
 * Markup: paths with data-cable="i" (cable geometry), circles with data-plug="i" (cable tips)
 * and, to enable unplugging, circles with data-socket (connector inputs).
 * onDisconnectedChange(disconnected, total) is called whenever the number of loose cables changes.
 */
export function animateCables(svg, { unplug = false, onDisconnectedChange = () => {} } = {}) {
    if (window.matchMedia("(prefers-reduced-motion: reduce)").matches)
        return;

    const sockets = readSockets(svg);
    const cables = readCables(svg, sockets);
    const canUnplug = unplug && sockets.length >= cables.length;
    const maxUnplugged = Math.floor(cables.length * MAX_UNPLUGGED_RATIO);
    const unplugInterval = UNPLUG_INTERVAL_PER_CABLE.map(ms => ms / cables.length);

    let nextUnplugAt = canUnplug ? performance.now() + randomBetween(unplugInterval) : Infinity;
    let disconnected = 0;

    function renderFrame(now) {
        if (now >= nextUnplugAt) {
            unplugRandomCable(now);
            nextUnplugAt = now + randomBetween(unplugInterval);
        }

        const seconds = now / 1000;

        for (const cable of cables) {
            advanceState(cable, now, seconds);
            drawCable(cable, now, seconds);
        }

        notifyDisconnected();
        requestAnimationFrame(renderFrame);
    }

    function unplugRandomCable(now) {
        const plugged = cables.filter(cable => cable.state === CableState.Plugged);

        if (plugged.length === 0 || cables.length - plugged.length >= maxUnplugged)
            return;

        const cable = pickRandom(plugged);
        const socket = sockets[cable.socket];

        cable.from = { ...socket };
        cable.dangle = chooseDanglePoint(socket);
        cable.socket = null;
        start(cable, CableState.Unplugging, now, UNPLUG_DURATION);
    }

    function advanceState(cable, now, seconds) {
        if (now < cable.until)
            return;

        switch (cable.state) {
            case CableState.Unplugging:
                start(cable, CableState.Dangling, now, randomBetween(DANGLE_TIME));
                break;

            case CableState.Dangling:
                startPlugging(cable, now, seconds);
                break;

            case CableState.Plugging:
                cable.state = CableState.Plugged;
                cable.until = Infinity;
                break;
        }
    }

    function startPlugging(cable, now, seconds) {
        const freeSockets = sockets
            .map((_, index) => index)
            .filter(index => !cables.some(other => other.socket === index));

        if (freeSockets.length === 0) {
            cable.until = now + randomBetween(DANGLE_TIME);
            return;
        }

        cable.from = danglePosition(cable, seconds);
        cable.socket = pickRandom(freeSockets);
        start(cable, CableState.Plugging, now, PLUG_DURATION);
    }

    function endPosition(cable, now, seconds) {
        switch (cable.state) {
            case CableState.Unplugging:
                return interpolate(cable.from, danglePosition(cable, seconds), progress(cable, now));

            case CableState.Dangling:
                return danglePosition(cable, seconds);

            case CableState.Plugging:
                return interpolate(cable.from, sockets[cable.socket], progress(cable, now));

            default:
                return sockets[cable.socket] ?? cable.anchor;
        }
    }

    function drawCable(cable, now, seconds) {
        const end = endPosition(cable, now, seconds);
        const top = cable.top + wander(seconds, 0.21, cable.phase) * TOP_DRIFT;
        const c1x = cable.c1x + wander(seconds, 0.33, cable.phase + 1) * UPPER_CURVE_DRIFT;
        const c2x = cable.c2x + (end.x - cable.anchor.x) * END_FOLLOW + wander(seconds, 0.27, cable.phase + 2) * LOWER_CURVE_DRIFT;
        const c2y = cable.c2y + (end.y - cable.anchor.y) * END_FOLLOW;

        const d = `M${top} -3000 L${top} -20 C ${c1x} ${cable.c1y}, ${c2x} ${c2y}, ${end.x} ${end.y}`;

        for (const path of cable.paths)
            path.setAttribute("d", d);

        cable.plug?.setAttribute("cx", end.x);
        cable.plug?.setAttribute("cy", end.y);
    }

    function notifyDisconnected() {
        const count = cables.filter(cable => cable.state !== CableState.Plugged).length;

        if (count === disconnected)
            return;

        disconnected = count;
        onDisconnectedChange(count, cables.length);
    }

    requestAnimationFrame(renderFrame);
}

function readSockets(svg) {
    return [...svg.querySelectorAll("[data-socket]")].map(socket => ({
        x: Number(socket.getAttribute("cx")),
        y: Number(socket.getAttribute("cy")),
    }));
}

function readCables(svg, sockets) {
    const pathsByCable = Map.groupBy(svg.querySelectorAll("[data-cable]"), path => path.dataset.cable);

    return [...pathsByCable].map(([index, paths], position) => {
        const [top, , , , c1x, c1y, c2x, c2y, endX, endY] = paths[0]
            .getAttribute("d")
            .match(/-?\d+(?:\.\d+)?/g)
            .map(Number);

        const socket = sockets.findIndex(s => s.x === endX && s.y === endY);

        return {
            paths,
            plug: svg.querySelector(`[data-plug="${index}"]`),
            top, c1x, c1y, c2x, c2y,
            anchor: { x: endX, y: endY },
            phase: position * 1.7,
            socket: socket >= 0 ? socket : null,
            state: CableState.Plugged,
            startedAt: 0,
            until: Infinity,
            from: null,
            dangle: null,
        };
    });
}

function start(cable, state, now, duration) {
    cable.state = state;
    cable.startedAt = now;
    cable.until = now + duration;
}

function chooseDanglePoint(socket) {
    const side = Math.random() < 0.5 ? -1 : 1;

    return {
        x: socket.x + side * randomBetween(DANGLE_OFFSET_X),
        y: socket.y - randomBetween(DANGLE_RISE_Y),
    };
}

function danglePosition(cable, seconds) {
    return {
        x: cable.dangle.x + wander(seconds, 0.9, cable.phase + 3) * DANGLE_DRIFT,
        y: cable.dangle.y + wander(seconds, 0.7, cable.phase + 4) * DANGLE_DRIFT * 0.5,
    };
}

function progress(cable, now) {
    const linear = Math.min(1, (now - cable.startedAt) / (cable.until - cable.startedAt));
    return linear < 0.5 ? 4 * linear ** 3 : 1 - (-2 * linear + 2) ** 3 / 2;
}

function interpolate(from, to, amount) {
    return {
        x: from.x + (to.x - from.x) * amount,
        y: from.y + (to.y - from.y) * amount,
    };
}

function wander(seconds, speed, phase) {
    return Math.sin(seconds * speed + phase) * 0.6
         + Math.sin(seconds * speed * 0.43 + phase * 1.7) * 0.4;
}

function randomBetween([min, max]) {
    return min + Math.random() * (max - min);
}

function pickRandom(items) {
    return items[Math.floor(Math.random() * items.length)];
}
