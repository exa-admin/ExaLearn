import { changes, changed, createKey, discard, flush, flushOne, pages, pending, queue, remoteConflict } from "./notebook-sync.js";

export async function mount(root, explanation) {
    if (!root?.isConnected || root.dataset.mounted) return;
    root.dataset.mounted = "true";
    const {child, project} = root.dataset, stage = Number(root.dataset.stage);
    const find = selector => root.querySelector(selector);
    const notes = find("[data-notes]"), number = find("[data-number]"), checkpoint = find("[data-checkpoint]");
    const radios = [...root.querySelectorAll("input[type=radio]")];
    const info = find("[data-save-note]"), feedback = find("[data-feedback]"), conflictBox = find("[data-conflict]");
    const retry = find("[data-retry]");
    const server = new Map();
    let writerKey = createKey(child, project, stage);
    let key = writerKey, revision = 0, conflict = null;
    let ready = false, loading = false;
    const draftHere = () => pending(child, project, stage);
    const empty = () => ({notes:"", answer:"", complete:false, revision:0});
    const savedLabel = "Saved to " + root.dataset.name + "’s profile.";
    function putFields(page) {
        notes.value = page.notes;
        if (number) number.value = page.answer;
        for (const r of radios) r.checked = r.value === page.answer;
        feedback.textContent = page.complete ? "Checkpoint passed. " + explanation : "";
    }
    function markers() {
        for (const el of root.querySelectorAll("[data-step]")) {
            const n = Number(el.dataset.step), complete = server.get(n)?.complete && !pending(child, project, n).length;
            const marker = el.querySelector(".project-number");
            marker.textContent = complete ? "✓" : n;
            marker.setAttribute("aria-label", "Lesson " + n + (complete ? ", complete" : ""));
        }
        for (const el of root.querySelectorAll("[data-previous]")) {
            const n = Number(el.dataset.previous);
            el.textContent = pending(child, project, n)[0]?.notes || server.get(n)?.notes || "No notes saved for this lesson yet.";
        }
    }
    function showConflict(cloud) {
        conflict = cloud;
        conflictBox.hidden = false;
        find("[data-cloud-notes]").textContent = cloud.notes || "Empty notebook";
        find("[data-cloud-answer]").textContent = cloud.answer || "No answer";
        info.textContent = "This lesson also changed on another device. Choose which version to save.";
        notes.readOnly = true;
        checkpoint.disabled = true;
    }
    function type(check) {
        if (conflict) return;
        key = writerKey;
        const answer = number ? number.value.trim() : radios.find(r => r.checked)?.value || "";
        const durable = changed(key, {notes:notes.value, answer, check, revision});
        feedback.textContent = "";
        if (!conflict) {
            info.textContent = durable ? "Saving to profile…" : "Saving to profile… Keep this page open until saved.";
            queue(child);
        }
        markers();
    }
    function edit() { type(false); }
    notes.oninput = edit;
    if (number) number.oninput = edit;
    for (const radio of radios) radio.onchange = edit;
    find("[data-check]").onclick = () => {
        if (!notes.value.trim()) { feedback.textContent = "Record your work in the notebook first."; notes.focus(); return; }
        if (!(number ? number.value.trim() : radios.some(r => r.checked))) { feedback.textContent = "Enter a checkpoint answer."; return; }
        type(true);
        void flush(child);
    };
    function adopt(pagesByStage) {
        for (const page of pagesByStage) {
            if ((server.get(page.stage)?.revision ?? 0) <= page.revision) server.set(page.stage, page);
        }
        const page = server.get(stage) || empty(), drafts = draftHere();
        // A saved conflict gets priority so that every outstanding copy can be reviewed.
        const d = drafts.find(x => remoteConflict(x.key)) || drafts[0];
        revision = d?.revision ?? page.revision;
        putFields(d || page);
        conflict = null;
        conflictBox.hidden = true;
        notes.readOnly = false;
        checkpoint.disabled = false;
        if (d) {
            key = d.key;
            info.textContent = "Waiting to sync with profile.";
            if (remoteConflict(key)) showConflict(remoteConflict(key));
        } else {
            key = writerKey;
            info.textContent = page.revision ? savedLabel : "Your work saves to " + root.dataset.name + "’s profile.";
        }
        markers();
    }
    function sync(event) {
        if (!root.isConnected) { changes.removeEventListener("sync", sync); return; }
        const e = event.detail;
        if (e.child !== child || e.project !== project) return;
        if (e.page && (server.get(e.stage)?.revision ?? 0) <= e.page.revision) server.set(e.stage, e.page);
        if (!ready) return;
        if (e.stage === stage && e.key === key) {
            if (e.result === "conflict") showConflict(e.page);
            if (e.result === "pending") {
                info.textContent = "Profile save pending. Keep this browser available and retry when connected.";
                retry.hidden = false;
            }
            if (e.result === "saved") {
                revision = e.page.revision; retry.hidden = true;
                if (!draftHere().some(d => d.key === key)) {
                    info.textContent = savedLabel;
                    if (e.check) feedback.textContent = (e.page.complete ? "Checkpoint passed. " : "Try again. ") + explanation;
                    if (draftHere().length) adopt([]);
                }
            }
        } else if (e.stage === stage && !draftHere().length && e.page && e.result === "saved") {
            adopt([]);
        }
        markers();
    }
    changes.addEventListener("sync", sync);
    root.clearNotebookListener = () => changes.removeEventListener("sync", sync);
    async function load() {
        if (loading) return;
        loading = true; retry.hidden = true;
        try {
            await Promise.all(pending(child, project).map(d => flushOne(d)));
            const profile = await pages(child, project);
            if (!root.isConnected) return;
            adopt(profile);
            notes.disabled = false;
            root.dataset.ready = "true"; ready = true;
            void flush(child);
        } catch {
            info.textContent = "Your profile could not be loaded. Reconnect and try again.";
            retry.hidden = false;
        } finally { loading = false; }
    }
    retry.onclick = () => ready ? void flush(child) : void load();
    function resolve(useLocal) {
        if (!conflict) return;
        const cloud = conflict, old = key;
        const original = draftHere().find(d => d.key === old);
        if (useLocal) {
            writerKey = createKey(child, project, stage); key = writerKey; revision = cloud.revision;
            conflict = null;
            type(Boolean(original?.check));
        }
        discard(old);
        adopt([]);
        void flush(child);
    }
    find("[data-use-cloud]").onclick = () => resolve(false);
    find("[data-use-local]").onclick = () => resolve(true);
    await load();
}

export function unmount(root) { root?.clearNotebookListener?.(); }
