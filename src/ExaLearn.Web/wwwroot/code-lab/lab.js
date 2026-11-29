import { execute } from "./run-python.js";

const clean = output => output.replace(/\r\n?/g, "\n").replace(/\n$/, "");
const format = output => output || "(no output)";

export async function mount(root, lessons) {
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
    let sequence = [];
    let path = [];
    let groups = [];
    let activeYear;
    let index = 0;
    let running;
    const editor = get("code");
    const input = get("input");
    const buttons = (region, entries) => {
        region.replaceChildren(...entries.map(({ title, active, select }) => {
            const button = document.createElement("button");
            button.type = "button";
            button.textContent = title;
            button.setAttribute("aria-current", active ? "step" : "false");
            button.addEventListener("click", select);
            return button;
        }));
    };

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
        const lessonButtons = path.map((item, n) => ({
            title: `${n + 1}. ${item.title}${item.exercises.every(e => passed.has(e.id)) ? " ✓" : ""}`,
            active: item === lesson,
            select: () => {
                if (item === lesson) return;
                const next = item.exercises.find(e => !passed.has(e.id)) || item.exercises[0];
                select(sequence.findIndex(s => s.exercise === next));
            }
        }));
        for (const group of groups) {
            buttons(group.menu, lessonButtons.slice(group.start, group.end));
        }
        buttons(get("exercises"), lesson.exercises.map((item, n) => ({
            title: `Exercise ${n + 1}${passed.has(item.id) ? " ✓" : ""}`,
            active: item === exercise,
            select: () => { if (item !== exercise) select(sequence.findIndex(s => s.exercise === item)); }
        })));
        get("progress").max = sequence.length;
        const completed = sequence.filter(({ exercise }) => passed.has(exercise.id)).length;
        get("progress").value = completed;
        put("progress-text", `Year ${activeYear} · ${completed} of ${sequence.length} exercises complete`);
    }
    function controls(busy) {
        for (const name of ["run", "check", "run-example"]) get(name).disabled = busy;
        get("stop").hidden = !busy;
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
        put("example-code", lesson.example);
        put("example-input", lesson.exampleInput || "");
        get("example-input-group").hidden = !lesson.exampleInput;
        put("example-output", lesson.exampleOutput);
        get("example").open = false;
        get("hint").open = false;
        put("exercise-title", exercise.title);
        put("task", exercise.task);
        put("hint-text", exercise.hint);
        put("sample-input", exercise.cases[0].input || "(no input)");
        put("sample-output", format(exercise.cases[0].output));
        editor.value = drafts[exercise.id]?.code ?? exercise.starter;
        input.value = drafts[exercise.id]?.input ?? exercise.cases[0].input;
        get("result").hidden = true;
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
    function result(title, status, output, expected) {
        get("result").hidden = false;
        get("result").dataset.state = title === "Exercise complete" ? "passed" : expected !== undefined ? "retry" : "";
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
                    report(label, reply.error, actual || undefined);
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
            result("Exercise complete", `All ${cases.length} ${cases.length === 1 ? "check passed" : "checks passed"}.`);
            if (sequence.every(item => passed.has(item.exercise.id))) put("status", `You completed every exercise in Year ${activeYear}. Choose another learning year to continue.`);
            else get("next").hidden = false;
        } catch (error) {
            if (!controller.signal.aborted) report("Run interrupted", error.message || "Please try again.");
        } finally {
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
        get("result").hidden = true;
        save();
    }
    editor.addEventListener("input", onEdit);
    input.addEventListener("input", onEdit);
    // Keep Tab available for keyboard navigation. Carry forward Python indentation on Enter.
    editor.addEventListener("keydown", event => {
        if (event.key !== "Enter" || event.isComposing || event.shiftKey || event.ctrlKey || event.metaKey) return;
        const line = editor.value.slice(0, editor.selectionStart).split("\n").pop();
        const indent = line.match(/^ */)[0] + (line.trimEnd().endsWith(":") ? "    " : "");
        if (!indent) return;
        event.preventDefault();
        editor.setRangeText("\n" + indent, editor.selectionStart, editor.selectionEnd, "end");
        onEdit();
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
        get("exercise-title").scrollIntoView({ block: "center" });
        editor.focus({ preventScroll: true });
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
        const exercise = lesson.exercises.find(item => !passed.has(item.id)) ?? lesson.exercises[0];
        select(sequence.findIndex(item => item.exercise === exercise));
    };
    picker.replaceChildren(...years.map(value => new Option("Year " + value, value)));
    function showYear(value, savedExercise, requestedLesson) {
        activeYear = value;
        path = paths.get(value);
        groups = [];
        get("lessons").replaceChildren();
        lessonPicker.replaceChildren();
        for (const [n, lesson] of path.entries()) {
            const label = lesson.project || "Core lessons";
            let group = groups.at(-1);
            if (!group || group.label !== label) {
                const heading = document.createElement("h3");
                heading.textContent = label;
                const menu = document.createElement("div");
                menu.className = "lab-project-lessons";
                menu.setAttribute("role", "group");
                menu.setAttribute("aria-label", label);
                get("lessons").append(heading, menu);
                const options = document.createElement("optgroup");
                options.label = label;
                lessonPicker.append(options);
                group = { label, menu, options, start: n, end: n };
                groups.push(group);
            }
            group.end = n + 1;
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
