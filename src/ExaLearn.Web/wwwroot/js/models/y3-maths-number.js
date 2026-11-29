// Year 3 working models: number (place value, comparing, column methods, times tables, division).
// Each is registered with ExaLearnModels.register(key, (ui, config) => { ... }).

// place-value-builder: build a 3-digit number from hundreds, tens and ones blocks.
// config: { start: 748, targets: [305, 462, 590] }
ExaLearnModels.register('place-value-builder', (ui, config) => {
  const c = ui.colors;
  const cols = [
    { name: 'Hundreds', unit: 100, fill: c.tealSoft, stroke: c.teal, ink: c.tealDark },
    { name: 'Tens', unit: 10, fill: c.amberSoft, stroke: c.amber, ink: c.amberDark },
    { name: 'Ones', unit: 1, fill: c.violetSoft, stroke: c.violet, ink: c.violetDark }
  ];
  const start = String(config.start ?? 748).padStart(3, '0').split('').map(Number);
  const digits = [start[0], start[1], start[2]];
  const targets = config.targets ?? [305, 462, 590];
  let target = null;

  const svg = ui.svg(400, 250, 'Place value builder: hundreds, tens and ones blocks');
  const value = () => digits[0] * 100 + digits[1] * 10 + digits[2];

  function change(i, by) {
    const next = digits[i] + by;
    if (next < 0 || next > 9) { ui.say(next > 9 ? 'A column holds 9 at most. Ten of them swap for 1 in the next column!' : 'That column is already empty.', 'try'); return; }
    digits[i] = next;
    draw();
  }

  function draw() {
    ui.clear(svg);
    cols.forEach((col, i) => {
      const x = 20 + i * 124;
      svg.append(
        ui.s('rect', { x, y: 8, width: 112, height: 26, rx: 5, fill: col.fill, stroke: col.stroke }),
        ui.s('text', { x: x + 56, y: 26, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: col.ink, text: col.name }),
        ui.s('rect', { x, y: 34, width: 112, height: 132, fill: c.paper, stroke: c.line }));
      // The blocks: a hundred is a square, a ten is a rod, a one is a small cube.
      for (let n = 0; n < digits[i]; n++) {
        if (i === 0) svg.append(ui.s('rect', { x: x + 8 + (n % 3) * 33, y: 42 + Math.floor(n / 3) * 40, width: 28, height: 34, rx: 3, fill: col.fill, stroke: col.stroke }));
        if (i === 1) svg.append(ui.s('rect', { x: x + 9 + n * 10.6, y: 44, width: 7, height: 110, rx: 2, fill: col.fill, stroke: col.stroke }));
        if (i === 2) svg.append(ui.s('rect', { x: x + 14 + (n % 3) * 30, y: 46 + Math.floor(n / 3) * 38, width: 18, height: 18, rx: 3, fill: col.fill, stroke: col.stroke }));
      }
      const tap = (label, by, bx) => ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': `${by > 0 ? 'Add' : 'Take away'} one ${col.name.toLowerCase().slice(0, -1)}`,
          on: { click: () => change(i, by), keydown: e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); change(i, by); } } } },
        ui.s('rect', { x: bx, y: 172, width: 30, height: 24, rx: 6, fill: c.paper, stroke: col.stroke, 'stroke-width': 1.5 }),
        ui.s('text', { x: bx + 15, y: 189, 'text-anchor': 'middle', 'font-size': 16, 'font-weight': 700, fill: col.ink, text: label }));
      svg.append(tap('−', -1, x + 6), tap('+', 1, x + 76),
        ui.s('text', { x: x + 56, y: 191, 'text-anchor': 'middle', 'font-size': 20, 'font-weight': 700, fill: c.ink, text: digits[i] }));
    });
    svg.append(
      ui.s('rect', { x: 20, y: 208, width: 360, height: 32, rx: 6, fill: c.greenSoft, stroke: c.green }),
      ui.s('text', { x: 200, y: 229, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.greenDark,
        text: `${value()} = ${digits[0] * 100} + ${digits[1] * 10} + ${digits[2]}` }));

    if (target !== null && value() === target) { ui.say(`You made ${target}! Brilliant building.`, 'good'); target = null; }
    else if (target !== null) ui.say(`Can you make ${target}? Use the + and − buttons.`);
    else ui.say(`${digits[0]} hundreds, ${digits[1]} tens and ${digits[2]} ones make ${value()}.`);
  }

  ui.button('Give me a number to make', () => { target = ui.pick(targets.filter(t => t !== value())); draw(); }, { primary: true });
  ui.button('Clear the blocks', () => { digits.fill(0); target = null; draw(); });
  draw();
});

