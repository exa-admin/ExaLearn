import { changes, changed, createKey, discard, flush, flushOne, pages, pending, queue, remoteConflict } from "./notebook-sync.js";

function mountCoinTray(root, notes, onEdit) {
    const tray = root.querySelector("[data-coin-tray]");
    if (!tray) return;
    const totalEl = tray.querySelector("[data-coin-total]");
    const pickedEl = tray.querySelector("[data-coin-picked]");
    let coins = [];
    const formatCoin = v => v === 100 ? "£1" : v + "p";
    const formatTotal = sum => sum >= 100 ? `£${(sum / 100).toFixed(2)} (${sum}p)` : `${sum}p`;
    function render() {
        const sum = coins.reduce((a, b) => a + b, 0);
        totalEl.textContent = "Total: " + formatTotal(sum);
        if (!coins.length) {
            pickedEl.innerHTML = '<span class="text-xs muted">No coins added yet.</span>';
            return;
        }
        pickedEl.replaceChildren(...coins.map((v, idx) => {
            const chip = document.createElement("button");
            chip.type = "button";
            chip.className = "coin-chip";
            chip.textContent = formatCoin(v) + " ×";
            chip.title = "Remove " + formatCoin(v);
            chip.onclick = () => { coins.splice(idx, 1); render(); };
            return chip;
        }));
    }
    for (const btn of tray.querySelectorAll("[data-add-coin]")) {
        btn.onclick = () => {
            if (coins.length < 30) { coins.push(Number(btn.dataset.addCoin)); render(); }
        };
    }
    tray.querySelector("[data-coin-undo]").onclick = () => { coins.pop(); render(); };
    tray.querySelector("[data-coin-clear]").onclick = () => { coins = []; render(); };
    tray.querySelector("[data-coin-copy]").onclick = () => {
        if (!coins.length) return;
        const sum = coins.reduce((a, b) => a + b, 0);
        const line = "Coins: " + coins.map(formatCoin).join(" + ") + " = " + formatTotal(sum);
        notes.value = notes.value.trim() ? notes.value.trimEnd() + "\n" + line : line;
        onEdit();
        notes.focus();
    };
    render();
}

function mountSketchPad(root, storageId) {
    const pad = root.querySelector("[data-sketch-pad]");
    if (!pad) return;
    const canvas = pad.querySelector("[data-sketch-canvas]");
    const ctx = canvas.getContext("2d");
    let drawing = false, colour = "#1e293b", erasing = false;

    try {
        const saved = localStorage.getItem(storageId);
        if (saved) {
            const img = new Image();
            img.onload = () => ctx.drawImage(img, 0, 0);
            img.src = saved;
        }
    } catch { }

    function saveDrawing() {
        try { localStorage.setItem(storageId, canvas.toDataURL("image/png")); } catch { }
    }
    function pos(e) {
        const rect = canvas.getBoundingClientRect();
        return {
            x: (e.clientX - rect.left) * (canvas.width / rect.width),
            y: (e.clientY - rect.top) * (canvas.height / rect.height)
        };
    }
    canvas.addEventListener("pointerdown", e => {
        drawing = true;
        canvas.setPointerCapture(e.pointerId);
        const p = pos(e);
        ctx.beginPath();
        ctx.moveTo(p.x, p.y);
        ctx.lineCap = "round";
        ctx.lineJoin = "round";
        ctx.lineWidth = erasing ? 18 : 3.5;
        ctx.globalCompositeOperation = erasing ? "destination-out" : "source-over";
        ctx.strokeStyle = colour;
        ctx.lineTo(p.x + 0.1, p.y + 0.1);
        ctx.stroke();
    });
    canvas.addEventListener("pointermove", e => {
        if (!drawing) return;
        const p = pos(e);
        ctx.lineTo(p.x, p.y);
        ctx.stroke();
    });
    const endDraw = () => {
        if (!drawing) return;
        drawing = false;
        ctx.closePath();
        saveDrawing();
    };
    canvas.addEventListener("pointerup", endDraw);
    canvas.addEventListener("pointercancel", endDraw);

    const swatches = [...pad.querySelectorAll("[data-colour]")];
    const eraserBtn = pad.querySelector("[data-sketch-eraser]");
    for (const sw of swatches) {
        sw.onclick = () => {
            colour = sw.dataset.colour;
            erasing = false;
            eraserBtn.setAttribute("aria-pressed", "false");
            for (const s of swatches) s.classList.toggle("active", s === sw);
        };
    }
    eraserBtn.onclick = () => {
        erasing = !erasing;
        eraserBtn.setAttribute("aria-pressed", String(erasing));
    };
    const gridBtn = pad.querySelector("[data-sketch-grid]");
    gridBtn.onclick = () => {
        const on = canvas.classList.toggle("show-grid");
        gridBtn.setAttribute("aria-pressed", String(on));
        gridBtn.textContent = on ? "Grid on" : "Grid off";
    };
    pad.querySelector("[data-sketch-clear]").onclick = () => {
        ctx.clearRect(0, 0, canvas.width, canvas.height);
        try { localStorage.removeItem(storageId); } catch { }
    };
}

