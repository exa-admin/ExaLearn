// Year 3 working models: y3-enrichment. Each is registered with ExaLearnModels.register(key, (ui, config) => { ... }).
// y3-story-map (put a story in order, keep or leave out), y3-prefix-machine (prefix + root word),
// y3-world-map (find the continents and oceans), y3-celery-lab (coloured water climbing a celery stem).
(() => {
  // An SVG group a child can press with a finger, a mouse or the keyboard.
  const tap = (ui, label, fn, ...kids) => ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label,
    on: { click: fn, keydown: e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } } } }, ...kids);

  // Text broken into lines of at most `max` letters, centred on x.
  const lines = (ui, text, x, y, max, attrs) => {
    const out = [''];
    String(text).split(' ').forEach(w => { if ((out[out.length - 1] + ' ' + w).trim().length > max) out.push(w); else out[out.length - 1] = (out[out.length - 1] + ' ' + w).trim(); });
    return ui.s('text', { x, y: y - (out.length - 1) * 7, 'text-anchor': 'middle', 'font-size': 11.5, fill: ui.colors.ink, ...attrs },
      ...out.map((line, i) => ui.s('tspan', { x, dy: i ? 14 : 0, text: line })));
  };

  // y3-story-map: tap the events of a story into Beginning, Problem, Solution, Ending; then sort
  // main events from small details. config: { events: [4 sentences in order], details: [{ text, keep }] }
  ExaLearnModels.register('y3-story-map', (ui, config) => {
    const c = ui.colors;
    const parts = [
      { name: 'Beginning', hint: 'Start with who the story is about and where they are.', fill: c.blueSoft, stroke: c.blue, ink: c.blueDark },
      { name: 'Problem', hint: 'Now find the moment when something goes wrong.', fill: c.amberSoft, stroke: c.amber, ink: c.amberDark },
      { name: 'Solution', hint: 'Now find how the problem gets fixed.', fill: c.tealSoft, stroke: c.teal, ink: c.tealDark },
      { name: 'Ending', hint: 'Last of all, find how the story finishes.', fill: c.violetSoft, stroke: c.violet, ink: c.violetDark }
    ];
    const events = (config.events ?? ['Clockmaker Thomas looks after the lighthouse.', 'A storm snaps the gear and the light stops.',
      'Thomas mends it with a spare cog.', 'The light shines and the boat gets home safe.']).slice(0, 4);
    const details = config.details ?? [
      { text: 'A storm snapped the lighthouse gear.', keep: true }, { text: 'Thomas mended it with a spare cog.', keep: true },
      { text: 'The fishing boat got home safely.', keep: true }, { text: 'Thomas looked after the lighthouse.', keep: true },
      { text: 'Thomas had oil on his fingers.', keep: false }, { text: 'It was a night in November.', keep: false },
      { text: 'The gear made a sharp crack.', keep: false }, { text: 'The spare cog was made for a town hall clock.', keep: false }];
    let mode = 'order', order = [], placed = 0, item = details[0], sorted = 0, answered = false;
    const svg = ui.svg(400, 264, 'Story map: put the events of the story in order');

    function place(i) {
      if (i !== placed) { ui.say(`Not yet. ${parts[placed].hint}`, 'try'); return; }
      placed++;
      draw();
      if (placed === events.length) ui.say('The whole story in order! Now join these up in 2 or 3 sentences of your own.', 'good');
      else ui.say(`Yes! That is the ${parts[i].name.toLowerCase()}. What happened next?`, 'good');
    }
    function answer(keep) {
      if (answered) { ui.say('Press "Give me one to try" for a new sentence.'); return; }
      if (keep === item.keep) { sorted++; answered = true; draw(); ui.say((keep ? 'Yes! That is a main event. Your short version needs it.' : 'Yes! That is a small detail. Your short version can skip it.') + ' Press the button for another.', 'good'); }
      else ui.say(keep ? 'Nice detail, but would the story still make sense without it?' : 'Think again. Would the story make sense if you left this out?', 'try');
    }
    function draw() {
      ui.clear(svg);
      if (mode === 'keep') {
        svg.append(
          ui.s('text', { x: 200, y: 30, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.ink, text: 'Does this go in your short version?' }),
          ui.s('rect', { x: 40, y: 50, width: 320, height: 76, rx: 8, fill: c.amberSoft, stroke: c.amber }),
          lines(ui, item.text, 200, 93, 34, { 'font-size': 15, 'font-weight': 700, fill: c.amberDark }),
          tap(ui, 'Keep it', () => answer(true),
            ui.s('rect', { x: 60, y: 150, width: 130, height: 44, rx: 8, fill: c.greenSoft, stroke: c.green, 'stroke-width': 1.5 }),
            ui.s('text', { x: 125, y: 177, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.greenDark, text: 'Keep it' })),
          tap(ui, 'Leave it out', () => answer(false),
            ui.s('rect', { x: 210, y: 150, width: 130, height: 44, rx: 8, fill: c.paper, stroke: c.muted, 'stroke-width': 1.5 }),
            ui.s('text', { x: 275, y: 177, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 700, fill: c.ink, text: 'Leave it out' })),
          ui.s('text', { x: 200, y: 232, 'text-anchor': 'middle', 'font-size': 12, fill: c.muted, text: `Sentences sorted: ${sorted}` }));
        return;
      }
      parts.forEach((p, i) => {
        const y = 6 + i * 33;
        svg.append(
          ui.s('rect', { x: 8, y, width: 84, height: 28, rx: 5, fill: p.fill, stroke: p.stroke }),
          ui.s('text', { x: 50, y: y + 18, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: p.ink, text: p.name }),
          ui.s('rect', { x: 96, y, width: 296, height: 28, rx: 5, fill: i < placed ? p.fill : c.paper, stroke: i < placed ? p.stroke : c.line, 'stroke-dasharray': i < placed ? null : '4 3' }),
          ui.s('text', { x: 244, y: y + 18, 'text-anchor': 'middle', 'font-size': 11, fill: i < placed ? c.ink : c.muted, text: i < placed ? events[i] : i === placed ? 'What goes here?' : '' }));
      });
      if (placed < events.length) svg.append(ui.s('text', { x: 200, y: 153, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'Tap what happened next:' }));
      order.forEach((i, n) => {
        if (i < placed) return;
        const x = 8 + (n % 2) * 196, y = 162 + Math.floor(n / 2) * 50;
        svg.append(tap(ui, events[i], () => place(i),
          ui.s('rect', { x, y, width: 188, height: 44, rx: 8, fill: c.paper, stroke: c.blue, 'stroke-width': 1.5 }),
          lines(ui, events[i], x + 94, y + 26, 30)));
      });
    }
    function fresh() {
      if (mode === 'order') { order = ui.shuffle(events.map((_, i) => i)); placed = 0; draw(); ui.say('Tap the part of the story that comes first.'); }
      else { item = ui.pick(details.filter(d => d !== item)); answered = false; draw(); ui.say('Is this a main event or a small detail?'); }
    }
    ui.choices([{ value: 'order', label: 'Put it in order' }, { value: 'keep', label: 'Keep or leave out?' }], mode, v => { mode = v; fresh(); });
    ui.breakRow();
    ui.button('Give me one to try', fresh, { primary: true });
    fresh();
  });

  // y3-prefix-machine: pick a prefix and a root word, see the new word and what it means.
  // config: { roots: [...], words: { unhappy: 'not happy', ... } }
  ExaLearnModels.register('y3-prefix-machine', (ui, config) => {
    const c = ui.colors;
    const prefixes = [
      { p: 'un', means: 'not or undo', fill: c.blueSoft, stroke: c.blue, ink: c.blueDark }, { p: 'dis', means: 'not', fill: c.violetSoft, stroke: c.violet, ink: c.violetDark },
      { p: 'mis', means: 'wrongly', fill: c.amberSoft, stroke: c.amber, ink: c.amberDark }, { p: 're', means: 'again', fill: c.tealSoft, stroke: c.teal, ink: c.tealDark }];
    const roots = config.roots ?? ['happy', 'fair', 'pack', 'agree', 'appear', 'obey', 'spell', 'behave', 'understand', 'build', 'write', 'fill'];
    const words = config.words ?? { unhappy: 'not happy', unfair: 'not fair', unpack: 'undo the packing and take things out', disagree: 'not agree', disappear: 'go out of sight',
      disobey: 'not do as you are told', misspell: 'spell a word wrongly', misbehave: 'behave badly', misunderstand: 'understand wrongly', repack: 'pack again',
      reappear: 'appear again', respell: 'spell again', rebuild: 'build again', rewrite: 'write again', refill: 'fill again' };
    let pre = null, root = null, target = null;
    const svg = ui.svg(400, 252, 'Prefix machine: join a prefix to a root word');
    const cap = w => w.charAt(0).toUpperCase() + w.slice(1);

    function check() {
      draw();
      if (pre === null || root === null) { ui.say(target ? `Make a word that means "${words[target]}".` : pre === null ? 'Pick a prefix, then a root word.' : 'Now pick a root word.'); return; }
      const word = prefixes[pre].p + root, real = words[word];
      if (target && word === target) { ui.say(`Yes! ${cap(word)} means "${real}". Press the button for another.`, 'good'); target = null; }
      else if (target && real) ui.say(`${cap(word)} is a real word, but it means "${real}". You need "${words[target]}".`, 'try');
      else if (target && target.endsWith(root)) ui.say(`Good root word! Now which prefix makes it mean "${words[target]}"?`, 'try');
      else if (!real) ui.say(`"${cap(word)}" is not a word we use. Try a different prefix or root word.`, 'try');
      else ui.say(`${cap(word)} means "${real}". The prefix ${prefixes[pre].p}- means "${prefixes[pre].means}".`, 'good');
    }
    function draw() {
      ui.clear(svg);
      svg.append(ui.s('text', { x: 14, y: 15, 'font-size': 11.5, 'font-weight': 700, fill: c.muted, text: '1. Pick a prefix' }),
        ui.s('text', { x: 14, y: 81, 'font-size': 11.5, 'font-weight': 700, fill: c.muted, text: '2. Pick a root word' }));
      prefixes.forEach((p, i) => {
        const x = 14 + i * 94, on = pre === i;
        svg.append(tap(ui, `Prefix ${p.p}, meaning ${p.means}`, () => { pre = i; check(); },
          ui.s('rect', { x, y: 22, width: 86, height: 42, rx: 8, fill: p.fill, stroke: on ? c.ink : p.stroke, 'stroke-width': on ? 2.5 : 1 }),
          ui.s('text', { x: x + 43, y: 41, 'text-anchor': 'middle', 'font-size': 16, 'font-weight': 700, fill: p.ink, text: p.p + '-' }),
          ui.s('text', { x: x + 43, y: 57, 'text-anchor': 'middle', 'font-size': 11, fill: p.ink, text: p.means })));
      });
      roots.forEach((r, n) => {
        const x = 14 + (n % 4) * 94, y = 88 + Math.floor(n / 4) * 31, on = root === r;
        svg.append(tap(ui, `Root word ${r}`, () => { root = r; check(); },
          ui.s('rect', { x, y, width: 86, height: 26, rx: 6, fill: on ? c.greenSoft : c.paper, stroke: on ? c.ink : c.line, 'stroke-width': on ? 2.5 : 1 }),
          ui.s('text', { x: x + 43, y: y + 17, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': on ? 700 : 400, fill: c.ink, text: r })));
      });
      const word = pre !== null && root !== null ? prefixes[pre].p + root : null, real = word && words[word];
      svg.append(
        ui.s('rect', { x: 14, y: 186, width: 372, height: 58, rx: 8, fill: real ? c.greenSoft : c.paper, stroke: real ? c.green : c.line }),
        ui.s('text', { x: 200, y: 211, 'text-anchor': 'middle', 'font-size': 17, 'font-weight': 700, fill: real ? c.greenDark : c.ink,
          text: `${pre === null ? '?' : prefixes[pre].p} + ${root ?? '?'} = ${word ?? '?'}` }),
        ui.s('text', { x: 200, y: 232, 'text-anchor': 'middle', 'font-size': 12, fill: real ? c.greenDark : c.muted,
          text: !word ? 'The new word will appear here.' : !real ? 'Not a real word!' : word[prefixes[pre].p.length - 1] === root[0]
            ? `It means: ${real}. Keep both letters: ${prefixes[pre].p.slice(-1)}${root[0]}.` : `It means: ${real}.` }));
    }
    ui.button('Give me one to try', () => { target = ui.pick(Object.keys(words).filter(w => w !== target)); pre = null; root = null; check(); }, { primary: true });
    ui.button('Clear', () => { pre = null; root = null; target = null; check(); });
    pre = 2; root = roots.includes('spell') ? 'spell' : roots[0];
    check();
  });

  // y3-world-map: a flat map of the world. Tap a continent, an ocean or the Alps to learn its name,
  // or ask for one to find. config: { ask: ['eu', 'pac', ...] } limits the places asked for.
  ExaLearnModels.register('y3-world-map', (ui, config) => {
    const c = ui.colors;
    const X = lon => Math.round((lon + 180) * 400 / 360 * 10) / 10, Y = lat => Math.round((12 + (84 - Math.max(-84, Math.min(84, lat))) * 1.22) * 10) / 10;
    const land = (id, name, fill, stroke, at, fact, hint, shapes) => ({ id, name, fill, stroke, at, fact, hint, shapes });
    const places = [
      land('na', 'North America', c.tealSoft, c.teal, [-102, 46], 'Canada, the USA and Mexico are here.', 'It is at the top left of the map.',
        [[[-168, 66], [-156, 71], [-120, 70], [-95, 73], [-78, 73], [-64, 60], [-55, 52], [-66, 44], [-76, 35], [-81, 25], [-90, 30], [-97, 26], [-95, 18], [-83, 9], [-78, 8], [-88, 14], [-105, 20], [-112, 30], [-124, 40], [-125, 49], [-135, 58], [-152, 58], [-165, 60]],
          [[-45, 60], [-22, 70], [-20, 81], [-55, 83], [-72, 78], [-55, 68]]]),
      land('sa', 'South America', c.greenSoft, c.green, [-58, -14], 'The Amazon rainforest is here.', 'It is below North America.',
        [[[-78, 8], [-62, 10], [-50, 0], [-35, -6], [-39, -18], [-48, -27], [-58, -38], [-66, -46], [-68, -54], [-74, -50], [-72, -35], [-70, -18], [-80, -5]]]),
      land('af', 'Africa', c.amberSoft, c.amber, [20, 6], 'The Sahara, a huge hot desert, is here.', 'It is below Europe, in the middle of the map.',
        [[[-6, 35], [10, 37], [20, 32], [33, 31], [38, 20], [43, 11], [51, 11], [42, -2], [40, -15], [35, -24], [28, -33], [19, -34], [13, -18], [12, -5], [9, 4], [-5, 5], [-12, 7], [-17, 15], [-16, 22], [-10, 30]]]),
      land('as', 'Asia', c.redSoft, c.red, [95, 47], 'It is the biggest continent of all.', 'It is the biggest one, to the right of Europe.',
        [[[60, 69], [75, 73], [105, 77], [140, 73], [170, 69], [180, 66], [172, 61], [160, 53], [142, 54], [140, 46], [130, 42], [122, 38], [122, 30], [115, 22], [108, 20], [108, 11], [103, 2], [98, 8], [96, 17], [90, 22], [80, 14], [77, 8], [72, 20], [66, 25], [57, 26], [59, 22], [52, 16], [44, 12], [39, 20], [34, 28], [36, 36], [28, 37], [28, 41], [40, 41], [40, 46], [50, 46], [60, 50]],
          [[130, 32], [141, 36], [142, 44], [139, 40], [133, 35]]]),
      land('eu', 'Europe', c.violetSoft, c.violet, [34, 56], 'The United Kingdom is here. Look for the red dot!', 'It is above Africa. Look for the red UK dot.',
        [[[-10, 36], [-9, 43], [-2, 44], [-4, 48], [2, 51], [8, 54], [10, 58], [5, 60], [12, 66], [25, 71], [40, 68], [60, 69], [60, 50], [50, 46], [40, 46], [40, 41], [28, 41], [23, 36], [18, 40], [12, 38], [8, 44], [3, 43], [-1, 37]],
          [[-5, 50], [1, 51], [0, 54], [-2, 58], [-6, 57], [-4, 54]]]),
      land('oc', 'Oceania', c.violetSoft, c.violet, [134, -25], 'Australia and New Zealand are here.', 'It is at the bottom right. Look for Australia.',
        [[[114, -22], [122, -17], [131, -12], [137, -12], [142, -11], [146, -19], [153, -27], [150, -37], [140, -38], [135, -34], [125, -33], [115, -34]],
          [[173, -35], [178, -38], [170, -46], [167, -45]], [[132, -2], [141, -3], [150, -7], [146, -9], [138, -8]]]),
      land('an', 'Antarctica', c.paper, c.muted, [0, -78], 'It is the coldest continent. It is covered in ice.', 'It is the icy land along the bottom.',
        [[[-180, -78], [-150, -76], [-100, -72], [-60, -64], [-55, -72], [-10, -70], [40, -67], [90, -66], [140, -66], [170, -71], [180, -78], [180, -90], [-180, -90]]]),
      { id: 'pac', name: 'the Pacific Ocean', fact: 'It is the biggest ocean on Earth.', hint: 'It is so wide that it is on both edges of the map.', marks: [[-140, 2, 'Pacific Ocean', 0, 25], [160, 25, 'Pacific', -4, 25]] },
      { id: 'atl', name: 'the Atlantic Ocean', fact: 'It lies between the Americas and Europe and Africa.', hint: 'It is between the Americas and Europe and Africa.', marks: [[-22, -18, 'Atlantic Ocean', 0, 25]] },
      { id: 'ind', name: 'the Indian Ocean', fact: 'It is a warm ocean south of Asia.', hint: 'It is below Asia, between Africa and Australia.', marks: [[78, -25, 'Indian Ocean', 0, 25]] },
      { id: 'sou', name: 'the Southern Ocean', fact: 'It goes all the way around Antarctica.', hint: 'It goes around Antarctica, near the bottom.', marks: [[20, -57, 'Southern Ocean', 60, 4]] },
      { id: 'arc', name: 'the Arctic Ocean', fact: 'It is the smallest ocean, around the North Pole.', hint: 'It is at the very top, around the North Pole.', marks: [[5, 78, 'Arctic Ocean', 52, 4]] },
      { id: 'alps', name: 'the Alps', fact: 'They are high, snowy mountains in Europe.', hint: 'They are mountains in Europe. Look for the little peak.', peak: [10, 46] }];
    const askable = places.filter(p => !config.ask || config.ask.includes(p.id));
    const shown = new Set();
    const cap = w => w.charAt(0).toUpperCase() + w.slice(1);
    let target = null, picked = null, all = false;
    const svg = ui.svg(400, 224, 'Map of the world with seven continents and five oceans');
    const nameTag = (x, y, text) => ui.s('text', { x, y, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: c.ink, stroke: c.paper, 'stroke-width': 3, 'paint-order': 'stroke', 'pointer-events': 'none', text });

    function choose(p) {
      picked = p.id;
      if (!target) { shown.add(p.id); draw(); ui.say(`${cap(p.name)}. ${p.fact}`); return; }
      if (p.id === target.id) { shown.add(p.id); const found = target; target = null; draw(); ui.say(`You found ${found.name}! ${found.fact}`, 'good'); }
      else { draw(); ui.say(`That is ${p.name}. Can you find ${target.name}? ${target.hint}`, 'try'); }
    }
    function draw() {
      ui.clear(svg);
      svg.append(ui.s('rect', { x: 1, y: 1, width: 398, height: 222, rx: 8, fill: c.blueSoft, stroke: c.line }));
      const tags = [];
      places.forEach(p => {
        const on = picked === p.id, named = all || shown.has(p.id), kids = [];
        if (p.shapes) {
          p.shapes.forEach(sh => kids.push(ui.s('polygon', { points: sh.map(([lon, lat]) => `${X(lon)},${Y(lat)}`).join(' '), fill: p.fill, stroke: on ? c.ink : p.stroke, 'stroke-width': on ? 2 : 1, 'stroke-linejoin': 'round' })));
          if (named) tags.push(nameTag(X(p.at[0]), Y(p.at[1]) + 4, p.name));
        } else if (p.marks) {
          p.marks.forEach(([lon, lat, text, dx, dy]) => {
            kids.push(ui.s('circle', { cx: X(lon), cy: Y(lat), r: 13, fill: c.paper, stroke: on ? c.ink : c.blue, 'stroke-width': on ? 2.5 : 1.5 }),
              ui.s('text', { x: X(lon), y: Y(lat) + 5, 'text-anchor': 'middle', 'font-size': 15, 'font-weight': 700, fill: c.blueDark, text: '≈' }));
            if (named) tags.push(nameTag(X(lon) + dx, Y(lat) + dy, text));
          });
        } else {
          const x = X(p.peak[0]), y = Y(p.peak[1]);
          kids.push(ui.s('rect', { x: x - 12, y: y - 14, width: 24, height: 24, fill: c.paper, 'fill-opacity': 0.01 }),
            ui.s('polygon', { points: `${x - 9},${y + 6} ${x - 2},${y - 8} ${x + 2},${y - 2} ${x + 5},${y - 6} ${x + 10},${y + 6}`, fill: c.paper, stroke: on ? c.ink : c.violetDark, 'stroke-width': on ? 2 : 1.3, 'stroke-linejoin': 'round' }));
          if (named) tags.push(nameTag(x + 4, y + 18, 'The Alps'));
        }
        svg.append(tap(ui, cap(p.name), () => choose(p), ...kids));
      });
      svg.append(ui.s('circle', { cx: X(-2), cy: Y(54), r: 2.6, fill: c.red, 'pointer-events': 'none' }),
        ui.s('text', { x: X(-8), y: Y(54) + 4, 'text-anchor': 'end', 'font-size': 11, 'font-weight': 700, fill: c.red, 'pointer-events': 'none', text: 'UK' }), ...tags);
    }
    const idle = 'Tap any land, the mountain or an ocean circle to see its name.';
    ui.button('Give me one to find', () => { target = ui.pick(askable.filter(p => !target || p.id !== target.id)); shown.clear(); all = false; picked = null; names.textContent = 'Show all the names'; draw(); ui.say(`Can you find ${target.name}? Tap it on the map.`); }, { primary: true });
    const names = ui.button('Show all the names', () => { all = !all; if (all) target = null; names.textContent = all ? 'Hide the names' : 'Show all the names'; draw(); ui.say(all ? 'Read the names. Then hide them and test yourself!' : idle); });
    draw();
    ui.say(idle);
  });

  // y3-celery-lab: two celery sticks in coloured water, one with leaves and one without. Wait an hour
  // at a time and watch the colour climb. config: { leafRate: 3, bareRate: 1 } in cm for each hour.
  ExaLearnModels.register('y3-celery-lab', (ui, config) => {
    const c = ui.colors;
    const dyes = { Blue: [c.blue, c.blueSoft], Red: [c.red, c.redSoft], Purple: [c.violet, c.violetSoft] };
    const sticks = [{ name: 'With leaves', rate: config.leafRate ?? 3, x: 100 }, { name: 'No leaves', rate: config.bareRate ?? 1, x: 300 }];
    const top = 18, last = 6, base = 222, cm = 8;
    let dye = 'Blue', hours = 0, task = null, busy = false;
    const svg = ui.svg(400, 262, 'Celery experiment: coloured water climbing two celery sticks');
    const height = (i, h) => Math.min(top, h * sticks[i].rate);
    const hrs = n => `${n} hour${n === 1 ? '' : 's'}`;

    function draw(h) {
      ui.clear(svg);
      const [ink, soft] = dyes[dye];
      svg.append(ui.s('text', { x: 12, y: 20, 'font-size': 13, 'font-weight': 700, fill: c.ink, text: `Time: ${hrs(hours)}` }),
        ui.s('text', { x: 200, y: 14, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: 'Inside a cut stem' }),
        ui.s('path', { d: 'M174 24 Q200 70 226 24 Q200 44 174 24 Z', fill: c.greenSoft, stroke: c.green }),
        ...[[186, 38], [193, 43], [200, 45], [207, 43], [214, 38]].map(([x, y]) => ui.s('circle', { cx: x, cy: y, r: 2.6, fill: h > 0 ? ink : c.line })),
        ui.s('line', { x1: 200, y1: base, x2: 200, y2: base - top * cm, stroke: c.muted, 'stroke-width': 1.5 }),
        ui.s('text', { x: 200, y: base + 16, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: 'cm' }));
      for (let n = 0; n <= top; n += 3) svg.append(
        ui.s('line', { x1: 194, y1: base - n * cm, x2: 206, y2: base - n * cm, stroke: c.muted, 'stroke-width': 1.5 }),
        ui.s('text', { x: 212, y: base - n * cm + 4, 'font-size': 11, fill: c.muted, text: n }));
      sticks.forEach((st, i) => {
        const x = st.x, up = height(i, h) * cm, done = height(i, h) >= top;
        if (i === 0) svg.append(...[[-22, 62, -35], [0, 52, 0], [22, 62, 35]].map(([dx, cy, turn]) =>
          ui.s('ellipse', { cx: x + dx, cy, rx: 11, ry: 20, transform: `rotate(${turn} ${x + dx} ${cy})`, fill: done ? soft : c.greenSoft, stroke: done ? ink : c.green, 'stroke-width': done ? 2 : 1 })));
        svg.append(
          ui.s('rect', { x: x - 34, y: 190, width: 68, height: 38, fill: soft, stroke: 'none' }),
          ui.s('rect', { x: x - 13, y: base - top * cm, width: 26, height: top * cm, rx: 3, fill: c.greenSoft, stroke: c.green }),
          ...[-7, 0, 7].map(dx => ui.s('line', { x1: x + dx, y1: base, x2: x + dx, y2: base - top * cm, stroke: c.line, 'stroke-width': 2 })),
          ...(up > 0 ? [-7, 0, 7].map(dx => ui.s('line', { x1: x + dx, y1: base, x2: x + dx, y2: base - up, stroke: ink, 'stroke-width': 3, 'stroke-linecap': 'round' })) : []),
          ui.s('path', { d: `M${x - 34} 176 V228 H${x + 34} V176`, fill: 'none', stroke: c.muted, 'stroke-width': 2 }),
          ui.s('text', { x: x + (i ? -22 : 22), y: base - up + 4, 'text-anchor': i ? 'end' : 'start', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: `${Math.round(height(i, h))} cm` }),
          ui.s('text', { x, y: 250, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: st.name }));
      });
    }
    function report() {
      const a = height(0, hours), b = height(1, hours);
      if (task && height(task.stick, hours) === task.cm) { ui.say(`${task.cm} cm in ${hrs(hours)}! Compare the two sticks: ${a} cm with leaves, ${b} cm with no leaves.`, 'good'); task = null; }
      else if (task && height(task.stick, hours) > task.cm) ui.say(`Too far! You wanted ${task.cm} cm. Press Start again and count each hour.`, 'try');
      else if (task) ui.say(`Get the colour ${task.cm} cm up the stick with ${task.stick ? 'no leaves' : 'leaves'}. Count the hours!`);
      else if (hours === 0) ui.say('Both sticks stand in coloured water. Press "Wait 1 hour" and watch.');
      else if (a >= top) ui.say(`After ${hrs(hours)} the colour is in the leaves! With no leaves it only climbed ${b} cm.`, 'good');
      else ui.say(`After ${hrs(hours)}: ${a} cm with leaves, ${b} cm with no leaves.`);
    }
    function restart() { if (busy) return; hours = 0; draw(0); report(); }
    ui.choices(Object.keys(dyes), dye, v => { dye = v; draw(hours); });
    ui.button('Wait 1 hour', () => {
      if (busy) return;
      if (hours >= last) { ui.say(`${hrs(last)} is the whole school day. Press Start again to run it once more.`, 'try'); return; }
      const from = hours; hours++; busy = true;
      ui.tween(700, t => draw(from + t), () => { busy = false; draw(hours); report(); });
    });
    ui.button('Start again', restart);
    ui.breakRow();
    ui.button('Give me one to try', () => { if (busy) return; const stick = ui.random(0, 1); task = { stick, cm: sticks[stick].rate * ui.random(2, 5) }; restart(); }, { primary: true });
    restart();
  });
})();
