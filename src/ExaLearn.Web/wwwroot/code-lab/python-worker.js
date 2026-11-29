// Loaded after the bundled interpreter in a fresh worker for each program.
self.onmessage = async ({ data }) => {
    const lines = data.input === "" ? [] : data.input.replace(/\r\n?/g, "\n").split("\n");
    let nextLine = 0;
    let output = "";
    const write = text => {
        if (output.length + text.length > 12000) {
            throw new Sk.builtin.RuntimeError("Too much output. Try a smaller loop.");
        }
        output += text;
    };

    Sk.configure({
        __future__: Sk.python3,
        output: write,
        inputfunTakesPrompt: true,
        inputfun(prompt) {
            if (nextLine >= lines.length) {
                throw new Sk.builtin.ValueError("Add one line to Program input for each input() call.");
            }
            if (prompt && data.showPrompts) write(String(prompt));
            return lines[nextLine++];
        },
        read(path) {
            if (!Object.hasOwn(Sk.builtinFiles.files, path)) {
                throw new Sk.builtin.ImportError("This module is unavailable in Code Lab.");
            }
            return Sk.builtinFiles.files[path];
        },
        execLimit: 2200,
        yieldLimit: 60
    });
    try {
        await Sk.misceval.asyncToPromise(() => Sk.importMainWithBody("<stdin>", false, data.code, true));
        self.postMessage({ output });
    } catch (error) {
        self.postMessage({ output, error: String(error).slice(0, 800) });
    }
};