export async function mount(root, explanation, dotNetRef) {
    if (!root?.isConnected || root.dataset.mounted) return;
    root.dataset.mounted = "true";
    const { child, project } = root.dataset;
    const stage = Number(root.dataset.stage);
    const totalStages = Number(root.dataset.total) || root.querySelectorAll("[data-step]").length;
    const find = selector => root.querySelector(selector);
    const notes = find("[data-notes]"), number = find("[data-number]"), checkpoint = find("[data-checkpoint]");
    const checkBtn = find("[data-check]");
    const radios = [...root.querySelectorAll("input[type=radio]")];
    const info = find("[data-save-note]"), feedback = find("[data-feedback]"), conflictBox = find("[data-conflict]");
    const retry = find("[data-retry]");
    const statusPill = find("[data-lesson-status]");
    const progressText = find("[data-project-progress]");
    const progressBar = find("[data-project-progress-bar]");
    const hintBox = find("[data-hint-box]"), hintText = find("[data-hint-text]");
    const completeCta = find("[data-complete-cta]"), completeHeading = find("[data-complete-heading]"), completeSub = find("[data-complete-sub]");
    const server = new Map();
    let writerKey = createKey(child, project, stage);
    let key = writerKey, revision = 0, conflict = null;
    let ready = false, loading = false, checking = false;
    const draftHere = () => pending(child, project, stage);
    const empty = () => ({ notes: "", answer: "", complete: false, revision: 0 });
    const savedLabel = "Draft saved to " + root.dataset.name + "’s profile (press Check my answer to finish).";
    const completedLabel = "Completed & saved to " + root.dataset.name + "’s profile.";

    if (hintText) hintText.textContent = explanation;

    function setFeedback(text, state) {
        feedback.textContent = text;
        if (state) feedback.dataset.state = state;
        else delete feedback.dataset.state;
    }

    function updateStatusUi() {
        let doneCount = 0;
        for (const el of root.querySelectorAll("[data-step]")) {
            const n = Number(el.dataset.step);
            const complete = Boolean(server.get(n)?.complete);
            if (complete) doneCount++;
            el.dataset.complete = complete ? "true" : "false";
            const marker = el.querySelector(".project-number");
            marker.textContent = complete ? "✓" : n;
            marker.setAttribute("aria-label", "Lesson " + n + (complete ? ", completed" : ""));
        }
        const pct = totalStages > 0 ? Math.round((doneCount / totalStages) * 100) : 0;
        if (progressText) progressText.textContent = `${doneCount} of ${totalStages} lessons completed`;
        if (progressBar) progressBar.style.width = `${pct}%`;

        const currentPage = server.get(stage);
        const isDone = Boolean(currentPage?.complete);
        const hasWork = Boolean(notes.value.trim() || (number ? number.value.trim() : radios.some(r => r.checked)));
        if (statusPill) {
            if (isDone) {
                statusPill.textContent = "✓ Completed";
                statusPill.className = "badge badge-success project-status-pill";
            } else if (hasWork) {
                statusPill.textContent = "In progress (not checked yet)";
                statusPill.className = "badge badge-warning project-status-pill";
            } else {
                statusPill.textContent = "Not started";
                statusPill.className = "badge badge-neutral project-status-pill";
            }
        }
        if (completeCta) {
            completeCta.hidden = !isDone;
            if (isDone) {
                if (doneCount >= totalStages) {
                    completeHeading.textContent = `🏆 Project complete! You finished all ${totalStages} lessons!`;
                    completeSub.textContent = "Awesome work — your progress is saved to your profile.";
                } else {
                    completeHeading.textContent = `✓ Lesson ${stage} complete!`;
                    completeSub.textContent = `${doneCount} of ${totalStages} lessons finished in this project. Ready for the next one?`;
                }
            }
        }
        for (const el of root.querySelectorAll("[data-previous]")) {
            const n = Number(el.dataset.previous);
            el.textContent = pending(child, project, n)[0]?.notes || server.get(n)?.notes || "No notes saved for this lesson yet.";
        }
    }

    function putFields(page) {
        notes.value = page.notes;
        if (number) number.value = page.answer;
        for (const r of radios) r.checked = r.value === page.answer;
        if (page.complete) {
            setFeedback("✓ Checkpoint passed! " + explanation, "passed");
            if (hintBox) { hintBox.hidden = true; hintBox.open = false; }
        } else {
            setFeedback("", "");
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
        const durable = changed(key, { notes: notes.value, answer, check, revision });
        if (!check && !server.get(stage)?.complete) setFeedback("", "");
        if (!conflict) {
            info.textContent = durable ? "Saving to profile…" : "Saving to profile… Keep this page open until saved.";
            queue(child);
        }
        updateStatusUi();
    }

    function edit() { type(false); }
    notes.oninput = edit;
    if (number) {
        number.oninput = edit;
        number.onkeydown = e => {
            if (e.key === "Enter") { e.preventDefault(); checkBtn.click(); }
        };
    }
    for (const radio of radios) radio.onchange = edit;

    checkBtn.onclick = () => {
        if (checking) return;
        const hasAnswer = number ? number.value.trim() : radios.some(r => r.checked);
        if (!hasAnswer) {
            setFeedback("Choose or type an answer above before checking.", "warn");
            (number || radios[0])?.focus();
            feedback.scrollIntoView({ behavior: "smooth", block: "nearest" });
            return;
        }
        checking = true;
        checkBtn.disabled = true;
        checkBtn.textContent = "Checking…";
        type(true);
        void flush(child);
    };

    function adopt(pagesByStage) {
        for (const page of pagesByStage) {
            if ((server.get(page.stage)?.revision ?? 0) <= page.revision) server.set(page.stage, page);
        }
        const page = server.get(stage) || empty(), drafts = draftHere();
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
            info.textContent = page.complete
                ? completedLabel
                : page.revision ? savedLabel : "Your work saves to " + root.dataset.name + "’s profile.";
        }
        updateStatusUi();
    }

    function sync(event) {
        if (!root.isConnected) { changes.removeEventListener("sync", sync); return; }
        const e = event.detail;
        if (e.child !== child || e.project !== project) return;
        if (e.page && (server.get(e.stage)?.revision ?? 0) <= e.page.revision) server.set(e.stage, e.page);
        if (!ready) return;
        if (e.stage === stage && e.key === key) {
            if (checking && (e.result === "conflict" || e.result === "pending" || (e.result === "saved" && e.check))) {
                checking = false;
                checkBtn.disabled = false;
                checkBtn.textContent = "Check my answer";
            }
            if (e.result === "conflict") showConflict(e.page);
            if (e.result === "pending") {
                info.textContent = "Profile save pending. Keep this browser available and retry when connected.";
                retry.hidden = false;
            }
            if (e.result === "saved") {
                revision = e.page.revision; retry.hidden = true;
                if (!draftHere().some(d => d.key === key)) {
                    info.textContent = e.page.complete ? completedLabel : savedLabel;
                    if (e.check) {
                        if (e.page.complete) {
                            const pts = e.page.pointsAwarded || 0;
                            const rewardNote = pts > 0 ? ` +${pts} pts (£${(pts / 100).toFixed(2)}) added to your wallet! ` : " ";
                            setFeedback("🎉 Lesson complete!" + rewardNote + explanation, "passed");
                            if (hintBox) { hintBox.hidden = true; hintBox.open = false; }
                            if (pts > 0 && dotNetRef) void dotNetRef.invokeMethodAsync("NotifyWalletChanged");
                        } else {
                            setFeedback("Not quite right yet — check the clue on the left and try again!", "retry");
                            if (hintBox) { hintBox.hidden = false; hintBox.open = false; }
                        }
                        feedback.scrollIntoView({ behavior: "smooth", block: "nearest" });
                    }
                    if (draftHere().length) adopt([]);
                }
            }
        } else if (e.stage === stage && !draftHere().length && e.page && e.result === "saved") {
            adopt([]);
        }
        updateStatusUi();
    }

    changes.addEventListener("sync", sync);
    root.clearNotebookListener = () => changes.removeEventListener("sync", sync);

    mountCoinTray(root, notes, edit);
    mountSketchPad(root, `exalearn.sketch.v1.${child}.${project}.${stage}`);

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
