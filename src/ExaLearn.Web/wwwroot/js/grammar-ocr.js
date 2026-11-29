import { getDocument, GlobalWorkerOptions } from "../lib/grammar-ocr/pdf.min.mjs";
import Tesseract from "../lib/grammar-ocr/tesseract.esm.min.js";

const assets = new URL("../lib/grammar-ocr/", import.meta.url);
GlobalWorkerOptions.workerSrc = new URL("pdf.worker.min.mjs", assets).href;

export async function openScanner(input) {
    const file = input.files?.[0];
    if (!file) throw new Error("Please choose the PDF again.");
    const loading = getDocument({
        data: await file.arrayBuffer(), isEvalSupported: false, useSystemFonts: true,
        useWasm: false, isOffscreenCanvasSupported: false, enableXfa: false
    });
    const doc = await loading.promise;
    let worker;
    try {
        worker = await Tesseract.createWorker("eng", 1, {
            workerPath: new URL("worker.min.js", assets).href, workerBlobURL: false,
            corePath: new URL("tesseract-core-lstm.js", assets).href,
            langPath: assets.href, gzip: true
        });
    } catch (error) {
        await doc.destroy();
        throw error;
    }
    return {
        async readPage(number) {
            const page = await doc.getPage(number);
            const base = page.getViewport({scale: 1});
            const scale = Math.min(2.5, 2100 / Math.max(base.width, base.height));
            const viewport = page.getViewport({scale});
            const canvas = document.createElement("canvas");
            canvas.width = Math.ceil(viewport.width);
            canvas.height = Math.ceil(viewport.height);
            try {
                await page.render({canvas, viewport}).promise;
                const result = await worker.recognize(canvas);
                return result.data.text.slice(0, 7000);
            } finally {
                canvas.width = canvas.height = 0;
                page.cleanup();
            }
        },
        async close() {
            await worker.terminate();
            await doc.destroy();
        }
    };
}
