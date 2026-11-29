let runtimeSource;
function loadRuntime() {
    if (!runtimeSource) {
        const files = ["vendor/skulpt-1.2.0.min.js", "vendor/skulpt-stdlib-1.2.0.js", "python-worker.js"];
        runtimeSource = Promise.all(files.map(async path => {
            const response = await fetch(new URL(path, import.meta.url));
            if (!response.ok) throw new Error("Python could not load. Please run your program again.");
            return response.text();
        })).then(parts => parts.join("\n;\n")).catch(error => {
            runtimeSource = undefined;
            throw error;
        });
    }
    return runtimeSource;
}

// This bootstrap runs inside an opaque-origin frame. Only the dedicated worker
// evaluates Python. The host owns the wall-clock limit, including for stuck code.
function startSandbox() {
    window.addEventListener("message", event => {
        if (event.source !== parent || !event.ports.length) return;
        const port = event.ports[0];
        let worker;
        try {
            const url = URL.createObjectURL(new Blob([event.data.runtime], { type: "text/javascript" }));
            worker = new Worker(url);
            worker.onmessage = ({ data }) => {
                worker.terminate();
                URL.revokeObjectURL(url);
                port.postMessage(data);
            };
            worker.onerror = () => {
                worker.terminate();
                port.postMessage({ output: "", error: "Python could not start. Try running the program again." });
            };
            worker.postMessage(event.data.program);
        } catch {
            worker?.terminate();
            port.postMessage({ output: "", error: "This browser could not start the Python worker." });
        }
    }, { once: true });
}

const frameDocument = `<!doctype html><meta http-equiv="Content-Security-Policy" content="default-src 'none'; script-src 'unsafe-inline' 'unsafe-eval' blob:; worker-src blob:; connect-src 'none'; base-uri 'none'; form-action 'none'"><script>(${startSandbox.toString()})()<\/script>`;

export async function execute(code, input, signal, showPrompts = false) {
    signal.throwIfAborted();
    const runtime = await loadRuntime();
    signal.throwIfAborted();
    return new Promise((resolve, reject) => {
        const frame = document.createElement("iframe");
        frame.hidden = true;
        frame.setAttribute("sandbox", "allow-scripts");
        frame.setAttribute("aria-hidden", "true");
        const { port1, port2 } = new MessageChannel();
        function cleanup() {
            clearTimeout(timer);
            signal.removeEventListener("abort", cancel);
            port1.close();
            port2.close();
            frame.remove();
        }
        function cancel() {
            cleanup();
            reject(new DOMException("Program stopped", "AbortError"));
        }
        function finish(output, error) {
            cleanup();
            resolve({ output, error });
        }
        const timer = setTimeout(() => finish("", "Time limit reached. Check when your loop stops and try again."), 5500);
        port1.onmessage = ({ data }) => {
            if (typeof data?.output !== "string" || (data.error != null && typeof data.error !== "string")) {
                finish("", "Python returned an unreadable result.");
            } else {
                finish(data.output.slice(0, 12000), data.error?.slice(0, 800));
            }
        };
        signal.addEventListener("abort", cancel, { once: true });
        frame.onload = () => {
            frame.contentWindow.postMessage({ runtime, program: { code, input, showPrompts } }, "*", [port2]);
        };
        frame.srcdoc = frameDocument;
        document.body.append(frame);
    });
}
