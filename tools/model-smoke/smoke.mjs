// Exercise the same diagram, model and configuration the lesson seeder sends to the browser.
// node tools/model-smoke/smoke.mjs [model-file.js ...]
import { JSDOM } from 'jsdom';
import { execFileSync } from 'node:child_process';
import { readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..', '..', 'src', 'ExaLearn.Web');
const js = join(root, 'wwwroot', 'js');
const files = process.argv.slice(2).length ? process.argv.slice(2) : readdirSync(join(js, 'models')).map(f => join(js, 'models', f));

const dump = execFileSync('dotnet', ['run', '--project', root, '--no-launch-profile', '--', '--dump-models'],
  { encoding: 'utf8', maxBuffer: 10 * 1024 * 1024 });
const lessons = JSON.parse(dump.trimEnd().split('\n').at(-1));

const dom = new JSDOM('<!doctype html><body></body>', { runScripts: 'outside-only', pretendToBeVisual: true });
const { window } = dom;
window.matchMedia = () => ({ matches: true });           // reduced motion: tweens finish at once
const errors = [];
window.console.error = (...a) => errors.push(a.map(x => x?.stack || String(x)).join(' '));
window.addEventListener('error', e => errors.push(e.error?.stack || e.message));
window.eval(readFileSync(join(js, 'exalearn-models.js'), 'utf8'));
const registered = new Set();
for (const method of ['register', 'investigate']) {
  const register = window.ExaLearnModels[method];
  window.ExaLearnModels[method] = (key, factory) => { registered.add(key); register(key, factory); };
}
for (const f of files) {
  try { window.eval(readFileSync(f, 'utf8')); } catch (e) { errors.push(`${f}: ${e.stack}`); }
}

let failed = errors.length;
errors.forEach(message => console.error(message));
const exercised = new Set();
const fire = (node, type, init) => node.dispatchEvent(new window.Event(type, { bubbles: true, ...init }));
for (const lesson of lessons) {
  const before = errors.length;
  const template = window.document.createElement('template');
  template.innerHTML = lesson.Html;
  const host = template.content.firstElementChild;
  const key = host.dataset.model;
  if (process.argv.length > 2 && !registered.has(key)) continue;
  exercised.add(key);
  window.document.body.append(host);
  await new Promise(r => setTimeout(r, 20));
  const stillFallback = !host.querySelector('.lm-controls');
  for (let round = 0; round < 6 && !stillFallback; round++) {
    for (const node of [...host.querySelectorAll('button, [data-tap], [role="button"]')]) { if (node.isConnected && !node.disabled) fire(node, 'click'); }
    for (const input of [...host.querySelectorAll('input[type="range"]')]) {
      for (const v of [input.min, input.max, String((Number(input.min) + Number(input.max)) / 2 | 0)]) { input.value = v; fire(input, 'input'); }
    }
    for (const input of [...host.querySelectorAll('input[type="text"], input[type="number"]')]) { input.value = '7'; fire(input, 'input'); fire(input, 'change'); }
    await new Promise(r => setTimeout(r, 30));
  }
  const drawn = host.querySelectorAll('svg *').length;
  const problems = errors.slice(before);
  if (stillFallback) problems.push('the model did not mount (threw while building)');
  else if (drawn < 5) problems.push(`the model drew almost nothing (${drawn} SVG nodes)`);
  if (!host.querySelector('.lm-say')?.textContent) problems.push('no message under the model (ui.say was never called)');
  console.log(`${problems.length ? 'FAIL' : 'ok  '} ${lesson.Lesson} ${key}`);
  problems.forEach(p => console.log('     ' + p.split('\n').slice(0, 4).join('\n     ')));
  if (problems.length) failed++;
  host.remove();
}
for (const key of registered) if (!exercised.has(key)) { console.log(`FAIL ${key}: no lesson exercises this model`); failed++; }
console.log(failed ? `\n${failed} problem(s)` : `\nAll ${exercised.size} models passed`);
process.exit(failed ? 1 : 0);
