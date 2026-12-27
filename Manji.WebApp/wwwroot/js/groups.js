import { getJson } from "/js/api.js";

const GROUPS_ENDPOINT = "/groups";

export const GROUP_PAGE = "/group";
export const MY_GROUPS_PAGE = "/my-groups";

export const ROLE_LABELS = {
    Owner: "Dono",
    Member: "Membro",
};

let groupsRequest = null;

/**
 * Groups of the signed-in user, loaded once per page. Pass refresh to load them again after a change.
 */
export function getMyGroups({ refresh = false } = {}) {
    if (refresh)
        groupsRequest = null;

    groupsRequest ??= getJson(GROUPS_ENDPOINT).catch(error => {
        groupsRequest = null;
        throw error;
    });

    return groupsRequest;
}

/**
 * Fills a select with the groups. emptyLabel adds a first option with an empty value ("Todos os grupos", "Escolha um grupo").
 */
export function fillGroupSelect(select, groups, { emptyLabel = null, selected = "" } = {}) {
    const options = [];

    if (emptyLabel !== null)
        options.push(new Option(emptyLabel, ""));

    for (const group of groups)
        options.push(new Option(group.name, group.id));

    select.replaceChildren(...options);
    select.value = groups.some(group => group.id === selected) ? selected : "";
}

export function groupPageUrl(groupId) {
    return `${GROUP_PAGE}?id=${encodeURIComponent(groupId)}`;
}
