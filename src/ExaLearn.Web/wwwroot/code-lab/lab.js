import { attachEditor, paintCode } from "./editor-view.js";
import { execute } from "./run-python.js";

const clean = output => output.replace(/\r\n?/g, "\n").replace(/\n$/, "");
const format = output => output || "(no output)";

export async function mount(root, lessons, dotNetRef) {
    if (root.dataset.ready) return;
    lessons ??= (await import("./lessons.js")).lessons;
    const paths = new Map();
    // A family lesson without a year follows the built-in lesson it was placed before.
    let year = lessons.findLast(lesson => lesson.year)?.year ?? Number(root.dataset.year);
    for (const lesson of [...lessons].reverse()) {
        year = lesson.year ?? year;
        if (!paths.has(year)) paths.set(year, []);
        paths.get(year).unshift(lesson);
    }
    const years = [...paths.keys()].sort((a, b) => a - b);
    const allExercises = lessons.flatMap(lesson => lesson.exercises.map(exercise => ({ lesson, exercise })));
    const get = key => root.querySelector(`[data-${key}]`);
    const put = (key, text) => { get(key).textContent = text; };
    const storageKey = `exalearn.code-lab.v1.${root.dataset.childId}`;
    function stored(key) {
        try { return localStorage.getItem(storageKey + "." + key); } catch { return null; }
    }
    const drafts = {};
    const passed = new Set();
    for (const { exercise } of allExercises) {
        try { drafts[exercise.id] = JSON.parse(stored("draft." + exercise.id)); } catch { }
        if (stored("done." + exercise.id) === "1") passed.add(exercise.id);
    }
    // Sync server-saved Code Lab completions so progress persists across devices/sessions
    if (root.dataset.childId) {
        try {
            const resp = await fetch(`/api/code-lab-progress/${root.dataset.childId}`, { credentials: "same-origin", cache: "no-store" });
            if (resp.ok) {
                const serverDone = await resp.json();
                for (const id of serverDone) {
                    passed.add(id);
                    try { localStorage.setItem(storageKey + ".done." + id, "1"); } catch { }
                }
            }
        } catch { }
    }
    let sequence = [];
    let path = [];
    let groups = [];
    let activeYear;
    let index = 0;
    let running;
    const editor = get("code");
    const input = get("input");
    const refreshEditor = attachEditor(root, editor);
    function mobileView(editorVisible) {
        root.dataset.mobileView = editorVisible ? "editor" : "challenge";
        get("show-editor").setAttribute("aria-pressed", String(editorVisible));
        get("show-challenge").setAttribute("aria-pressed", String(!editorVisible));
    }
    function browseLesson(lesson) {
        if (sequence[index]?.lesson === lesson) return;
        const exercise = lesson.exercises.find(e => !passed.has(e.id)) ?? lesson.exercises[0];
        mobileView(false);
        select(sequence.findIndex(item => item.exercise === exercise));
    }
    function idleOutput() {
        result("Output", "Run your code to see its output.");
    }

    function store(key, value) {
        try { localStorage.setItem(storageKey + "." + key, value); }
        catch { put("save", "Browser storage is unavailable. Keep this page open to retain your work."); }
    }
    function save() {
        const id = sequence[index].exercise.id;
        drafts[id] = { code: editor.value, input: input.value };
        store("draft." + id, JSON.stringify(drafts[id]));
    }

    function navigation() {
        const { lesson, exercise } = sequence[index];
        get("lesson-picker").value = lesson.id;
        for (const group of groups) {
            for (const [n, button] of Array.from(group.menu.children).entries()) {
                const item = path[group.start + n];
                const complete = item.exercises.every(e => passed.has(e.id));
                button.setAttribute("aria-current", item === lesson ? "step" : "false");
                button.firstElementChild.textContent = complete ? "✓" : String(group.start + n + 1);
                button.setAttribute("aria-label", `${group.start + n + 1}. ${item.title}${complete ? ", complete" : ""}`);
                if (item === lesson) group.section.open = true;
            }
        }
        const exerciseMenu = get("exercises");
        if (exerciseMenu.dataset.lesson !== lesson.id) {
            exerciseMenu.dataset.lesson = lesson.id;
            exerciseMenu.replaceChildren(...lesson.exercises.map((item, n) => {
                const button = document.createElement("button");
                button.type = "button";
                button.textContent = n + 1;
                button.onclick = () => {
                    if (sequence[index].exercise !== item) select(sequence.findIndex(s => s.exercise === item));
                };
                return button;
            }));
        }
        for (const [n, button] of Array.from(exerciseMenu.children).entries()) {
            const item = lesson.exercises[n];
            button.setAttribute("aria-current", item === exercise ? "step" : "false");
            button.setAttribute("aria-label", `Exercise ${n + 1}: ${item.title}${passed.has(item.id) ? ", complete" : ""}`);
            button.title = item.title;
            button.dataset.complete = passed.has(item.id);
        }
        get("progress").max = sequence.length;
        const completed = sequence.filter(({ exercise }) => passed.has(exercise.id)).length;
        get("progress").value = completed;
        put("progress-text", `Year ${activeYear} · ${completed} of ${sequence.length} exercises complete`);
    }
    function controls(busy) {
        for (const name of ["run", "check", "run-example"]) get(name).disabled = busy;
        get("stop").hidden = !busy;
        get("run").hidden = busy;
    }
    function stop() {
        running?.abort();
        running = undefined;
        controls(false);
    }
    function select(next) {
        stop();
        index = next;
        const { lesson, exercise } = sequence[index];
        put("lesson-number", [`Year ${activeYear}`, lesson.project, `Lesson ${path.indexOf(lesson) + 1} of ${path.length}`].filter(Boolean).join(" · "));
        put("lesson-title", lesson.title);
        put("concept", lesson.concept);
        paintCode(get("example-code"), lesson.example);
        paintCode(get("example-snippet"), lesson.example.split("\n").slice(0, 3).join("\n"));
        put("example-lesson", lesson.title);
        put("example-input", lesson.exampleInput || "");
        get("example-input-group").hidden = !lesson.exampleInput;
        put("example-output", lesson.exampleOutput);
        if (get("example").open) get("example").close();
        get("hint").open = false;
        put("exercise-title", exercise.title);
        put("task", exercise.task);
        put("pocket-title", exercise.title);
        put("pocket-description", exercise.task);
        get("pocket-task").open = false;
        put("hint-text", exercise.hint);
        get("sample-input-group").hidden = !exercise.cases[0].input;
        put("sample-input", exercise.cases[0].input);
        put("sample-output", format(exercise.cases[0].output));
        editor.value = drafts[exercise.id]?.code ?? exercise.starter;
        input.value = drafts[exercise.id]?.input ?? exercise.cases[0].input;
        get("input-panel").open = Boolean(input.value || /\binput\s*\(/.test(editor.value));
        refreshEditor();
        idleOutput();
        put("save", passed.has(exercise.id) ? "Completed & saved to your profile ✓" : "Drafts saved on this device");
        get("example-result").hidden = true;
        navigation();
        store("current", exercise.id);
        store("current." + activeYear, exercise.id);
        const url = new URL(location.href);
        if (url.searchParams.has("lesson") && url.searchParams.get("lesson") !== lesson.id) {
            url.searchParams.set("lesson", lesson.id);
            history.replaceState(history.state, "", url);
        }
    }
    function result(title, status, output, expected, state = "") {
        get("result").hidden = false;
        get("result").dataset.state = title === "Exercise complete" ? "passed" : expected !== undefined ? "retry" : state;
        put("result-title", title);
        put("status", status);
        get("output").hidden = output === undefined;
        put("output", output === undefined ? "" : format(output));
        get("compare").hidden = expected === undefined;
        put("expected", expected === undefined ? "" : format(expected));
        get("next").hidden = true;
    }
    async function run(mode) {
        if (running) return;
        const controller = new AbortController();
        running = controller;
        controls(true);
        const { lesson, exercise } = sequence[index];
        const report = mode === "example" ? (title, message, output) => {
            get("example-result").hidden = false;
            put("example-status", message);
            get("example-actual").hidden = output === undefined;
            put("example-actual", output === undefined ? "" : format(output));
        } : result;
        const cancelExample = () => {
            controller.abort();
            get("example-result").hidden = true;
        };
        if (mode === "example") get("example").addEventListener("close", cancelExample);
        const code = mode === "example" ? lesson.example : editor.value;
        const cases = mode === "check" ? exercise.cases : [{ input: mode === "example" ? lesson.exampleInput || "" : input.value }];
        try {
            for (const [n, test] of cases.entries()) {
                const label = mode === "check" ? `Check ${n + 1} of ${cases.length}` : mode === "example" ? "Worked example output" : "Your output";
                report(label, "Running…");
                const reply = await execute(code, test.input, controller.signal, mode !== "check");
                if (controller.signal.aborted) return;
                const actual = clean(reply.output);
                if (reply.error) {
                    report(label, reply.error, actual || undefined, undefined, "error");
                    return;
                }
                if (mode !== "check") {
                    report(label, "Finished.", actual);
                    return;
                }
                if (actual !== test.output) {
                    const used = test.input ? `Input used: ${test.input.split("\n").join(", ")}.` : "This check uses no input.";
                    result("Try again", `${used} Compare your output below with the expected output.`, actual, test.output);
                    return;
                }
            }
            passed.add(exercise.id);
            store("done." + exercise.id, "1");
            save();
            navigation();
            let bonusText = "";
            if (root.dataset.childId) {
                try {
                    const syncResp = await fetch(`/api/code-lab-progress/${root.dataset.childId}`, {
                        method: "POST",
                        credentials: "same-origin",
                        headers: { "Content-Type": "application/json" },
                        body: JSON.stringify({
                            lessonId: lesson.id,
                            lessonTitle: lesson.title,
                            exerciseId: exercise.id,
                            exerciseTitle: exercise.title
                        })
                    });
                    if (syncResp.ok) {
                        put("save", "Completed & saved to your profile ✓");
                        const payload = await syncResp.json();
                        const pts = payload?.pointsAwarded ?? payload?.PointsAwarded ?? 0;
                        if (pts > 0) {
                            bonusText = ` +${pts} pts (£${(pts / 100).toFixed(2)}) added to your wallet!`;
                            if (dotNetRef) dotNetRef.invokeMethodAsync("NotifyWalletChanged").catch(() => {});
                        }
                    }
                } catch { }
            }
            const baseMsg = `All ${cases.length} ${cases.length === 1 ? "check passed" : "checks passed"}.${bonusText}`;
            result("Exercise complete", baseMsg);
            if (sequence.every(item => passed.has(item.exercise.id))) put("status", `You completed every exercise in Year ${activeYear}!${bonusText} Choose another learning year to continue.`);
            else get("next").hidden = false;
        } catch (error) {
            if (!controller.signal.aborted) report("Run interrupted", error.message || "Please try again.");
        } finally {
            if (mode === "example") get("example").removeEventListener("close", cancelExample);
            if (running === controller) {
                running = undefined;
                controls(false);
            }
        }
    }
    function onEdit() {
        if (running) {
            stop();
            get("example-result").hidden = true;
        }
        refreshEditor();
        idleOutput();
        save();
    }
    editor.addEventListener("input", onEdit);
    input.addEventListener("input", onEdit);
    // Keep Tab available for keyboard navigation. Carry forward Python indentation on Enter.
    editor.addEventListener("keydown", event => {
        if (event.key === "Enter" && (event.ctrlKey || event.metaKey) && !event.isComposing) {
            event.preventDefault();
            run("run");
            return;
        }
        if (event.key !== "Enter" || event.isComposing || event.shiftKey || event.ctrlKey || event.metaKey) return;
        const line = editor.value.slice(0, editor.selectionStart).split("\n").pop();
        const indent = line.match(/^ */)[0] + (line.trimEnd().endsWith(":") ? "    " : "");
        if (!indent) return;
        event.preventDefault();
        editor.setRangeText("\n" + indent, editor.selectionStart, editor.selectionEnd, "end");
        onEdit();
    });
    get("show-editor").onclick = () => mobileView(true);
    get("show-challenge").onclick = () => mobileView(false);
    get("start-coding").onclick = () => { mobileView(true); editor.focus(); };
    const exampleDialog = get("example");
    get("open-example").onclick = () => exampleDialog.showModal();
    get("close-example").onclick = () => exampleDialog.close();
    exampleDialog.addEventListener("click", event => {
        if (event.target !== exampleDialog) return;
        const bounds = exampleDialog.getBoundingClientRect();
        if (event.clientX < bounds.left || event.clientX > bounds.right || event.clientY < bounds.top || event.clientY > bounds.bottom) exampleDialog.close();
    });
    get("run").onclick = () => run("run");
    get("check").onclick = () => run("check");
    get("run-example").onclick = () => run("example");
    get("stop").onclick = () => {
        stop();
        get("example-result").hidden = true;
        result("Program stopped", "Edit your code or run it again.");
    };
    get("next").onclick = () => {
        const remaining = sequence.findIndex((item, n) => n > index && !passed.has(item.exercise.id));
        select(remaining >= 0 ? remaining : sequence.findIndex(item => !passed.has(item.exercise.id)));
        mobileView(false);
        get("exercise-title").tabIndex = -1;
        get("exercise-title").focus({ preventScroll: true });
        get("exercise-title").scrollIntoView({ block: "nearest" });
    };
    const observer = new MutationObserver(() => {
        if (!root.isConnected) {
            stop();
            observer.disconnect();
        }
    });
    observer.observe(document.body, { subtree: true, childList: true });
    const picker = get("year-picker");
    const lessonPicker = get("lesson-picker");
    lessonPicker.onchange = () => {
        const lesson = path.find(item => item.id === lessonPicker.value);
        browseLesson(lesson);
    };
    picker.replaceChildren(...years.map(value => new Option("Year " + value, value)));
    function showYear(value, savedExercise, requestedLesson) {
        mobileView(false);
        activeYear = value;
        path = paths.get(value);
        groups = [];
        get("lessons").replaceChildren();
        lessonPicker.replaceChildren();
        for (const [n, lesson] of path.entries()) {
            const label = lesson.project || "Core lessons";
            let group = groups.at(-1);
            if (!group || group.label !== label) {
                const section = document.createElement("details");
                const heading = document.createElement("summary");
                heading.textContent = label;
                const menu = document.createElement("div");
                menu.className = "cl-project-lessons";
                menu.setAttribute("role", "group");
                menu.setAttribute("aria-label", label);
                section.append(heading, menu);
                get("lessons").append(section);
                const options = document.createElement("optgroup");
                options.label = label;
                lessonPicker.append(options);
                group = { label, menu, section, options, start: n };
                groups.push(group);
            }
            const button = document.createElement("button");
            button.type = "button";
            const number = document.createElement("span");
            number.className = "cl-step";
            number.setAttribute("aria-hidden", "true");
            const title = document.createElement("span");
            title.textContent = lesson.title;
            button.append(number, title);
            button.onclick = () => browseLesson(lesson);
            group.menu.append(button);
            group.options.append(new Option(`${n + 1}. ${lesson.title}`, lesson.id));
        }
        sequence = path.flatMap(lesson => lesson.exercises.map(exercise => ({lesson, exercise})));
        picker.value = String(value);
        get("computing-link").href = "/courses?subject=COMP&year=" + value;
        const previous = sequence.findIndex(item => item.exercise.id === savedExercise);
        const unfinished = sequence.findIndex(item => !passed.has(item.exercise.id));
        const target = path.find(lesson => lesson.id === requestedLesson);
        if (target && sequence[previous]?.lesson !== target) {
            const exercise = target.exercises.find(item => !passed.has(item.id)) ?? target.exercises[0];
            select(sequence.findIndex(item => item.exercise === exercise));
        } else {
            select(previous >= 0 ? previous : Math.max(0, unfinished));
        }
    }
    picker.onchange = () => {
        const value = Number(picker.value);
        const url = new URL(location.href);
        url.searchParams.set("year", value);
        url.searchParams.delete("lesson");
        history.replaceState(history.state, "", url);
        showYear(value, stored("current." + value));
    };
    const requested = Number(new URL(location.href).searchParams.get("year"));
    const lastLesson = allExercises.find(item => item.exercise.id === stored("current"))?.lesson;
    const lastYear = years.find(value => paths.get(value).includes(lastLesson));
    const startYear = paths.has(requested) ? requested : lastYear ?? Number(root.dataset.year);
    const initialYear = paths.has(startYear) ? startYear : years[0];
    showYear(initialYear, stored("current." + initialYear) ?? stored("current"), new URL(location.href).searchParams.get("lesson"));
    get("workspace").hidden = false;
    root.dataset.ready = "true";
}
