// Keep unacknowledged work on its originating device. Every editor has its own
// outbox key so two tabs can never discard each other's draft.
const legacy = "exalearn.project.v1.";
const outbox = "exalearn.project.pending.";
const memory = new Map();
const sending = new Map();
const conflicts = new Map();
const timers = new Map();
const transferred = new Map();
export const changes = new EventTarget();

function raw(key) {
    if (memory.has(key)) return memory.get(key);
    try { return localStorage.getItem(key); } catch { return null; }
}
function write(key, value) {
    const data = JSON.stringify(value);
    try { localStorage.setItem(key, data); memory.delete(key); }
    catch { memory.set(key, data); }
}
export function discard(key) {
    try { localStorage.removeItem(key); } catch { /* Storage is disabled. */ }
    memory.delete(key);
    conflicts.delete(key);
}
export function createKey(child, project, stage) {
    return outbox + [child, project, stage, crypto.randomUUID()].join(".");
}
function read(key) {
    const original = raw(key);
    if (original === null) return null;
    try {
        const v = JSON.parse(original);
        if (!v || typeof v !== "object") return null;
        const old = key.startsWith(legacy);
        const [child, project, stageText] = key.slice(old ? legacy.length : outbox.length).split(".");
        if (!/^\d+$/.test(child) || !/^[a-z0-9-]+$/.test(project) || !/^\d+$/.test(stageText)) return null;
        const notes = typeof v.notes === "string" ? v.notes : "";
        const answer = typeof v.answer === "string" ? v.answer : "";
        if (old && !notes && !answer) return null;
        return { key, child, project, stage: Number(stageText), notes, answer,
            revision: old ? 0 : v.revision, check: Boolean(old ? v.complete : v.check), original };
    } catch { return null; }
}
export function pending(child, project, stage) {
    const keys = new Set(memory.keys());
    try {
        for (let i = 0; i < localStorage.length; i++) keys.add(localStorage.key(i));
    } catch { /* The in-memory queue is still available. */ }
    return [...keys].filter(k => k && (k.startsWith(outbox + child + ".") || k.startsWith(legacy + child + ".")))
        .map(read).filter(x => x && (!project || x.project === project) && (!stage || x.stage === stage));
}
export function changed(key, edit) {
    write(key, edit);
    return !memory.has(key);
}
export function remoteConflict(key) { return conflicts.get(key); }
const url = (child, project) => "/api/project-notebooks/" + child + "/" + encodeURIComponent(project);
export async function pages(child, project) {
    const r = await fetch(url(child, project), { cache: "no-store", redirect: "error" });
    if (!r.ok) throw new Error("Could not load notebook");
    return r.json();
}
function notify(draft, result, page) {
    changes.dispatchEvent(new CustomEvent("sync", {detail: { ...draft, result, page }}));
    notice(draft.child);
}
function notice(child) {
    const bar = document.querySelector('[data-sync-child="' + child + '"]');
    if (!bar) return;
    const drafts = pending(child);
    const issue = drafts.find(d => conflicts.has(d.key));
    const older = drafts.find(d => d.key.startsWith(legacy));
    const imported = transferred.get(child);
    bar.hidden = !issue && !older && !imported;
    if (bar.hidden) return;
    const target = issue || older || imported.last;
    const link = bar.querySelector("a");
    link.href = "/project/" + target.project + "/" + target.stage;
    link.textContent = issue ? "Review the two versions" : "Open notebook";
    bar.querySelector("span").textContent = issue ? "Another version of a notebook is saved on this device."
        : older ? "Transferring earlier notebook work to this profile…"
        : imported.count + (imported.count === 1 ? " earlier lesson saved" : " earlier lessons saved") + " to this profile.";
}
function schedule(child, delay) {
    clearTimeout(timers.get(child));
    timers.set(child, setTimeout(() => flush(child), delay));
}
async function send(draft, leaving) {
    const { key, child, project, stage, revision, notes, answer, check } = draft;
    try {
        const body = JSON.stringify({ revision, notes, answer, check });
        const r = await fetch(url(child, project) + "/" + stage, {
            method: "PUT", headers: { "Content-Type": "application/json" }, body, redirect: "error",
            keepalive: leaving && new Blob([body]).size < 60000
        });
        if (r.status === 409) {
            const cloud = await r.json();
            if (raw(key) !== null) { conflicts.set(key, cloud); notify(draft, "conflict", cloud); }
            return;
        }
        if (!r.ok) throw new Error("Could not save notebook");
        const page = await r.json();
        const current = read(key);
        if (current?.original === draft.original) {
            discard(key);
            if (key.startsWith(legacy)) transferred.set(child, { count: (transferred.get(child)?.count || 0) + 1, last: draft });
        }
        else if (current && current.revision === revision && key.startsWith(outbox)) {
            // The user kept typing during the request. Advance the base for that same editor only.
            write(key, {notes: current.notes, answer: current.answer, check: current.check, revision: page.revision});
            schedule(child, 50);
        }
        notify(draft, "saved", page);
    } catch {
        notify(draft, "pending");
        schedule(child, 8000);
    }
}
export function flushOne(draft, leaving = false) {
    if (sending.has(draft.key)) return sending.get(draft.key);
    if (conflicts.has(draft.key) || !raw(draft.key)) return Promise.resolve();
    const task = send(draft, leaving).finally(() => sending.delete(draft.key));
    sending.set(draft.key, task);
    return task;
}
export async function flush(child) {
    if (!document.querySelector('[data-sync-child="' + child + '"], [data-project][data-child="' + child + '"]')) return;
    for (const draft of pending(child)) await flushOne(draft);
    notice(child);
}
export function queue(child) { schedule(child, 450); }
export function start(child) {
    const id = String(child);
    const bar = document.querySelector('[data-sync-child="' + id + '"]');
    if (bar) bar.dataset.connected = "true";
    notice(id);
    void flush(id);
}

function activeChild() { return document.querySelector("[data-sync-child]")?.dataset.syncChild; }
window.addEventListener("online", () => { const id = activeChild(); if (id) void flush(id); });
window.addEventListener("pagehide", () => {
    const id = activeChild();
    if (id) for (const d of pending(id)) void flushOne(d, true);
});
document.addEventListener("visibilitychange", () => {
    const id = activeChild();
    if (id) void flush(id);
});
