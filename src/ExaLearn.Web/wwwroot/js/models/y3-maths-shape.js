// Year 3 working models: y3-maths-shape. Each is registered with ExaLearnModels.register(key, (ui, config) => { ... }).
//   y3-fraction-wall          shade two bars and see when fractions are equal (lesson Y3-M4 4.1)
//   y3-chocolate-fractions    add and take away pieces of a chocolate bar (lesson Y3-M4 4.2)
//   y3-fence-ruler            build a field and count its fence, or measure a ribbon (lesson Y3-M5 5.1)
//   y3-clock                  move the hands; read 12-hour and 24-hour times (lesson Y3-M5 5.2)
//   y3-angle-maker            open an angle and name it, or sort pairs of lines (lesson Y3-M6 6.1)
//   y3-pet-chart              fill a pictogram or bar chart and answer questions (lesson Y3-M6 6.2)
(() => {
  const M = window.ExaLearnModels;
  const keyTap = fn => e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } };
  // An SVG group a child can press: mouse, touch and keyboard.
  const tap = (ui, label, fn, ...children) =>
    ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label, on: { click: fn, keydown: keyTap(fn) } }, ...children);
  const whole = (v, min, max, fallback) => (Number.isInteger(v) && v >= min && v <= max) ? v : fallback;
  // A small button drawn inside the picture (26 high).
  const pad = (ui, label, aria, fn, x, y, w, stroke, ink) => tap(ui, aria, fn,
    ui.s('rect', { x, y, width: w, height: 26, rx: 7, fill: ui.colors.paper, stroke, 'stroke-width': 1.5 }),
    ui.s('text', { x: x + w / 2, y: y + 18, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: ink, text: label }));
  // A fraction written the school way: the top number over a line over the bottom number.
  const frac = (ui, x, y, n, d, fill, size) => {
    const s = size || 18;
    return ui.s('g', {},
      ui.s('text', { x, y: y - 4, 'text-anchor': 'middle', 'font-size': s, 'font-weight': 700, fill, text: n }),
      ui.s('line', { x1: x - s * 0.6, y1: y, x2: x + s * 0.6, y2: y, stroke: fill, 'stroke-width': 2 }),
      ui.s('text', { x, y: y + s, 'text-anchor': 'middle', 'font-size': s, 'font-weight': 700, fill, text: d }));
  };
  const showIf = (node, on) => { node.style.display = on ? '' : 'none'; };

  // ---------------------------------------------------------------------------------------------
  // y3-fraction-wall: shade two bars and see when two fractions cover the same amount.
  // config: { top: [1, 2], bottom: 4 }
  M.register('y3-fraction-wall', (ui, config) => {
    const c = ui.colors, sizes = [2, 3, 4, 5, 6, 8, 10, 12], X = 20, W = 300;
    const svg = ui.svg(400, 250, 'Two fraction bars to shade and compare');
    const t = Array.isArray(config.top) ? config.top : [1, 2];
    const bars = [
      { name: 'blue', d: sizes.includes(t[1]) ? t[1] : 2, n: 0, stroke: c.blue, ink: c.blueDark },
      { name: 'green', d: sizes.includes(config.bottom) ? config.bottom : 4, n: 0, stroke: c.teal, ink: c.tealDark }];
    bars[0].n = whole(t[0], 0, bars[0].d, 1);
    let task = false;
    const pairs = [];
    sizes.forEach(b => sizes.forEach(d => { if (b <= 6 && d > b && d % b === 0) pairs.push([b, d]); }));
    const same = () => bars[0].n * bars[1].d === bars[1].n * bars[0].d;
    const show = b => `${b.n}/${b.d}`;
    const locked = k => { if (task && k === 0) { ui.say('Keep the blue bar as it is. Change the green bar to match it.', 'try'); return true; } return false; };

    function shade(k, i) { if (locked(k)) return; const b = bars[k]; b.n = b.n === i + 1 ? i : i + 1; draw(); }
    function resize(k, by) {
      if (locked(k)) return;
      const b = bars[k], j = sizes.indexOf(b.d) + by;
      if (j < 0 || j >= sizes.length) { ui.say(by > 0 ? '12 pieces is the most this bar can have.' : '2 pieces is the fewest this bar can have.', 'try'); return; }
      b.d = sizes[j]; b.n = Math.min(b.n, b.d); draw();
    }

    function draw() {
      ui.clear(svg);
      const edge = X + W * bars[0].n / bars[0].d;
      bars.forEach((b, k) => {
        const y = 26 + k * 92, w = W / b.d;
        svg.append(ui.s('text', { x: X, y: y - 8, 'font-size': 12, 'font-weight': 700, fill: b.ink, text: `${k ? 'Green' : 'Blue'} bar: ${b.d} equal pieces. Tap to shade.` }));
        for (let i = 0; i < b.d; i++) svg.append(tap(ui, `${b.name} bar, piece ${i + 1} of ${b.d}`, () => shade(k, i),
          ui.s('rect', { x: X + i * w, y, width: w, height: 40, fill: i < b.n ? b.stroke : c.paper, stroke: b.ink, 'stroke-width': 1.5 })));
        svg.append(frac(ui, 362, y + 20, b.n, b.d, b.ink, 18),
          pad(ui, '−', `Fewer pieces in the ${b.name} bar`, () => resize(k, -1), X, y + 48, 40, b.stroke, b.ink),
          pad(ui, '+', `More pieces in the ${b.name} bar`, () => resize(k, 1), X + 46, y + 48, 40, b.stroke, b.ink),
          ui.s('text', { x: X + 96, y: y + 66, 'font-size': 11.5, fill: c.muted, text: 'Change the number of pieces' }));
      });
      [[20, 70], [114, 162]].forEach(([y1, y2]) => svg.append(ui.s('line', { x1: edge, y1, x2: edge, y2, stroke: c.red, 'stroke-width': 2, 'stroke-dasharray': '4 3', 'pointer-events': 'none' })));
      const ok = same() && bars[0].n > 0;
      svg.append(ui.s('rect', { x: 20, y: 204, width: 360, height: 36, rx: 8, fill: ok ? c.greenSoft : c.paper, stroke: ok ? c.green : c.line }),
        ui.s('text', { x: 200, y: 227, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: ok ? c.greenDark : c.ink,
          text: ok ? `${show(bars[0])} = ${show(bars[1])}   The same amount is shaded!` : `${show(bars[0])} and ${show(bars[1])} are not the same amount.` }));

      const fits = (bars[0].n * bars[1].d) % bars[0].d === 0;
      if (task && ok && bars[1].d === bars[0].d) ui.say('That is the very same fraction! Give the green bar a different number of pieces.', 'try');
      else if (task && ok) { ui.say(`Yes! ${show(bars[0])} = ${show(bars[1])}. ${bars[1].d > bars[0].d ? 'More pieces, but each piece is smaller.' : 'Fewer pieces, but each piece is bigger.'}`, 'good'); task = false; }
      else if (task && !fits) ui.say(`With ${bars[1].d} pieces, the red line falls in the middle of a piece. Try a different number of green pieces.`, 'try');
      else if (task && bars[1].n * bars[0].d > bars[0].n * bars[1].d) ui.say('Your green shading goes past the red line. Tap a green piece to shade less.', 'try');
      else if (task) ui.say(`Shade the green bar up to the red line. How many of its ${bars[1].d} pieces do you need?`);
      else if (ok) ui.say(`${show(bars[0])} = ${show(bars[1])}. Both bars are shaded up to the same red line.`, 'good');
      else ui.say('Shade both bars. When both shadings stop at the red line, the fractions are equal.');
    }

    ui.button('Give me one to try', () => {
      const [b, d] = ui.pick(pairs);
      bars[0].d = b; bars[0].n = ui.random(1, b - 1); bars[1].d = d; bars[1].n = 0; task = true; draw();
    }, { primary: true });
    ui.button('Clear the shading', () => { bars.forEach(b => { b.n = 0; }); task = false; draw(); });
    draw();
  });

  // ---------------------------------------------------------------------------------------------
  // y3-chocolate-fractions: add or take away pieces of a chocolate bar cut into equal parts.
  // config: { parts: 8, first: 3, second: 2, mode: 'add' }   mode: 'add' | 'take'
  M.register('y3-chocolate-fractions', (ui, config) => {
    const c = ui.colors, sizes = [4, 5, 6, 8, 10];
    const one = { 4: 'quarter', 5: 'fifth', 6: 'sixth', 8: 'eighth', 10: 'tenth' };
    const svg = ui.svg(400, 250, 'A chocolate bar for adding and taking away fractions');
    let d = sizes.includes(config.parts) ? config.parts : 8, mode = config.mode === 'take' ? 'take' : 'add';
    let a = whole(config.first, 0, d, 3), b = whole(config.second, 0, d, 2), target = null;
    const fix = () => { a = Math.min(a, d); b = mode === 'add' ? Math.min(b, d - a) : Math.min(b, a); };
    const total = () => mode === 'add' ? a + b : a - b;
    const name = n => `${n} ${one[d]}${n === 1 ? '' : 's'}`;
    fix();

    function change(row, by) {
      if (row === 0 && target !== null) { ui.say('Keep the blue pieces as they are. Change the other row.', 'try'); return; }
      if (row === 0) {
        const room = mode === 'add' ? d - b : d;
        if (a + by < 0) { ui.say('There are no blue pieces left to take off.', 'try'); return; }
        if (a + by > room) { ui.say(`The bar only has ${d} pieces. There is no room for more.`, 'try'); return; }
        a += by; if (mode === 'take') b = Math.min(b, a);
      } else {
        const most = mode === 'add' ? d - a : a;
        if (b + by < 0) { ui.say('That row is already at 0.', 'try'); return; }
        if (b + by > most) { ui.say(mode === 'add' ? `The bar only has ${d} pieces. There is no room for more.` : 'You cannot eat more pieces than you have!', 'try'); return; }
        b += by;
      }
      draw();
    }

    function draw() {
      ui.clear(svg);
      const w = 360 / d, sign = mode === 'add' ? '+' : '−';
      const solved = target !== null && total() === target, hidden = target !== null && !solved;
      svg.append(ui.s('text', { x: 200, y: 20, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.ink, text: `A chocolate bar cut into ${d} equal pieces: ${one[d]}s` }));
      for (let i = 0; i < d; i++) {
        const eaten = mode === 'take' && i < a && i >= a - b;
        const fill = eaten ? c.paper : i < a ? c.blue : (mode === 'add' && i < a + b) ? c.amber : c.grid;
        svg.append(ui.s('rect', { x: 20 + i * w, y: 30, width: w, height: 54, rx: 4, fill, stroke: eaten ? c.red : c.paper, 'stroke-width': 2, 'stroke-dasharray': eaten ? '4 3' : null }));
        if (eaten) svg.append(ui.s('text', { x: 20 + i * w + w / 2, y: 64, 'text-anchor': 'middle', 'font-size': 18, 'font-weight': 700, fill: c.red, text: '×' }));
      }
      const rows = [['Blue pieces you have', c.blue, c.blueDark, a],
        [mode === 'add' ? 'Orange pieces you add' : 'Pieces you eat', mode === 'add' ? c.amber : c.red, mode === 'add' ? c.amberDark : c.red, b]];
      rows.forEach(([label, stroke, ink, n], row) => {
        const y = 98 + row * 36;
        svg.append(ui.s('text', { x: 20, y: y + 18, 'font-size': 12.5, 'font-weight': 700, fill: ink, text: label }),
          pad(ui, '−', `${label}: one fewer`, () => change(row, -1), 200, y, 34, stroke, ink),
          ui.s('text', { x: 256, y: y + 19, 'text-anchor': 'middle', 'font-size': 16, 'font-weight': 700, fill: c.ink, text: n }),
          pad(ui, '+', `${label}: one more`, () => change(row, 1), 278, y, 34, stroke, ink));
      });
      svg.append(frac(ui, 120, 194, a, d, c.blueDark),
        ui.s('text', { x: 160, y: 201, 'text-anchor': 'middle', 'font-size': 22, 'font-weight': 700, fill: c.ink, text: sign }),
        frac(ui, 200, 194, hidden ? '?' : b, d, mode === 'add' ? c.amberDark : c.red),
        ui.s('text', { x: 240, y: 201, 'text-anchor': 'middle', 'font-size': 22, 'font-weight': 700, fill: c.ink, text: '=' }),
        frac(ui, 280, 194, hidden ? target : total(), d, hidden ? c.muted : c.greenDark),
        ui.s('text', { x: 200, y: 240, 'text-anchor': 'middle', 'font-size': 12.5, fill: c.muted, text: `${name(a)} ${sign} ${name(b)} = ${name(total())}` }));

      if (solved) { ui.say(`Yes! ${a}/${d} ${sign} ${b}/${d} = ${target}/${d}. The bottom number stays ${d}, because the pieces stay the same size.`, 'good'); target = null; }
      else if (hidden) {
        const over = mode === 'add' ? total() > target : total() < target;
        const job = mode === 'add' ? `${a}/${d} + ?/${d} = ${target}/${d}. Add orange pieces until the bar shows ${target}/${d}.`
          : `${a}/${d} − ?/${d} = ${target}/${d}. Eat pieces until ${target}/${d} is left.`;
        ui.say(over ? (mode === 'add' ? `Too many! You have ${total()}/${d}. Take one orange piece off.` : `You ate too many! Only ${total()}/${d} is left. Put one back.`) : job, over ? 'try' : undefined);
      }
      else if (mode === 'add' && total() === d) ui.say(`${a}/${d} + ${b}/${d} = ${d}/${d}. That is the whole bar: 1 whole!`, 'good');
      else ui.say(`${name(a)} ${sign} ${name(b)} = ${name(total())}. The pieces are still ${one[d]}s, so only the top number changes.`);
    }

    ui.choices([{ value: 'add', label: 'Add' }, { value: 'take', label: 'Take away' }], mode, v => { mode = v; target = null; fix(); draw(); });
    const parts = ui.choices(sizes.map(s => ({ value: String(s), label: `${s} pieces` })), String(d), v => { d = Number(v); target = null; fix(); draw(); });
    ui.breakRow();
    ui.button('Give me one to try', () => {
      d = ui.pick(sizes); parts.set(String(d));
      if (mode === 'add') { a = ui.random(1, d - 2); b = 0; target = ui.random(a + 1, d); }
      else { a = ui.random(3, d); b = 0; target = ui.random(1, a - 1); }
      draw();
    }, { primary: true });
    draw();
  });

  // ---------------------------------------------------------------------------------------------
  // y3-fence-ruler: build a rectangle field and count its fence (perimeter), or measure a ribbon in cm and mm.
  // config: { length: 5, width: 3, ribbon: 34 }   (length 1-10 cm, width 1-5 cm, ribbon 0-100 mm)
  M.register('y3-fence-ruler', (ui, config) => {
    const c = ui.colors, S = 24, X0 = 40, Y0 = 34;
    const svg = ui.svg(400, 220, 'A field to put a fence round, and a ruler to measure a ribbon');
    let mode = 'fence', w = whole(config.length, 1, 10, 5), h = whole(config.width, 1, 5, 3), mm = whole(config.ribbon, 0, 100, 34);
    let target = null, walked = 0, stopWalk = null;
    const P = () => 2 * (w + h);
    // The fence cut into 1 cm pieces, going round: along the top, down, along the bottom, up.
    const edges = () => {
      const list = [], x1 = X0 + w * S, y1 = Y0 + h * S;
      for (let i = 0; i < w; i++) list.push([X0 + i * S, Y0, X0 + (i + 1) * S, Y0]);
      for (let i = 0; i < h; i++) list.push([x1, Y0 + i * S, x1, Y0 + (i + 1) * S]);
      for (let i = 0; i < w; i++) list.push([x1 - i * S, y1, x1 - (i + 1) * S, y1]);
      for (let i = 0; i < h; i++) list.push([X0, y1 - i * S, X0, y1 - (i + 1) * S]);
      return list;
    };
    const halt = () => { if (stopWalk) stopWalk(); stopWalk = null; walked = 0; };

    function change(side, by) {
      halt();
      if (side === 'w' && (w + by < 1 || w + by > 10)) { ui.say(by > 0 ? 'The length can be 10 cm at most here.' : 'A side must be at least 1 cm.', 'try'); return; }
      if (side === 'h' && (h + by < 1 || h + by > 5)) { ui.say(by > 0 ? 'The width can be 5 cm at most here.' : 'A side must be at least 1 cm.', 'try'); return; }
      if (side === 'w') w += by;
      else if (side === 'h') h += by;
      else { const next = mm + by; if (next < 0 || next > 100) { ui.say(next < 0 ? 'The ribbon cannot be shorter than nothing!' : 'The ruler stops at 10 cm.', 'try'); return; } mm = next; }
      draw();
    }

    function drawFence() {
      for (let i = 0; i < w; i++) for (let j = 0; j < h; j++) svg.append(ui.s('rect', { x: X0 + i * S, y: Y0 + j * S, width: S, height: S, fill: c.greenSoft, stroke: c.grid }));
      const list = edges();
      list.forEach(([x1, y1, x2, y2], k) => svg.append(ui.s('line', { x1, y1, x2, y2, stroke: k < walked ? c.amber : c.amberDark, 'stroke-width': k < walked ? 5 : 2.5, 'stroke-linecap': 'round' })));
      if (walked) {
        const [, , x, y] = list[walked - 1];
        svg.append(ui.s('circle', { cx: x, cy: y, r: 10, fill: c.red }), ui.s('text', { x, y: y + 4, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: c.paper, text: walked }));
      }
      svg.append(ui.s('text', { x: X0 + w * S / 2, y: Y0 - 8, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: `${w} cm` }),
        ui.s('text', { x: X0 - 6, y: Y0 + h * S / 2 + 4, 'text-anchor': 'end', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: `${h} cm` }));
      [['Length', 'w', w, 30], ['Width', 'h', h, 92]].forEach(([label, side, v, y]) => svg.append(
        ui.s('text', { x: 340, y, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: label }),
        pad(ui, '−', `Make the ${label.toLowerCase()} 1 cm shorter`, () => change(side, -1), 296, y + 8, 28, c.teal, c.tealDark),
        ui.s('text', { x: 340, y: y + 26, 'text-anchor': 'middle', 'font-size': 15, 'font-weight': 700, fill: c.ink, text: v }),
        pad(ui, '+', `Make the ${label.toLowerCase()} 1 cm longer`, () => change(side, 1), 356, y + 8, 28, c.teal, c.tealDark)));
      svg.append(ui.s('text', { x: 338, y: 160, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: 'Square side: 1 cm' }),
        ui.s('rect', { x: 20, y: 178, width: 360, height: 32, rx: 7, fill: c.amberSoft, stroke: c.amber }),
        ui.s('text', { x: 200, y: 199, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.amberDark, text: `Fence: ${w} + ${h} + ${w} + ${h} = ${P()} cm` }));
    }

    function drawRuler() {
      const u = 3.6, cm = Math.floor(mm / 10), rest = mm % 10;
      svg.append(ui.s('text', { x: 20, y: 30, 'font-size': 12, 'font-weight': 700, fill: c.violetDark, text: 'Ribbon' }),
        ui.s('rect', { x: 20, y: 40, width: Math.max(mm * u, 0.1), height: 22, rx: 3, fill: c.violet }),
        ui.s('rect', { x: 20, y: 72, width: 360, height: 50, fill: c.amberSoft, stroke: c.amber }));
      for (let k = 0; k <= 100; k++) {
        const x = 20 + k * u, big = k % 10 === 0;
        svg.append(ui.s('line', { x1: x, y1: 72, x2: x, y2: 72 + (big ? 18 : k % 5 === 0 ? 12 : 7), stroke: c.ink, 'stroke-width': big ? 1.6 : 0.8 }));
        if (big) svg.append(ui.s('text', { x, y: 108, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: k / 10 }));
      }
      svg.append(ui.s('text', { x: 372, y: 119, 'text-anchor': 'end', 'font-size': 11, fill: c.amberDark, text: 'cm' }),
        ...[['−1 cm', -10, 'Make the ribbon 1 cm shorter', 20], ['−1 mm', -1, 'Make the ribbon 1 mm shorter', 106], ['+1 mm', 1, 'Make the ribbon 1 mm longer', 214], ['+1 cm', 10, 'Make the ribbon 1 cm longer', 300]]
          .map(([label, by, aria, x]) => pad(ui, label, aria, () => change('r', by), x, 134, 80, c.violet, c.violetDark)),
        ui.s('rect', { x: 20, y: 172, width: 360, height: 38, rx: 7, fill: c.violetSoft, stroke: c.violet }),
        ui.s('text', { x: 200, y: 196, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.violetDark, text: `Ribbon: ${cm} cm ${rest} mm = ${mm} mm` }));
    }

    function draw() {
      ui.clear(svg);
      if (mode === 'fence') drawFence(); else drawRuler();
      const cm = Math.floor(mm / 10), rest = mm % 10;
      if (walked) return;                       // the walk writes its own message
      if (target && mode === 'fence' && P() === target) { ui.say(`Yes! ${w} + ${h} + ${w} + ${h} = ${target} cm of fence all the way round.`, 'good'); target = null; }
      else if (target && mode === 'fence') ui.say(`Build a field with ${target} cm of fence all the way round. Your fence is ${P()} cm. ${P() > target ? 'Make a side shorter.' : 'Make a side longer.'}`, P() > target ? 'try' : undefined);
      else if (target && mm === target) { ui.say(`Yes! ${cm} cm ${rest} mm is ${mm} mm, because 1 cm is 10 mm.`, 'good'); target = null; }
      else if (target) ui.say(`Make the ribbon ${Math.floor(target / 10)} cm ${target % 10} mm long. Use the cm buttons first, then the mm buttons.`);
      else if (mode === 'fence') ui.say(`The perimeter is the length all the way round: ${P()} cm. Press Count round the edge.`);
      else ui.say(`Each small gap on the ruler is 1 mm. 10 of them make 1 cm. The ribbon is ${mm} mm long.`);
    }

    function walk() {
      if (mode !== 'fence') return;
      halt(); target = null; walked = 1; draw(); ui.say('1 cm...');
      stopWalk = ui.every(350, () => {
        if (walked >= P()) { const n = P(); halt(); draw(); ui.say(`You counted all the way round: ${n} cm. That is the perimeter!`, 'good'); return; }
        walked++; draw(); ui.say(`${walked} cm...`);
      });
    }

    ui.choices([{ value: 'fence', label: 'Fence round a field' }, { value: 'ruler', label: 'Measure a ribbon' }], mode,
      v => { halt(); mode = v; target = null; showIf(walkBtn, v === 'fence'); draw(); });
    ui.breakRow();
    ui.button('Give me one to try', () => {
      halt();
      if (mode === 'fence') target = ui.pick([8, 10, 12, 14, 16, 18, 20, 22, 24].filter(p => p !== P()));
      else { const old = mm; do { target = ui.random(12, 96); } while (target === old || target % 10 === 0); }
      draw();
    }, { primary: true });
    const walkBtn = ui.button('Count round the edge', walk);
    draw();
  });

  // ---------------------------------------------------------------------------------------------
  // y3-clock: move the hands of a clock and read the time in words, 12-hour and 24-hour.
  // config: { start: 985 }   (minutes after midnight, 0-1439; 985 is 16:25)
  M.register('y3-clock', (ui, config) => {
    const c = ui.colors, cx = 110, cy = 118, R = 98;
    const svg = ui.svg(400, 236, 'A clock with hands that move, and the same time in 12-hour and 24-hour form');
    let t = whole(config.start, 0, 1439, 985), target = null, ask = '';
    const two = n => String(n).padStart(2, '0');
    const h12 = h => (h % 12) || 12;
    const clock12 = m => `${h12(Math.floor(m / 60))}:${two(m % 60)} ${m < 720 ? 'am' : 'pm'}`;
    const clock24 = m => `${two(Math.floor(m / 60))}:${two(m % 60)}`;
    function words(m) {
      const h = Math.floor(m / 60), n = m % 60;
      if (n === 0) return `${h12(h)} o'clock`;
      if (n === 15) return `quarter past ${h12(h)}`;
      if (n === 30) return `half past ${h12(h)}`;
      if (n === 45) return `quarter to ${h12(h + 1)}`;
      if (n < 30) return `${n} minute${n === 1 ? '' : 's'} past ${h12(h)}`;
      return `${60 - n} minute${60 - n === 1 ? '' : 's'} to ${h12(h + 1)}`;
    }
    const part = m => m === 0 ? '(midnight)' : m === 720 ? '(midday)' : m < 300 ? 'at night' : m < 720 ? 'in the morning' : m < 1080 ? 'in the afternoon' : m < 1320 ? 'in the evening' : 'at night';
    const hand = (deg, len, width, stroke) => {
      const r = (deg - 90) * Math.PI / 180;
      return ui.s('line', { x1: cx, y1: cy, x2: cx + len * Math.cos(r), y2: cy + len * Math.sin(r), stroke, 'stroke-width': width, 'stroke-linecap': 'round' });
    };

    function draw() {
      ui.clear(svg);
      svg.append(ui.s('circle', { cx, cy, r: R, fill: c.paper, stroke: c.ink, 'stroke-width': 3 }));
      for (let k = 0; k < 60; k++) {
        const r = k * 6 * Math.PI / 180, big = k % 5 === 0, a = R - (big ? 10 : 5);
        svg.append(ui.s('line', { x1: cx + a * Math.sin(r), y1: cy - a * Math.cos(r), x2: cx + (R - 2) * Math.sin(r), y2: cy - (R - 2) * Math.cos(r), stroke: big ? c.ink : c.muted, 'stroke-width': big ? 2 : 1 }));
      }
      const m = t % 60, h = Math.floor(t / 60);
      // The long hand reaches the minute marks; the numbers sit on top so they stay readable.
      svg.append(hand((h % 12 + m / 60) * 30, 50, 6, c.ink), hand(m * 6, 86, 3.5, c.blue), ui.s('circle', { cx, cy, r: 5, fill: c.ink }));
      for (let n = 1; n <= 12; n++) {
        const r = n * 30 * Math.PI / 180;
        svg.append(ui.s('text', { x: cx + 74 * Math.sin(r), y: cy - 74 * Math.cos(r) + 5, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.ink, stroke: c.paper, 'stroke-width': 3, 'paint-order': 'stroke', text: n }));
      }
      const box = (y, label, value, fill, stroke, ink) => svg.append(
        ui.s('rect', { x: 236, y, width: 152, height: 56, rx: 8, fill, stroke }),
        ui.s('text', { x: 312, y: y + 17, 'text-anchor': 'middle', 'font-size': 11.5, 'font-weight': 700, fill: ink, text: label }),
        ui.s('text', { x: 312, y: y + 45, 'text-anchor': 'middle', 'font-size': 24, 'font-weight': 700, fill: c.ink, text: value }));
      box(14, '12-hour clock', clock12(t), c.blueSoft, c.blue, c.blueDark);
      box(78, '24-hour clock', clock24(t), c.violetSoft, c.violet, c.violetDark);
      svg.append(ui.s('text', { x: 312, y: 162, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.ink, text: words(t) }),
        ui.s('text', { x: 312, y: 182, 'text-anchor': 'middle', 'font-size': 12, fill: c.muted, text: part(t) }),
        ui.s('text', { x: 312, y: 214, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: 'Short hand: hours.' }),
        ui.s('text', { x: 312, y: 229, 'text-anchor': 'middle', 'font-size': 11, fill: c.blueDark, text: 'Long blue hand: minutes.' }));

      if (target !== null && t === target) { ui.say(`Yes! ${clock24(target)} is ${clock12(target)}: ${words(target)} ${part(target)}.`, 'good'); target = null; }
      else if (target !== null && t % 720 === target % 720) ui.say(`The hands are right! But it should be ${part(target).replace(/[()]/g, '')}. Press +1 hour 12 times to go round once more.`, 'try');
      else if (target !== null) ui.say(`Set the clock to ${ask}.`);
      else ui.say(`It is ${words(t)} ${part(t)}. Press the buttons to move the hands.`);
    }

    function move(by) { t = (t + by + 1440) % 1440; draw(); }

    ui.button('Give me one to try', () => {
      let m; do { m = ui.random(0, 287) * 5 + ui.pick([0, 0, 0, 1, 2, 3, 4]); } while (m === t);
      const kind = ui.random(0, 2);
      ask = kind === 0 ? `${clock24(m)} on the 24-hour clock` : kind === 1 ? clock12(m) : `${words(m)} ${part(m)}`;
      target = m; draw();
    }, { primary: true });
    ui.breakRow();
    [['−1 hour', -60], ['−5 minutes', -5], ['−1 minute', -1], ['+1 minute', 1], ['+5 minutes', 5], ['+1 hour', 60]].forEach(([label, by]) => ui.button(label, () => move(by)));
    draw();
  });

  // ---------------------------------------------------------------------------------------------
  // y3-angle-maker: open an angle and compare it with a right angle, or sort pairs of lines.
  // config: { angle: 60 }   (15 to 180, in steps of 15)
  M.register('y3-angle-maker', (ui, config) => {
    const c = ui.colors, vx = 170, vy = 196, L = 140;
    const svg = ui.svg(400, 230, 'An angle you can open and close, and pairs of lines to sort');
    const a0 = config.angle;
    let mode = 'angle', A = (Number.isInteger(a0) && a0 % 15 === 0 && a0 >= 15 && a0 <= 180) ? a0 : 60;
    let target = null, cards = [], lineTarget = null;
    const kinds = {
      acute: { name: 'an acute angle', note: 'smaller than a right angle' },
      right: { name: 'a right angle', note: 'a square corner, a quarter turn' },
      obtuse: { name: 'an obtuse angle', note: 'bigger than a right angle' },
      straight: { name: 'a straight line', note: 'two right angles, a half turn' } };
    const kindOf = a => a < 90 ? 'acute' : a === 90 ? 'right' : a < 180 ? 'obtuse' : 'straight';
    const pt = (deg, len) => [vx + len * Math.cos(deg * Math.PI / 180), vy - len * Math.sin(deg * Math.PI / 180)];
    const about = {
      parallel: 'These lines are parallel. They stay the same distance apart and never meet, like train tracks.',
      perpendicular: 'These lines are perpendicular. They meet at a right angle, like the corner of a book.',
      neither: 'These lines cross, but not at a right angle. They are not parallel or perpendicular.' };

    function turn(by) {
      if (A + by > 180) { ui.say('It is a straight line now. That is as wide as it opens.', 'try'); return; }
      if (A + by < 15) { ui.say('The arms are nearly closed. Open them wider.', 'try'); return; }
      A += by; draw(); talk();
    }
    function talk() {
      const k = kindOf(A);
      if (target && k === target) { ui.say(`Yes! That is ${kinds[k].name}: ${kinds[k].note}.`, 'good'); target = null; }
      else if (target) ui.say(`Make ${kinds[target].name}: ${kinds[target].note}. Use the orange square to check.`);
      else ui.say(`This is ${kinds[k].name}: ${kinds[k].note}.`);
    }

    function drawAngle() {
      const k = kindOf(A), [ex, ey] = pt(A, L), [ax, ay] = pt(A, 34);
      svg.append(ui.s('rect', { x: vx, y: vy - 46, width: 46, height: 46, fill: c.amberSoft, stroke: c.amber, 'stroke-dasharray': '4 3' }),
        ui.s('rect', { x: 250, y: 60, width: 14, height: 14, fill: c.amberSoft, stroke: c.amber, 'stroke-dasharray': '3 2' }),
        ui.s('text', { x: 270, y: 72, 'font-size': 11, fill: c.amberDark, text: 'right-angle checker' }),
        ui.s('line', { x1: vx, y1: vy, x2: vx + L, y2: vy, stroke: c.ink, 'stroke-width': 4, 'stroke-linecap': 'round' }),
        ui.s('line', { x1: vx, y1: vy, x2: ex, y2: ey, stroke: c.blue, 'stroke-width': 4, 'stroke-linecap': 'round' }),
        A === 90 ? ui.s('path', { d: `M ${vx + 16} ${vy} L ${vx + 16} ${vy - 16} L ${vx} ${vy - 16}`, fill: 'none', stroke: c.red, 'stroke-width': 2.5 })
          : ui.s('path', { d: `M ${vx + 34} ${vy} A 34 34 0 0 0 ${ax} ${ay}`, fill: 'none', stroke: c.red, 'stroke-width': 2.5 }),
        ui.s('circle', { cx: vx, cy: vy, r: 4, fill: c.ink }),
        ui.s('text', { x: 390, y: 30, 'text-anchor': 'end', 'font-size': 16, 'font-weight': 700, fill: c.greenDark, text: kinds[k].name.replace(/^an? /, '') }),
        ui.s('text', { x: 390, y: 48, 'text-anchor': 'end', 'font-size': 12, fill: c.muted, text: kinds[k].note }),
        pad(ui, 'Close a bit', 'Close the angle a bit', () => turn(-15), 14, 12, 92, c.blue, c.blueDark),
        pad(ui, 'Open wider', 'Open the angle wider', () => turn(15), 112, 12, 92, c.blue, c.blueDark));
    }

    function newCards() {
      cards = ui.shuffle(['parallel', 'perpendicular', 'neither']).map(type => ({ type, deg: ui.pick([0, 15, 30, 45, 60, 75, 90, 105, 120, 135, 150, 165]), end: ui.random(0, 1) === 1, seen: false, tilt: ui.pick([35, 50, 125, 140]) }));
    }
    function drawCard(card, i) {
      const cx = 70 + i * 130, cy = 112, r = card.deg * Math.PI / 180, u = [Math.cos(r), -Math.sin(r)], n = [Math.sin(r), Math.cos(r)];
      const seg = (p, d, half, stroke) => ui.s('line', { x1: p[0] - d[0] * half, y1: p[1] - d[1] * half, x2: p[0] + d[0] * half, y2: p[1] + d[1] * half, stroke, 'stroke-width': 3.5, 'stroke-linecap': 'round' });
      const kids = [ui.s('rect', { x: cx - 58, y: 40, width: 116, height: 146, rx: 10, fill: card.seen ? c.greenSoft : c.paper, stroke: card.seen ? c.green : c.line, 'stroke-width': 1.5 })];
      if (card.type === 'parallel') kids.push(seg([cx + n[0] * 18, cy + n[1] * 18], u, 35, c.blue), seg([cx - n[0] * 18, cy - n[1] * 18], u, 35, c.violet));
      else if (card.type === 'perpendicular') {
        const p = card.end ? [cx + u[0] * 35, cy + u[1] * 35] : [cx, cy], back = card.end ? [-u[0], -u[1]] : u;
        kids.push(seg([cx, cy], u, 35, c.blue), seg(p, n, 35, c.violet));
        if (card.seen) kids.push(ui.s('path', { d: `M ${p[0] + back[0] * 10} ${p[1] + back[1] * 10} L ${p[0] + back[0] * 10 + n[0] * 10} ${p[1] + back[1] * 10 + n[1] * 10} L ${p[0] + n[0] * 10} ${p[1] + n[1] * 10}`, fill: 'none', stroke: c.red, 'stroke-width': 2 }));
      } else {
        const r2 = (card.deg + card.tilt) * Math.PI / 180;
        kids.push(seg([cx, cy], u, 35, c.blue), seg([cx, cy], [Math.cos(r2), -Math.sin(r2)], 35, c.violet));
      }
      kids.push(ui.s('text', { x: cx, y: 176, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: card.seen ? c.greenDark : c.muted, text: card.seen ? (card.type === 'neither' ? 'just crossing' : card.type) : 'Tap me' }));
      svg.append(tap(ui, `Pair of lines number ${i + 1}`, () => pickCard(i), ...kids));
    }
    function pickCard(i) {
      const card = cards[i]; card.seen = true; draw();
      if (lineTarget && card.type === lineTarget) { ui.say(`Yes! ${about[card.type]}`, 'good'); lineTarget = null; draw(); }
      else if (lineTarget) ui.say(`Not that pair. ${about[card.type]} Look for lines that ${lineTarget === 'parallel' ? 'never meet' : 'meet at a square corner'}.`, 'try');
      else ui.say(about[card.type]);
    }

    function draw() {
      ui.clear(svg);
      if (mode === 'angle') { drawAngle(); return; }
      svg.append(ui.s('text', { x: 200, y: 24, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.ink, text: lineTarget ? `Tap the ${lineTarget} lines` : 'Tap a pair of lines to find out about it' }));
      cards.forEach(drawCard);
    }

    newCards();
    ui.choices([{ value: 'angle', label: 'Make an angle' }, { value: 'lines', label: 'Sort the lines' }], mode, v => {
      mode = v; target = null; lineTarget = null; draw();
      if (v === 'angle') talk(); else ui.say('Parallel lines never meet. Perpendicular lines meet at a right angle. Tap a pair.');
    });
    ui.button('Give me one to try', () => {
      if (mode === 'angle') { target = ui.pick(Object.keys(kinds).filter(k => k !== kindOf(A))); draw(); talk(); }
      else { newCards(); lineTarget = ui.pick(['parallel', 'perpendicular']); draw(); ui.say(`Find the ${lineTarget} lines. ${lineTarget === 'parallel' ? 'They never meet.' : 'They meet at a square corner.'}`); }
    }, { primary: true });
    draw(); talk();
  });

  // ---------------------------------------------------------------------------------------------
  // y3-pet-chart: fill in a pictogram or a bar chart by tapping, then answer questions about it.
  // config: { counts: [6, 4, 3, 5], view: 'pictogram' }   (each count 0 to 10; view 'pictogram' | 'bar')
  M.register('y3-pet-chart', (ui, config) => {
    const c = ui.colors, pets = ['Dogs', 'Cats', 'Fish', 'Rabbits'];
    const paint = [[c.blue, c.blueDark], [c.amber, c.amberDark], [c.teal, c.tealDark], [c.violet, c.violetDark]];
    const svg = ui.svg(400, 250, 'A pictogram and a bar chart of favourite pets');
    const given = config.counts;
    let counts = Array.isArray(given) && given.length === 4 && given.every(n => Number.isInteger(n) && n >= 0 && n <= 10) ? given.slice() : [6, 4, 3, 5];
    let view = config.view === 'bar' ? 'bar' : 'pictogram', goal = null, question = null;

    function change(i, by) {
      if (counts[i] + by > 10) { ui.say('This chart goes up to 10 votes.', 'try'); return; }
      if (counts[i] + by < 0) { ui.say(`${pets[i]} have no votes to take away.`, 'try'); return; }
      counts[i] += by; draw(); talk();
    }
    function talk() {
      if (goal) {
        const k = counts.findIndex((n, i) => n !== goal[i]);
        if (k < 0) { ui.say('Your chart matches the table. Great chart making!', 'good'); goal = null; draw(); return; }
        ui.say(`Make the chart match the table. Check the ${pets[k].toLowerCase()}: the table says ${goal[k]}.`);
      } else if (question) ui.say(question.text);
      else ui.say(view === 'pictogram' ? 'Each circle stands for 2 pets. Half a circle stands for 1. Tap + and − to change the chart.'
        : 'Read across from the top of a bar to the numbers on the side. Tap + and − to change a bar.');
    }

    function drawPictogram() {
      svg.append(ui.s('text', { x: 12, y: 22, 'font-size': 13, 'font-weight': 700, fill: c.ink, text: 'Our favourite pets' }));
      pets.forEach((pet, i) => {
        const cy = 56 + i * 42, full = Math.floor(counts[i] / 2);
        svg.append(ui.s('text', { x: 12, y: cy + 4, 'font-size': 12, 'font-weight': 700, fill: paint[i][1], text: pet }));
        for (let j = 0; j < full; j++) svg.append(ui.s('circle', { cx: 82 + j * 22, cy, r: 9, fill: paint[i][0] }));
        if (counts[i] % 2) svg.append(ui.s('path', { d: `M ${82 + full * 22} ${cy - 9} A 9 9 0 0 0 ${82 + full * 22} ${cy + 9} Z`, fill: paint[i][0] }));
        if (!question) svg.append(pad(ui, '−', `One fewer vote for ${pet.toLowerCase()}`, () => change(i, -1), 186, cy - 13, 26, paint[i][0], paint[i][1]),
          pad(ui, '+', `One more vote for ${pet.toLowerCase()}`, () => change(i, 1), 216, cy - 13, 26, paint[i][0], paint[i][1]));
      });
      svg.append(ui.s('text', { x: 12, y: 236, 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'Key:' }),
        ui.s('circle', { cx: 56, cy: 232, r: 8, fill: c.muted }), ui.s('text', { x: 70, y: 236, 'font-size': 12, fill: c.ink, text: '= 2 pets' }),
        ui.s('path', { d: 'M 146 224 A 8 8 0 0 0 146 240 Z', fill: c.muted }), ui.s('text', { x: 156, y: 236, 'font-size': 12, fill: c.ink, text: '= 1 pet' }));
    }

    function drawBars() {
      svg.append(ui.s('text', { x: 40, y: 22, 'font-size': 13, 'font-weight': 700, fill: c.ink, text: 'Our favourite pets (votes)' }));
      for (let v = 0; v <= 10; v += 2) svg.append(
        ui.s('line', { x1: 36, y1: 190 - v * 14, x2: 270, y2: 190 - v * 14, stroke: v ? c.grid : c.ink, 'stroke-width': v ? 1 : 2 }),
        ui.s('text', { x: 30, y: 194 - v * 14, 'text-anchor': 'end', 'font-size': 11, fill: c.muted, text: v }));
      svg.append(ui.s('line', { x1: 36, y1: 46, x2: 36, y2: 190, stroke: c.ink, 'stroke-width': 2 }));
      pets.forEach((pet, i) => {
        const cx = 75 + i * 55;
        svg.append(ui.s('rect', { x: cx - 17, y: 190 - counts[i] * 14, width: 34, height: counts[i] * 14, fill: paint[i][0] }),
          ui.s('text', { x: cx, y: 205, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: paint[i][1], text: pet }));
        if (!question) svg.append(pad(ui, '−', `One fewer vote for ${pet.toLowerCase()}`, () => change(i, -1), cx - 26, 212, 24, paint[i][0], paint[i][1]),
          pad(ui, '+', `One more vote for ${pet.toLowerCase()}`, () => change(i, 1), cx + 2, 212, 24, paint[i][0], paint[i][1]));
      });
    }

    function drawSide() {
      if (question) {
        svg.append(ui.s('text', { x: 338, y: 44, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'Tap your answer' }));
        question.options.forEach((o, k) => svg.append(tap(ui, `Answer ${o}`, () => answer(o),
          ui.s('rect', { x: 286, y: 56 + k * 40, width: 104, height: 32, rx: 8, fill: c.blueSoft, stroke: c.blue, 'stroke-width': 1.5 }),
          ui.s('text', { x: 338, y: 77 + k * 40, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.blueDark, text: o }))));
        return;
      }
      const rows = goal || counts;
      svg.append(ui.s('text', { x: 338, y: 22, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: goal ? 'Copy this table' : 'Our table' }),
        ui.s('rect', { x: 286, y: 30, width: 104, height: 24, fill: c.grid, stroke: c.line }),
        ui.s('text', { x: 292, y: 46, 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'Pet' }),
        ui.s('text', { x: 384, y: 46, 'text-anchor': 'end', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'Votes' }));
      pets.forEach((pet, i) => svg.append(
        ui.s('rect', { x: 286, y: 54 + i * 26, width: 104, height: 26, fill: c.paper, stroke: c.line }),
        ui.s('text', { x: 292, y: 72 + i * 26, 'font-size': 12, fill: paint[i][1], 'font-weight': 700, text: pet }),
        ui.s('text', { x: 384, y: 72 + i * 26, 'text-anchor': 'end', 'font-size': 13, 'font-weight': 700, fill: c.ink, text: rows[i] })));
    }

    function draw() { ui.clear(svg); if (view === 'pictogram') drawPictogram(); else drawBars(); drawSide(); }

    function answer(o) {
      if (!question) return;
      if (o === question.answer) { ui.say(`Yes! ${question.why}`, 'good'); question = null; draw(); }
      else ui.say(`Not quite. ${question.hint} ${question.text}`, 'try');
    }

    function ask() {
      goal = null; counts = ui.shuffle([1, 2, 3, 4, 5, 6, 7, 8, 9, 10]).slice(0, 4);
      const kind = ui.pick(['count', 'more', 'total', 'most']), i = ui.random(0, 3), lower = p => p.toLowerCase();
      let text, ans, wrong, why, hint;
      if (kind === 'count') {
        const n = counts[i]; ans = n; wrong = [Math.ceil(n / 2), n + 1, n - 1, n + 2];
        text = `How many children chose ${lower(pets[i])}?`; why = `${n} children chose ${lower(pets[i])}.`;
        hint = view === 'pictogram' ? 'Each whole circle is 2 and a half circle is 1.' : `Read across from the top of the ${lower(pets[i])} bar.`;
      } else if (kind === 'more') {
        let j = ui.random(0, 3); while (j === i) j = ui.random(0, 3);
        const [hi, lo] = counts[i] > counts[j] ? [i, j] : [j, i], d = counts[hi] - counts[lo];
        ans = d; wrong = [counts[hi] + counts[lo], counts[hi], d + 1, d - 1];
        text = `How many more children chose ${lower(pets[hi])} than ${lower(pets[lo])}?`; why = `${counts[hi]} − ${counts[lo]} = ${d}.`;
        hint = 'Find both numbers, then take the smaller one from the bigger one.';
      } else if (kind === 'total') {
        ans = counts.reduce((s, n) => s + n, 0); wrong = [ans + 1, ans - 1, ans + 2, ans - 2];
        text = 'How many children voted altogether?'; why = `${counts.join(' + ')} = ${ans}.`;
        hint = 'Find the number for each pet, then add all four together.';
      } else {
        const top = counts.indexOf(Math.max(...counts)); ans = pets[top]; wrong = pets.filter(p => p !== ans);
        text = 'Which pet got the most votes?'; why = `${pets[top]} got ${counts[top]} votes, the most.`;
        hint = view === 'pictogram' ? 'Look for the row with the most circles.' : 'Look for the tallest bar.';
      }
      const options = [ans];
      wrong.forEach(w => { if (options.length < 4 && !options.includes(w) && (typeof w === 'string' || w >= 0)) options.push(w); });
      while (options.length < 4) { const r = ui.random(1, 40); if (!options.includes(r)) options.push(r); }
      question = { text, answer: ans, options: ui.shuffle(options), why, hint };
    }

    ui.choices([{ value: 'pictogram', label: 'Pictogram' }, { value: 'bar', label: 'Bar chart' }], view, v => { view = v; draw(); talk(); });
    ui.breakRow();
    ui.button('Give me one to try', () => {
      if (ui.random(0, 1)) ask();
      else { question = null; goal = pets.map(() => ui.random(1, 10)); counts = [0, 0, 0, 0]; }
      draw(); talk();
    }, { primary: true });
    ui.button('Clear the chart', () => { question = null; counts = [0, 0, 0, 0]; draw(); talk(); });
    draw(); talk();
  });
})();