// The models below share a few drawing helpers, kept private to this file.
(() => {
  const keyTap = fn => e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } };
  // An SVG group a child can press: mouse, touch and keyboard.
  const tap = (ui, label, fn, ...children) =>
    ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label, on: { click: fn, keydown: keyTap(fn) } }, ...children);
  const digitsOf = n => String(n).padStart(3, '0').split('').map(Number);
  const whole = (v, min, max, fallback) => (Number.isInteger(v) && v >= min && v <= max) ? v : fallback;
  const placeCols = c => [
    { name: 'hundreds', one: 'hundred', letter: 'H', fill: c.tealSoft, stroke: c.teal, ink: c.tealDark },
    { name: 'tens', one: 'ten', letter: 'T', fill: c.amberSoft, stroke: c.amber, ink: c.amberDark },
    { name: 'ones', one: 'one', letter: 'O', fill: c.violetSoft, stroke: c.violet, ink: c.violetDark }
  ];

  // One column of blocks (i: 0 hundreds squares, 1 tens rods, 2 ones cubes). look(n) gives 'hi' | 'gone' | undefined.
  function blockColumn(ui, svg, col, i, count, active, look) {
    const c = ui.colors, x = 138 + i * 86;
    svg.append(
      ui.s('rect', { x, y: 10, width: 80, height: 22, rx: 5, fill: col.fill, stroke: col.stroke }),
      ui.s('text', { x: x + 40, y: 26, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: col.ink, text: col.name[0].toUpperCase() + col.name.slice(1) }),
      ui.s('rect', { x, y: 32, width: 80, height: 150, fill: c.paper, stroke: active ? c.blue : c.line, 'stroke-width': active ? 2.5 : 1 }));
    for (let n = 0; n < count; n++) {
      const kind = look ? look(n) : undefined;
      const paint = kind === 'hi' ? { fill: c.greenSoft, stroke: c.green, 'stroke-width': 1.6 }
        : kind === 'gone' ? { fill: c.paper, stroke: c.line, 'stroke-dasharray': '2 2' } : { fill: col.fill, stroke: col.stroke };
      const box = i === 0 ? { x: x + 6 + (n % 3) * 24, y: 40 + Math.floor(n / 3) * 24, width: 20, height: 20, rx: 3 }
        : i === 1 ? { x: x + 5 + (n % 10) * 7.2, y: 40 + Math.floor(n / 10) * 70, width: 5, height: 62, rx: 1.5 }
        : { x: x + 6 + (n % 5) * 14.4, y: 40 + Math.floor(n / 5) * 15, width: 11, height: 11, rx: 2 };
      svg.append(ui.s('rect', { ...box, ...paint }));
    }
    svg.append(ui.s('text', { x: x + 40, y: 200, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: active ? c.blueDark : c.muted,
      text: `${count} ${count === 1 ? col.one : col.name}` }));
  }

  // The written sum on the left: rows of digits under H T O, with a sign and an answer row.
  function writtenSum(ui, svg, cols, sign, top, bottom, answer, active) {
    const c = ui.colors, xs = [44, 74, 104];
    if (active >= 0) svg.append(ui.s('rect', { x: xs[active] - 14, y: 34, width: 28, height: 132, rx: 6, fill: c.blueSoft }));
    cols.forEach((col, i) => svg.append(ui.s('text', { x: xs[i], y: 26, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: col.ink, text: col.letter })));
    const row = (vals, y, fill) => vals.forEach((v, i) => { if (v !== null && v !== undefined) svg.append(ui.s('text', { x: xs[i], y, 'text-anchor': 'middle', 'font-size': 22, 'font-weight': 700, fill, text: v })); });
    row(top, 76, c.ink); row(bottom, 108, c.ink); row(answer, 152, c.greenDark);
    svg.append(
      ui.s('text', { x: 14, y: 108, 'text-anchor': 'middle', 'font-size': 22, 'font-weight': 700, fill: c.ink, text: sign }),
      ui.s('line', { x1: 6, y1: 120, x2: 122, y2: 120, stroke: c.ink, 'stroke-width': 2 }));
    return xs;
  }

  // y3-number-line-frog: skip-count along a number line in 4s, 8s, 50s or 100s, or compare two numbers.
  // config: { step: 8, pair: [485, 458] }
  ExaLearnModels.register('y3-number-line-frog', (ui, config) => {
    const c = ui.colors, steps = [4, 8, 50, 100];
    const svg = ui.svg(400, 236, 'Number line with a jumping frog, and two numbers to compare');
    let mode = 'frog', step = steps.includes(config.step) ? config.step : 8, pos = 0, seen = 0, target = null;
    const startPair = Array.isArray(config.pair) && config.pair.length === 2 && config.pair.every(n => Number.isInteger(n) && n >= 100 && n <= 999) && config.pair[0] !== config.pair[1] ? config.pair : [485, 458];
    let pair = startPair.slice(), wantBigger = true, solved = false;
    const tickX = k => 30 + k * 34;

    function hop(by) {
      const next = pos + by;
      if (next < 0 || next > 10) { ui.say(next < 0 ? 'The frog is back at 0. Hop on!' : 'That is the end of this line. Hop back, or pick a new count.', 'try'); return; }
      const from = tickX(pos); pos = next; seen = Math.max(seen, pos);
      draw();
      const frog = svg.querySelector('[data-frog]');
      ui.tween(350, t => frog.setAttribute('transform', `translate(${(from - tickX(pos)) * (1 - t)} ${-Math.sin(Math.PI * t) * 20})`));
    }

    function drawFrog() {
      svg.append(ui.s('text', { x: 20, y: 24, 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'Count in:' }));
      steps.forEach((s, k) => svg.append(tap(ui, `Count in ${s}s`, () => { step = s; pos = 0; seen = 0; target = null; draw(); },
        ui.s('rect', { x: 88 + k * 58, y: 6, width: 50, height: 28, rx: 14, fill: s === step ? c.blue : c.paper, stroke: c.blue, 'stroke-width': 1.5 }),
        ui.s('text', { x: 113 + k * 58, y: 25, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: s === step ? c.paper : c.blueDark, text: `${s}s` }))));
      svg.append(ui.s('line', { x1: 22, y1: 130, x2: 378, y2: 130, stroke: c.ink, 'stroke-width': 2 }));
      for (let k = 0; k <= 10; k++) {
        const known = k <= seen;
        svg.append(
          ui.s('line', { x1: tickX(k), y1: 123, x2: tickX(k), y2: 137, stroke: c.ink, 'stroke-width': 2 }),
          ui.s('text', { x: tickX(k), y: 154, 'text-anchor': 'middle', 'font-size': 11.5, 'font-weight': 700, fill: known ? (k === pos ? c.greenDark : c.ink) : c.muted, text: known ? k * step : '?' }));
        if (k < pos) svg.append(
          ui.s('path', { d: `M ${tickX(k)} 122 Q ${tickX(k) + 17} 84 ${tickX(k + 1)} 122`, fill: 'none', stroke: c.teal, 'stroke-width': 2 }),
          ui.s('text', { x: tickX(k) + 17, y: 94, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: c.tealDark, text: `+${step}` }));
      }
      svg.append(ui.s('g', { 'data-frog': 1 },
        ui.s('ellipse', { cx: tickX(pos), cy: 116, rx: 11, ry: 8, fill: c.green, stroke: c.greenDark }),
        ui.s('circle', { cx: tickX(pos) - 5, cy: 108, r: 3.5, fill: c.paper, stroke: c.greenDark }),
        ui.s('circle', { cx: tickX(pos) + 5, cy: 108, r: 3.5, fill: c.paper, stroke: c.greenDark }),
        ui.s('circle', { cx: tickX(pos) - 5, cy: 108, r: 1.3, fill: c.ink }), ui.s('circle', { cx: tickX(pos) + 5, cy: 108, r: 1.3, fill: c.ink })));
      const pad = (label, aria, by, x) => tap(ui, aria, () => hop(by),
        ui.s('rect', { x, y: 176, width: 130, height: 34, rx: 8, fill: c.tealSoft, stroke: c.teal, 'stroke-width': 1.5 }),
        ui.s('text', { x: x + 65, y: 198, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.tealDark, text: label }));
      svg.append(pad('◀ Hop back', `Hop back ${step}`, -1, 56), pad('Hop on ▶', `Hop on ${step}`, 1, 214));
      const counted = Array.from({ length: pos }, (_, k) => (k + 1) * step).join(', ');
      if (target !== null && pos * step === target) { ui.say(`You counted ${counted}. ${pos} hops of ${step} make ${target}!`, 'good'); target = null; }
      else if (target !== null) ui.say(`Hop the frog to ${target}, counting in ${step}s. Say each number as you land.`);
      else if (pos === 0) ui.say(`The frog counts in ${step}s. What comes next? Guess, then hop to see.`);
      else ui.say(`${pos} ${pos === 1 ? 'hop' : 'hops'} of ${step}: ${counted}. What comes next?`);
    }

    function firstDifference() {
      const a = digitsOf(pair[0]), b = digitsOf(pair[1]), names = ['hundreds', 'tens', 'ones'];
      const i = a.findIndex((d, k) => d !== b[k]);
      const same = i === 0 ? 'Look at the hundreds first.' : i === 1 ? `Both have ${a[0]} ${a[0] === 1 ? 'hundred' : 'hundreds'}, so look at the tens.` : 'The hundreds and tens match, so look at the ones.';
      const more = Math.max(a[i], b[i]);
      return { same, name: names[i], more: `${more} ${more === 1 ? names[i].slice(0, -1) + ' is' : names[i] + ' are'}`, fewer: Math.min(a[i], b[i]) };
    }

    function choose(k) {
      if (solved) return;
      const right = wantBigger ? pair[k] === Math.max(...pair) : pair[k] === Math.min(...pair);
      const d = firstDifference();
      if (!right) { ui.say(`Not yet. ${d.same} Which number has ${wantBigger ? 'more' : 'fewer'} ${d.name}?`, 'try'); return; }
      solved = true; draw();
    }

    function drawCompare() {
      const cols = placeCols(c);
      svg.append(ui.s('text', { x: 200, y: 22, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.ink, text: `Tap the ${wantBigger ? 'bigger' : 'smaller'} number` }));
      pair.forEach((n, k) => {
        const x = 34 + k * 206, win = solved && (wantBigger ? n === Math.max(...pair) : n === Math.min(...pair));
        svg.append(tap(ui, `Choose ${n}`, () => choose(k),
          ui.s('rect', { x: x - 6, y: 32, width: 138, height: 82, rx: 10, fill: win ? c.greenSoft : c.paper, stroke: win ? c.green : c.line, 'stroke-width': win ? 2.5 : 1.5 }),
          ...digitsOf(n).flatMap((d, i) => [
            ui.s('rect', { x: x + i * 42, y: 40, width: 40, height: 20, rx: 4, fill: cols[i].fill, stroke: cols[i].stroke }),
            ui.s('text', { x: x + i * 42 + 20, y: 55, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: cols[i].ink, text: cols[i].letter }),
            ui.s('text', { x: x + i * 42 + 20, y: 98, 'text-anchor': 'middle', 'font-size': 30, 'font-weight': 700, fill: c.ink, text: d })])));
      });
      svg.append(
        ui.s('circle', { cx: 200, cy: 73, r: 18, fill: solved ? c.greenSoft : c.blueSoft, stroke: solved ? c.green : c.blue }),
        ui.s('text', { x: 200, y: 82, 'text-anchor': 'middle', 'font-size': 24, 'font-weight': 700, fill: solved ? c.greenDark : c.blueDark, text: solved ? (pair[0] > pair[1] ? '>' : '<') : '?' }),
        ui.s('line', { x1: 30, y1: 176, x2: 370, y2: 176, stroke: c.ink, 'stroke-width': 2 }));
      for (let k = 0; k <= 10; k++) svg.append(
        ui.s('line', { x1: 30 + k * 34, y1: 171, x2: 30 + k * 34, y2: 181, stroke: c.ink, 'stroke-width': 1.5 }),
        k % 5 === 0 ? ui.s('text', { x: 30 + k * 34, y: 226, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: k * 100 }) : null);
      if (solved) pair.forEach((n, k) => svg.append(
        ui.s('circle', { cx: 30 + n * 0.34, cy: 176, r: 5, fill: k ? c.amber : c.blue }),
        ui.s('text', { x: 30 + n * 0.34, y: k ? 202 : 160, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: k ? c.amberDark : c.blueDark, text: n })));
      else svg.append(ui.s('text', { x: 200, y: 156, 'text-anchor': 'middle', 'font-size': 11.5, fill: c.muted, text: 'Bigger numbers live further right on the line.' }));
      const d = firstDifference();
      if (solved) ui.say(`${d.same} ${d.more} more than ${d.fewer}. So ${pair[0]} ${pair[0] > pair[1] ? '>' : '<'} ${pair[1]}.`, 'good');
      else ui.say('Start with the hundreds. If they match, look at the tens, then the ones.');
    }

    function newPair() {
      const a = ui.random(101, 989), d = digitsOf(a), kind = ui.random(0, 3);
      let b = kind === 0 && d[1] !== d[2] ? d[0] * 100 + d[2] * 10 + d[1]             // tens and ones swapped
        : kind === 1 ? d[0] * 100 + ((d[1] + ui.random(1, 9)) % 10) * 10 + d[2]        // different tens
        : kind === 2 ? d[0] * 100 + d[1] * 10 + (d[2] + ui.random(1, 9)) % 10           // different ones
        : ui.random(100, 999);
      if (b === a || b < 100) b = a + 10 > 999 ? a - 10 : a + 10;
      pair = ui.random(0, 1) ? [a, b] : [b, a]; wantBigger = ui.random(0, 1) === 1; solved = false;
    }

    function draw() { ui.clear(svg); if (mode === 'frog') drawFrog(); else drawCompare(); }

    ui.choices([{ value: 'frog', label: 'Frog jumps' }, { value: 'compare', label: 'Bigger or smaller?' }], mode, v => { mode = v; target = null; draw(); });
    ui.button('Give me one to try', () => {
      if (mode === 'frog') { pos = 0; seen = 0; target = step * ui.pick([3, 4, 5, 6, 7, 8, 9, 10].filter(k => k * step !== target)); }
      else newPair();
      draw();
    }, { primary: true });
    draw();
  });

  // y3-column-add: add two 3-digit numbers one column at a time and swap ten blocks for one in the next column.
  // config: { a: 368, b: 257 }  (the total must be under 1,000)
  ExaLearnModels.register('y3-column-add', (ui, config) => {
    const c = ui.colors, cols = placeCols(c);
    const svg = ui.svg(400, 212, 'Column addition with hundreds, tens and ones blocks');
    let a, b, carry, swapped, answer, col;

    function setSum(x, y) { a = digitsOf(x); b = digitsOf(y); carry = [0, 0, 0]; swapped = [false, false, false]; answer = [null, null, null]; col = 2; }
    const count = i => a[i] + b[i] + carry[i] - (swapped[i] ? 10 : 0);
    const num = d => d[0] * 100 + d[1] * 10 + d[2];
    const ask = () => `${col === 2 ? 'Ones first' : 'Now the ' + cols[col].name}: ${a[col]} + ${b[col]}${carry[col] ? ' + 1 more' : ''} = ${count(col)} ${cols[col].name}. Swap 10 for 1, or write the digit?`;

    function draw() {
      ui.clear(svg);
      const xs = writtenSum(ui, svg, cols, '+', a, b, answer, col);
      carry.forEach((v, i) => { if (v) svg.append(ui.s('text', { x: xs[i], y: 176, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.red, text: 1 })); });
      cols.forEach((cl, i) => blockColumn(ui, svg, cl, i, count(i), i === col,
        n => (i === col && count(i) >= 10 && n < 10) || (carry[i] && answer[i] === null && n === count(i) - 1) ? 'hi' : undefined));
    }

    function swap() {
      if (col < 0) { ui.say('This sum is finished. Press "Give me one to try" for a new one.'); return; }
      if (count(col) < 10 || col === 0) { ui.say(`Only ${count(col)} ${cols[col].name} here. You need 10 to swap. Just write the digit.`, 'try'); return; }
      swapped[col] = true; carry[col - 1] = 1; draw();
      ui.say(`10 ${cols[col].name} swapped for 1 ${cols[col - 1].one}. ${count(col)} ${cols[col].name} are left. Now write the digit.`, 'good');
    }

    function write() {
      if (col < 0) { ui.say('This sum is finished. Press "Give me one to try" for a new one.'); return; }
      if (count(col) >= 10) { ui.say(`${count(col)} ${cols[col].name} will not fit in one column. Swap 10 ${cols[col].name} for 1 ${cols[col - 1] ? cols[col - 1].one : 'thousand'} first.`, 'try'); return; }
      answer[col] = count(col); col--; draw();
      if (col < 0) ui.say(`${num(a)} + ${num(b)} = ${num(answer)}. Super adding!`, 'good'); else ui.say(ask());
    }

    function fresh() {
      let x, y, tries = 0;
      do { x = ui.random(115, 589); y = ui.random(113, 389); tries++; }
      while (tries < 200 && (x + y > 999 || (x % 10 + y % 10 < 10 && x % 100 + y % 100 < 100)));
      setSum(x, y); draw(); ui.say(ask());
    }

    const x0 = whole(config.a, 100, 899, 368), y0 = whole(config.b, 100, 899, 257);
    if (x0 + y0 <= 999) setSum(x0, y0); else setSum(368, 257);
    ui.button('Swap 10 for 1', swap);
    ui.button('Write the digit', write);
    ui.button('Give me one to try', fresh, { primary: true });
    draw(); ui.say(ask());
  });

  // y3-column-subtract: take away one column at a time, exchanging a ten (or a hundred) when there are too few.
  // config: { a: 542, b: 167 }  (a is the bigger number)
  ExaLearnModels.register('y3-column-subtract', (ui, config) => {
    const c = ui.colors, cols = placeCols(c);
    const svg = ui.svg(400, 212, 'Column subtraction with hundreds, tens and ones blocks');
    let a, b, top, fresh10, answer, col;

    function setSum(x, y) { a = digitsOf(x); b = digitsOf(y); top = a.slice(); fresh10 = [false, false, false]; answer = [null, null, null]; col = 2; }
    const num = d => d[0] * 100 + d[1] * 10 + d[2];
    const ask = () => `${col === 2 ? 'Ones first' : 'Now the ' + cols[col].name}: you have ${top[col]} ${cols[col].name} and must take away ${b[col]}. Take away, or exchange first?`;

    function draw() {
      ui.clear(svg);
      const xs = writtenSum(ui, svg, cols, '−', a, b, answer, col);
      top.forEach((v, i) => {
        if (v === a[i]) return;                 // an exchanged digit: cross out the old one, write the new one above
        svg.append(ui.s('line', { x1: xs[i] - 9, y1: 82, x2: xs[i] + 9, y2: 58, stroke: c.red, 'stroke-width': 2 }),
          ui.s('text', { x: xs[i], y: 50, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.red, text: v }));
      });
      cols.forEach((cl, i) => blockColumn(ui, svg, cl, i, top[i], i === col,
        n => answer[i] !== null ? (n >= top[i] - b[i] ? 'gone' : undefined) : (fresh10[i] && n >= top[i] - 10 ? 'hi' : undefined)));
    }

    function exchange() {
      if (col < 0) { ui.say('This one is finished. Press "Give me one to try" for a new one.'); return; }
      if (top[col] >= b[col]) { ui.say(`You have ${top[col]} ${cols[col].name}. That is enough to take away ${b[col]}. Just take away.`, 'try'); return; }
      if (col === 2 && top[1] === 0 && top[0] > 0) {      // no tens to break, so a hundred becomes 10 tens first
        top[0]--; top[1] = 10; fresh10[1] = true; draw();
        ui.say('There are no tens to break! So 1 hundred broke into 10 tens first. Press Exchange again to break a ten into 10 ones.', 'good');
        return;
      }
      if (col === 0 || top[col - 1] === 0) { ui.say(`There are no ${cols[Math.max(col - 1, 0)].name} to exchange here. Try a new one.`, 'try'); return; }
      top[col - 1]--; top[col] += 10; fresh10[col] = true; draw();
      ui.say(`1 ${cols[col - 1].one} broke into 10 ${cols[col].name}. Now you have ${top[col]} ${cols[col].name}. Take away ${b[col]}.`, 'good');
    }

    function take() {
      if (col < 0) { ui.say('This one is finished. Press "Give me one to try" for a new one.'); return; }
      if (top[col] < b[col]) { ui.say(`You only have ${top[col]} ${cols[col].name}. You cannot take away ${b[col]} yet. Exchange 1 ${cols[col - 1] ? cols[col - 1].one : 'thousand'} first.`, 'try'); return; }
      answer[col] = top[col] - b[col];
      const did = `${top[col]} − ${b[col]} = ${answer[col]}.`;
      col--; draw();
      if (col < 0) ui.say(`${num(a)} − ${num(b)} = ${num(answer)}. Check by adding: ${num(answer)} + ${num(b)} = ${num(a)}.`, 'good');
      else ui.say(`${did} ${ask()}`);
    }

    function fresh() {
      let x, y, tries = 0;
      do { x = ui.random(310, 989); y = ui.random(105, x - 101); tries++; }
      while (tries < 200 && x % 10 >= y % 10 && x % 100 >= y % 100);
      setSum(x, y); draw(); ui.say(ask());
    }

    const x0 = whole(config.a, 100, 999, 542), y0 = whole(config.b, 100, 999, 167);
    if (x0 > y0) setSum(x0, y0); else setSum(542, 167);
    ui.button('Exchange', exchange);
    ui.button('Take away', take);
    ui.button('Give me one to try', fresh, { primary: true });
    draw(); ui.say(ask());
  });

  // y3-times-array: build an array of dots, a row at a time, for the 3, 4 or 8 times table.
  // config: { table: 4, rows: 3 }
  ExaLearnModels.register('y3-times-array', (ui, config) => {
    const c = ui.colors, tables = [3, 4, 8];
    const svg = ui.svg(400, 236, 'Array of dots for a times table');
    let table = tables.includes(config.table) ? config.table : 4, rows = whole(config.rows, 1, 12, 3), target = null;

    function draw() {
      ui.clear(svg);
      const dotX = k => 26 + k * 18 + (table === 8 && k > 3 ? 10 : 0), endX = dotX(table - 1) + 16;
      if (table === 8) svg.append(
        ui.s('text', { x: dotX(1) + 9, y: 16, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.blueDark, text: '4' }),
        ui.s('text', { x: dotX(5) + 9, y: 16, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.tealDark, text: '4' }),
        ui.s('line', { x1: dotX(3) + 14, y1: 22, x2: dotX(3) + 14, y2: 24 + rows * 17, stroke: c.line, 'stroke-dasharray': '3 3' }));
      else svg.append(ui.s('text', { x: (dotX(0) + dotX(table - 1)) / 2, y: 16, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.blueDark, text: table }));
      for (let r = 0; r < rows; r++) {
        for (let k = 0; k < table; k++) {
          const second = table === 8 && k > 3;
          svg.append(ui.s('circle', { cx: dotX(k), cy: 32 + r * 17, r: 6, fill: second ? c.tealSoft : c.blueSoft, stroke: second ? c.teal : c.blue, 'stroke-width': 1.5 }));
        }
        svg.append(ui.s('text', { x: endX, y: 36 + r * 17, 'font-size': 11.5, 'font-weight': 700, fill: r === rows - 1 ? c.greenDark : c.muted, text: (r + 1) * table }));
      }
      const total = rows * table, lines = [`${rows} ${rows === 1 ? 'row' : 'rows'} of ${table}`];
      if (table === 8) lines.push('8 is double 4:', `${rows} × 4 = ${rows * 4}`, `${rows * 4} + ${rows * 4} = ${total}`);
      else if (table === 4) lines.push('4 is double 2:', `${rows} × 2 = ${rows * 2}`, `${rows * 2} + ${rows * 2} = ${total}`);
      else lines.push('Count in 3s down', 'the side to check.');
      svg.append(
        ui.s('rect', { x: 236, y: 22, width: 152, height: 46, rx: 8, fill: c.greenSoft, stroke: c.green }),
        ui.s('text', { x: 312, y: 53, 'text-anchor': 'middle', 'font-size': 22, 'font-weight': 700, fill: c.greenDark, text: `${rows} × ${table} = ${total}` }),
        ...lines.map((t, k) => ui.s('text', { x: 312, y: 94 + k * 22, 'text-anchor': 'middle', 'font-size': k ? 13 : 14, 'font-weight': 700, fill: k ? c.muted : c.ink, text: t })),
        ui.s('text', { x: 312, y: 200, 'text-anchor': 'middle', 'font-size': 11.5, fill: c.muted, text: `Same as ${table} × ${rows} = ${total}` }));

      if (target !== null && total === target) { ui.say(`${rows} rows of ${table} make ${target}, so ${rows} × ${table} = ${target}. Well built!`, 'good'); target = null; }
      else if (target !== null && total > target) ui.say(`${total} is more than ${target}. Take a row away.`, 'try');
      else if (target !== null) ui.say(`How many rows of ${table} make ${target}? Add rows and count on in ${table}s.`);
      else ui.say(`${rows} ${rows === 1 ? 'row' : 'rows'} of ${table} ${rows === 1 ? 'makes' : 'make'} ${total}. Add a row and count on ${table} more.`);
    }

    function change(by) {
      if (rows + by < 1 || rows + by > 12) { ui.say(by > 0 ? 'That is the top of this table: 12 rows.' : 'Keep at least one row.', 'try'); return; }
      rows += by; draw();
    }

    const picker = ui.choices(tables.map(t => ({ value: String(t), label: `${t} times table` })), String(table), v => { table = Number(v); target = null; draw(); });
    ui.breakRow();
    ui.button('Add a row', () => change(1));
    ui.button('Take a row away', () => change(-1));
    ui.button('Give me one to try', () => { const old = target; rows = 1; target = table * ui.pick([2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12].filter(k => k * table !== old)); draw(); }, { primary: true });
    draw();
  });

  // y3-sweet-bags: put sweets into equal bags and see what is left over (the remainder).
  // config: { total: 14, size: 4 }
  ExaLearnModels.register('y3-sweet-bags', (ui, config) => {
    const c = ui.colors, sizes = [3, 4, 5, 8];
    const paints = [[c.redSoft, c.red], [c.amberSoft, c.amber], [c.violetSoft, c.violet], [c.tealSoft, c.teal], [c.blueSoft, c.blue]];
    const svg = ui.svg(400, 240, 'Sweets being put into equal bags');
    let size = sizes.includes(config.size) ? config.size : 4, total = whole(config.total, 2, 40, 14), bags = 0, done = false;
    const left = () => total - bags * size;
    const sweet = (n, cx, cy, r) => ui.s('circle', { cx, cy, r, fill: paints[n % 5][0], stroke: paints[n % 5][1], 'stroke-width': 1.5 });

    function draw() {
      ui.clear(svg);
      svg.append(
        ui.s('text', { x: 200, y: 18, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.ink, text: `${total} sweets into bags of ${size}` }),
        ui.s('rect', { x: 16, y: 28, width: 368, height: 48, rx: 8, fill: done && left() ? c.amberSoft : c.paper, stroke: done && left() ? c.amber : c.line }));
      for (let n = 0; n < left(); n++) svg.append(sweet(bags * size + n, 31 + (n % 20) * 17.8, 42 + Math.floor(n / 20) * 18, 6.5));
      if (left() === 0) svg.append(ui.s('text', { x: 200, y: 57, 'text-anchor': 'middle', 'font-size': 12, fill: c.muted, text: 'The pile is empty.' }));
      for (let g = 0; g < bags; g++) {
        const x = 20 + (g % 7) * 52, y = 96 + Math.floor(g / 7) * 58;
        svg.append(
          ui.s('path', { d: `M ${x + 16} ${y - 8} L ${x + 24} ${y} L ${x + 32} ${y - 8}`, fill: 'none', stroke: c.muted, 'stroke-width': 2 }),
          ui.s('rect', { x, y, width: 48, height: 44, rx: 9, fill: c.grid, stroke: c.muted }));
        for (let n = 0; n < size; n++) svg.append(sweet(g * size + n, x + 9 + (n % 4) * 10, y + 13 + Math.floor(n / 4) * 14, 4.2));
        svg.append(ui.s('text', { x: x + 24, y: y + 40, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: c.ink, text: (g + 1) * size }));
      }
      svg.append(
        ui.s('rect', { x: 40, y: 208, width: 320, height: 26, rx: 6, fill: done ? c.greenSoft : c.paper, stroke: done ? c.green : c.line }),
        ui.s('text', { x: 200, y: 226, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: done ? c.greenDark : c.ink,
          text: done ? `${total} ÷ ${size} = ${bags}${left() ? ' remainder ' + left() : ''}` : `Full bags: ${bags}     Left in the pile: ${left()}` }));
    }

    const intro = () => ui.say(`Share ${total} sweets into bags of ${size}. Fill bags until you cannot fill another.`);
    function fill() {
      if (done) { ui.say('All bagged up! Press "Give me one to try" for more sweets.'); return; }
      if (left() < size) { ui.say(left() ? `Only ${left()} left. That is not enough for a bag of ${size}. Press "No more full bags".` : 'The pile is empty. Press "No more full bags".', 'try'); return; }
      bags++; draw();
      ui.say(`${bags} ${bags === 1 ? 'bag' : 'bags'} of ${size} is ${bags * size} sweets. ${left()} left in the pile. Can you fill another?`);
    }
    function finish() {
      if (done) { ui.say('All bagged up! Press "Give me one to try" for more sweets.'); return; }
      if (left() >= size) { ui.say(`Look again: ${left()} sweets are left. That is enough for another bag of ${size}!`, 'try'); return; }
      done = true; draw();
      ui.say(left() ? `${total} ÷ ${size} = ${bags} remainder ${left()}. Check: ${bags} × ${size} = ${bags * size}, and ${bags * size} + ${left()} = ${total}.`
        : `${total} ÷ ${size} = ${bags}, with nothing left over. Check: ${bags} × ${size} = ${total}.`, 'good');
    }

    const picker = ui.choices(sizes.map(s => ({ value: String(s), label: `Bags of ${s}` })), String(size), v => { size = Number(v); bags = 0; done = false; draw(); intro(); });
    ui.breakRow();
    ui.button('Fill a bag', fill);
    ui.button('No more full bags', finish);
    ui.button('Give me one to try', () => {
      size = ui.pick(sizes); picker.set(String(size));
      total = size * ui.random(2, Math.min(9, Math.floor((41 - size) / size))) + ui.random(0, size - 1);
      bags = 0; done = false; draw(); intro();
    }, { primary: true });
    draw(); intro();
  });
})();
