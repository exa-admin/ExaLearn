// The textarea handles input, selection and undo. Its clipped, inert mirror supplies colour and line numbers.
const tokens = /#[^\n]*|"""[\s\S]*?(?:"""|$)|'''[\s\S]*?(?:'''|$)|"(?:\\.|[^"\\\n])*"?|'(?:\\.|[^'\\\n])*'?|\b(?:False|None|True|and|as|assert|async|await|break|class|continue|def|del|elif|else|except|finally|for|from|global|if|import|in|is|lambda|nonlocal|not|or|pass|raise|return|try|while|with|yield)\b|\b\d+(?:\.\d+)?\b|\b[a-zA-Z_]\w*(?=\s*\()/g;

export function paintCode(element, code) {
    const fragment = document.createDocumentFragment();
    let end = 0;
    for (const match of code.matchAll(tokens)) {
        fragment.append(code.slice(end, match.index));
        const value = match[0];
        const token = document.createElement("span");
        const first = value[0];
        let kind = "keyword";
        if (first === "#") kind = "comment";
        else if (first === "'" || first === '"') kind = "string";
        else if (/\d/.test(first)) kind = "number";
        else if (/^\s*\(/.test(code.slice(match.index + value.length)) && !["if","for","while","return","not","in"].includes(value)) kind = "call";
        token.className = "cl-token-" + kind;
        token.textContent = value;
        fragment.append(token);
        end = match.index + value.length;
    }
    fragment.append(code.slice(end));
    element.replaceChildren(fragment);
}

export function attachEditor(root, editor) {
    const mirror = root.querySelector("[data-highlight]");
    const numbers = root.querySelector("[data-line-numbers]");
    const cursor = root.querySelector("[data-cursor]");
    let lines = 0;
    function synchroniseScroll() {
        mirror.style.transform = `translate(${-editor.scrollLeft}px, ${-editor.scrollTop}px)`;
        numbers.style.transform = `translateY(${-editor.scrollTop}px)`;
    }
    function position() {
        const before = editor.value.slice(0, editor.selectionDirection === "backward" ? editor.selectionStart : editor.selectionEnd);
        cursor.textContent = `Ln ${before.split("\n").length}, Col ${before.length - before.lastIndexOf("\n")}`;
    }
    function refresh() {
        paintCode(mirror, editor.value);
        const count = editor.value.split("\n").length;
        if (lines !== count) {
            numbers.textContent = Array.from({ length: count }, (_, i) => i + 1).join("\n");
            lines = count;
        }
        position();
        synchroniseScroll();
    }
    editor.addEventListener("scroll", synchroniseScroll);
    for (const event of ["selectionchange", "click", "keyup", "select"]) editor.addEventListener(event, position);
    return refresh;
}
