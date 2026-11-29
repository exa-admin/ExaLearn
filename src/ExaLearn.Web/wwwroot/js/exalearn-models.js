// ExaLearn working models: small interactive diagrams a child can play with inside a lesson's
// diagram canvas. A lesson's diagram markup carries
//   <div class="lesson-model" data-model="key" data-config='{"json":true}'> ...static SVG... </div>
// and the model registered under that key replaces the static SVG when the page shows it. If a model
// is missing or fails, the static SVG stays, so a lesson never shows an empty canvas.
//
// A model is registered as:  ExaLearnModels.register('key', (ui, config) => { ... });
// and builds everything through `ui` (below). It must not touch anything outside its own host.
window.ExaLearnModels = (() => {
  const SVG_NS = 'http://www.w3.org/2000/svg';
  const registry = new Map();

  // The site's palette, so every model matches the static diagrams around it.
  const colors = {
    ink: '#0F172A', muted: '#64748B', line: '#CBD5E1', grid: '#E2E8F0', paper: '#FFFFFF',
    blue: '#2563EB', blueSoft: '#DBEAFE', blueDark: '#1D4ED8',
    teal: '#0D9488', tealSoft: '#CCFBF1', tealDark: '#0F766E',
    amber: '#D97706', amberSoft: '#FEF3C7', amberDark: '#B45309',
    violet: '#7C3AED', violetSoft: '#EDE9FE', violetDark: '#6D28D9',
    green: '#059669', greenSoft: '#ECFDF5', greenDark: '#047857',
    red: '#DC2626', redSoft: '#FEE2E2'
  };

  const reducedMotion = () => window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  function setAttrs(node, attrs) {
    for (const [k, v] of Object.entries(attrs || {})) {
      if (v === null || v === undefined || v === false) continue;
      if (k === 'text') node.textContent = v;
      else if (k === 'on') for (const [evt, fn] of Object.entries(v)) node.addEventListener(evt, fn);
      else node.setAttribute(k, v);
    }
    return node;
  }

  function makeUi(host, timers) {
    const diagram = host.querySelector('svg');
    host.textContent = '';
    const stage = document.createElement('div'); stage.className = 'lm-stage';
    const say = document.createElement('div'); say.className = 'lm-say'; say.setAttribute('aria-live', 'polite');
    const controls = document.createElement('div'); controls.className = 'lm-controls';
    host.append(stage, say, controls);

    const ui = {
      host, stage, colors, reducedMotion,
      // New investigations animate the labelled drawing that also works without JavaScript.
      diagram() { stage.append(diagram); return diagram; },

      /** HTML element. attrs: {text, on:{click}, ...attributes}; children appended. */
      h(tag, attrs, ...children) {
        const node = setAttrs(document.createElement(tag), attrs);
        node.append(...children.filter(c => c !== null && c !== undefined));
        return node;
      },
      /** SVG element, same shape as h(). */
      s(tag, attrs, ...children) {
        const node = setAttrs(document.createElementNS(SVG_NS, tag), attrs);
        node.append(...children.filter(c => c !== null && c !== undefined));
        return node;
      },
      /** An <svg class="diagram-svg"> appended to the stage. label is read by screen readers. */
      svg(width, height, label) {
        const svg = ui.s('svg', { viewBox: `0 0 ${width} ${height}`, class: 'diagram-svg', role: 'img', 'aria-label': label || 'Working model' });
        stage.append(svg);
        return svg;
      },
      /** Remove every child of a node (to redraw). */
      clear(node) { while (node.firstChild) node.removeChild(node.firstChild); return node; },

      /** The one-line message under the model. tone: 'good' | 'try' | undefined. */
      say(text, tone) {
        say.textContent = text || '';
        say.className = 'lm-say' + (tone === 'good' ? ' lm-good' : tone === 'try' ? ' lm-try' : '');
      },

      /** A button in the controls row. opts: {primary:true}. Returns the button. */
      button(label, onClick, opts) {
        const b = ui.h('button', { type: 'button', class: (opts && opts.primary) ? 'btn btn-primary btn-sm' : 'pill-btn', text: label, on: { click: onClick } });
        controls.append(b);
        return b;
      },
      /** A labelled slider in the controls row. onInput(valueAsNumber). Returns {input, set(v)}. */
      slider(label, min, max, value, step, onInput) {
        const out = ui.h('span', { class: 'lm-value tabular', text: String(value) });
        const input = ui.h('input', { type: 'range', min, max, step: step || 1, value, 'aria-label': label,
          on: { input: e => { out.textContent = e.target.value; onInput(Number(e.target.value)); } } });
        controls.append(ui.h('label', { class: 'lm-slider' }, ui.h('span', { text: label }), input, out));
        return { input, set(v) { input.value = v; out.textContent = String(v); } };
      },
      /** A row of choices where one is active (like tabs). onPick(value). Returns {set(value)}. */
      choices(options, active, onPick) {
        const buttons = options.map(o => {
          const value = typeof o === 'string' ? o : o.value, label = typeof o === 'string' ? o : o.label;
          return ui.h('button', { type: 'button', class: 'pill-btn' + (value === active ? ' active' : ''), text: label, 'data-value': value, 'aria-pressed': String(value === active),
            on: { click: () => { set(value); onPick(value); } } });
        });
        function set(value) {
          buttons.forEach(b => {
            const selected = b.getAttribute('data-value') === String(value);
            b.classList.toggle('active', selected);
            b.setAttribute('aria-pressed', String(selected));
          });
        }
        controls.append(ui.h('span', { class: 'lm-choices' }, ...buttons));
        return { set };
      },
      /** A short text label in the controls row. */
      label(text) { const l = ui.h('span', { class: 'lm-label', text }); controls.append(l); return l; },
      /** Start a new line of controls. */
      breakRow() { controls.append(ui.h('span', { class: 'lm-break' })); },

      /** Timers that stop by themselves when the lesson is closed. */
      every(ms, fn) { const id = setInterval(() => { if (!host.isConnected) clearInterval(id); else fn(); }, ms); timers.push(() => clearInterval(id)); return () => clearInterval(id); },
      after(ms, fn) { const id = setTimeout(() => { if (host.isConnected) fn(); }, ms); timers.push(() => clearTimeout(id)); return () => clearTimeout(id); },
      /** Animate t from 0 to 1 over ms (jumps to 1 when the reader prefers reduced motion). */
      tween(ms, onFrame, onDone) {
        if (reducedMotion()) { onFrame(1); if (onDone) onDone(); return; }
        const start = performance.now();
        const step = now => {
          if (!host.isConnected) return;
          const t = Math.min(1, (now - start) / ms);
          onFrame(t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2);
          if (t < 1) requestAnimationFrame(step); else if (onDone) onDone();
        };
        requestAnimationFrame(step);
      },
      /** Pick a random whole number from min to max. */
      random(min, max) { return Math.floor(Math.random() * (max - min + 1)) + min; },
      pick(list) { return list[Math.floor(Math.random() * list.length)]; },
      shuffle(list) { const a = list.slice(); for (let i = a.length - 1; i > 0; i--) { const j = Math.floor(Math.random() * (i + 1)); [a[i], a[j]] = [a[j], a[i]]; } return a; }
    };
    return ui;
  }

  function register(key, factory) {
    registry.set(key, factory);
    if (document.body) scan(document.body);
  }

  function investigate(key, build) {
    register(key, ui => {
      const svg = ui.diagram();
      const part = name => svg.querySelector(`[data-part="${name}"]`);
      const set = (name, attrs) => {
        const node = part(name);
        for (const [attr, value] of Object.entries(attrs)) node.setAttribute(attr, value);
      };
      const label = (name, text) => { part(name).textContent = text; };
      const move = (name, x, y) => set(name, { transform: `translate(${x} ${y})` });
      let generation = 0;
      const cancel = () => { generation++; };
      function play(ms, draw, done) {
        const run = ++generation;
        ui.tween(ms, t => { if (run === generation) draw(t); }, () => {
          if (run === generation && done) done();
        });
      }
      // Keep the diagram description in step with the visible outcome.
      function say(message, tone) {
        svg.setAttribute('aria-label', message);
        ui.say(message, tone);
      }
      build({ ui, svg, part, set, label, move, play, cancel, say });
    });
  }

  function mount(host) {
    if (host.dataset.mounted) return;
    const factory = registry.get(host.dataset.model);
    if (!factory) return;                       // not registered: the static diagram stays
    host.dataset.mounted = '1';
    const fallback = host.innerHTML;
    let config = {};
    try { config = host.dataset.config ? JSON.parse(host.dataset.config) : {}; } catch (e) { console.error('ExaLearn model config', host.dataset.model, e); }
    const timers = [];
    try {
      factory(makeUi(host, timers), config);
    } catch (e) {
      console.error('ExaLearn model failed', host.dataset.model, e);
      timers.forEach(stop => stop());
      host.innerHTML = fallback;                // the static diagram, as before
    }
  }

  function scan(root) {
    if (!root || root.nodeType !== 1) return;
    if (root.matches && root.matches('.lesson-model')) mount(root);
    if (root.querySelectorAll) root.querySelectorAll('.lesson-model').forEach(mount);
  }

  function start() {
    scan(document.body);
    new MutationObserver(records => records.forEach(r => r.addedNodes.forEach(scan))).observe(document.body, { childList: true, subtree: true });
  }

  return {
    register, investigate,
    start, colors
  };
})();

if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', () => window.ExaLearnModels.start());
else window.ExaLearnModels.start();
