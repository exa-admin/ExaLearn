// Year 3 working models: y3-science. Each is registered with ExaLearnModels.register(key, (ui, config) => { ... }).
//   y3-plant-grower          water and light a plant, tap its parts (lesson Y3-S1 1.1)
//   y3-body-explorer         skeleton, arm muscles and a food plate (lesson Y3-S1 1.2)
//   y3-rocks-light-magnets   shadows, a rock sorter and magnets (lesson Y3-S2 2.1)
(() => {
  const M = window.ExaLearnModels;

  // A group a child can tap or press with Enter / Space.
  const tap = (ui, label, fn, ...children) => ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label,
    on: { click: fn, keydown: e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } } } }, ...children);
  // Centred text.
  const txt = (ui, x, y, text, more) => ui.s('text', Object.assign({ x, y, 'text-anchor': 'middle', 'font-size': 12, fill: ui.colors.ink, text }, more));
  // An invisible rectangle that makes a tap target big enough for small fingers.
  const hit = (ui, x, y, w, h) => ui.s('rect', { x, y, width: w, height: h, fill: 'transparent' });
  // A different item from the list than the last one.
  const another = (ui, list, last) => ui.pick(list.length > 1 ? list.filter(t => t !== last) : list);
  // Show a control only in the activity it belongs to.
  const showIf = (node, on) => { node.style.display = on ? '' : 'none'; };

  // ---------------------------------------------------------------------------------------------
  // y3-plant-grower: give or take away water and light and watch the plant; tap a part for its job.
  // config: { water: true, light: true }
  M.register('y3-plant-grower', (ui, config) => {
    const c = ui.colors;
    let water = config.water ?? true, light = config.light ?? true;
    let droop = water ? 0 : 1, picked = null, task = null, run = 0;
    const parts = {
      roots: { name: 'Roots', job: 'Roots hold the plant in the soil and drink up water.' },
      stem: { name: 'Stem', job: 'The stem holds the plant up and carries water to the leaves.' },
      leaves: { name: 'Leaves', job: 'Leaves use sunlight to make food for the plant.' },
      flower: { name: 'Flower', job: 'The flower makes seeds, so new plants can grow.' }
    };
    const tasks = [
      { ask: 'Which part drinks up water from the soil? Tap it.', part: 'roots', hint: 'Look under the ground.' },
      { ask: 'Which part carries water up the plant? Tap it.', part: 'stem', hint: 'It is long and thin, like a straw.' },
      { ask: 'Which part makes food using sunlight? Tap it.', part: 'leaves', hint: 'They are flat and green to catch the light.' },
      { ask: 'Which part makes the seeds? Tap it.', part: 'flower', hint: 'Bees love to visit it.' },
      { ask: 'Which part holds the plant firmly in the ground? Tap it.', part: 'roots', hint: 'They spread out in the soil like an anchor.' },
      { ask: 'Oh no, the plant is drooping! Give it what it needs.', need: 'water' },
      { ask: 'The leaves have gone pale and yellow. Give the plant what it needs.', need: 'light' }
    ];
    const svg = ui.svg(400, 270, 'A flowering plant you can water and give light to');

    function draw() {
      ui.clear(svg);
      const tx = 200 + 45 * droop, ty = 70 + 45 * droop;             // the top of the stem
      const px = 200 + 11.25 * droop, py = 112.5 + 0.25 * ty;       // where the leaves join the stem
      const lean = 20 - 60 * droop;
      const leafFill = light ? c.green : c.amberSoft, leafLine = light ? c.greenDark : c.amber;
      const glow = k => (picked === k ? c.blue : null);
      svg.append(
        ui.s('rect', { x: 0, y: 0, width: 400, height: 190, fill: light ? c.blueSoft : c.line }),
        ui.s('rect', { x: 0, y: 190, width: 400, height: 80, fill: water ? c.amberSoft : c.grid, stroke: c.amberDark }),
        txt(ui, 70, 238, water ? 'Wet soil' : 'Dry soil', { 'font-weight': 700, fill: water ? c.blueDark : c.muted }));
      if (light) svg.append(ui.s('circle', { cx: 345, cy: 42, r: 24, fill: c.amberSoft, stroke: c.amber, 'stroke-width': 3 }), txt(ui, 345, 84, 'Sunlight', { fill: c.amberDark, 'font-weight': 700 }));
      else svg.append(txt(ui, 340, 46, 'In the dark', { 'font-weight': 700 }));

      const roots = tap(ui, 'Roots', () => pick('roots'), hit(ui, 150, 192, 100, 70));
      [[200, 190, 158, 236], [200, 190, 200, 254], [200, 190, 242, 236], [186, 206, 172, 216], [214, 206, 228, 216]].forEach(([x1, y1, x2, y2], i) =>
        roots.append(ui.s('line', { x1, y1, x2, y2, stroke: glow('roots') || c.amberDark, 'stroke-width': i < 3 ? 4 : 2.5, 'stroke-linecap': 'round' })));
      const stem = tap(ui, 'Stem', () => pick('stem'), hit(ui, 184, ty + 18, 32 + 45 * droop, 172 - ty),
        ui.s('path', { d: `M200 190 Q200 130 ${tx} ${ty}`, fill: 'none', stroke: glow('stem') || (light ? c.greenDark : c.amber), 'stroke-width': 7, 'stroke-linecap': 'round' }));
      const leaves = tap(ui, 'Leaves', () => pick('leaves'), hit(ui, px - 56, py - 20, 112, 44),
        ui.s('ellipse', { cx: px - 28, cy: py, rx: 28, ry: 11, fill: leafFill, stroke: glow('leaves') || leafLine, 'stroke-width': 2, transform: `rotate(${lean} ${px} ${py})` }),
        ui.s('ellipse', { cx: px + 28, cy: py, rx: 28, ry: 11, fill: leafFill, stroke: glow('leaves') || leafLine, 'stroke-width': 2, transform: `rotate(${-lean} ${px} ${py})` }));
      const flower = tap(ui, 'Flower', () => pick('flower'), hit(ui, tx - 24, ty - 24, 48, 48));
      for (let i = 0; i < 5; i++) {
        const a = i * 2 * Math.PI / 5 - Math.PI / 2;
        flower.append(ui.s('circle', { cx: tx + 13 * Math.cos(a), cy: ty + 13 * Math.sin(a), r: 9, fill: c.violetSoft, stroke: glow('flower') || c.violet, 'stroke-width': 1.5 }));
      }
      flower.append(ui.s('circle', { cx: tx, cy: ty, r: 7, fill: c.amber }));
      svg.append(roots, stem, leaves, flower);
      // Drops of water on their way up: in at the roots, up the stem, out to the leaves.
      if (water) [[160, 232], [200, 248], [240, 232], [200, 200], [200, 172], [px, py + 14]].forEach(([x, y]) =>
        svg.append(ui.s('circle', { cx: x, cy: y, r: 4, fill: c.blue, stroke: c.paper, 'pointer-events': 'none' })));
      if (water) svg.append(txt(ui, 325, 238, 'Water travels up', { fill: c.blueDark, 'font-weight': 700 }));
      if (picked) svg.append(
        ui.s('rect', { x: 20, y: 14, width: 100, height: 28, rx: 6, fill: c.paper, stroke: c.blue, 'stroke-width': 1.5 }),
        txt(ui, 70, 33, parts[picked].name, { 'font-size': 14, 'font-weight': 700, fill: c.blueDark }));
    }

    function tell() {
      if (task) ui.say(task.ask);
      else if (water && light) ui.say('Water and light: the plant stands tall and green. Tap a part to see its job.');
      else if (light) ui.say('No water! The roots have nothing to drink, so the plant droops.');
      else if (water) ui.say('No light! The leaves cannot make food, so they turn pale and yellow.');
      else ui.say('No water and no light. A plant cannot stay alive like this.');
    }

    function pick(key) {
      picked = key; draw();
      if (task && task.part === key) { ui.say(`Yes! ${parts[key].job}`, 'good'); task = null; }
      else if (task && task.part) ui.say(`That is the ${parts[key].name.toLowerCase()}. ${task.hint}`.replace('That is the leaves', 'Those are the leaves').replace('That is the roots', 'Those are the roots'), 'try');
      else ui.say(parts[key].job);
    }

    function settle() {
      bWater.textContent = water ? 'Stop watering' : 'Water the plant';
      bLight.textContent = light ? 'Put it in the dark' : 'Put it in the light';
      const from = droop, to = water ? 0 : 1, mine = ++run;
      ui.tween(450, t => { if (mine === run) { droop = from + (to - from) * t; draw(); } });
    }

    function care(what) {
      if (what === 'water') water = !water; else light = !light;
      settle();
      if (task && task.need && water && light) {
        ui.say(task.need === 'water' ? 'You watered it! The roots drink, the stem carries the water up, and the plant stands tall again.'
          : 'Sunlight is back! The leaves can make food again, so they turn green.', 'good');
        task = null;
      }
      else if (task && task.need) ui.say(!water ? 'It is drooping. What does a thirsty plant need?' : 'The leaves are pale and yellow. What do leaves need to make food?', 'try');
      else tell();
    }

    ui.button('Give me one to try', () => {
      task = another(ui, tasks, task); picked = null;
      if (task.need === 'water') { water = false; light = true; }
      if (task.need === 'light') { water = true; light = false; }
      settle(); tell();
    }, { primary: true });
    const bWater = ui.button('', () => care('water'));
    const bLight = ui.button('', () => care('light'));
    settle(); tell();
  });

  // ---------------------------------------------------------------------------------------------
  // y3-body-explorer: three small activities. Skeleton: tap a bone to see its job. Arm: bend and
  // straighten it and watch the two muscles take turns. Food plate: pick foods for the body's jobs.
  // config: { start: 'skeleton' | 'arm' | 'plate' }
  M.register('y3-body-explorer', (ui, config) => {
    const c = ui.colors;
    let mode = ['skeleton', 'arm', 'plate'].includes(config.start) ? config.start : 'skeleton';
    let task = null, picked = null, bend = 0, pulled = null, run = 0, plate = [];
    const svg = ui.svg(400, 270, 'Your body: a skeleton, arm muscles and a food plate');

    const bones = {
      skull: { name: 'Skull', that: 'That is the skull.', job: 'Your skull is like a hard helmet. It protects your brain.' },
      ribs: { name: 'Ribs', that: 'Those are the ribs.', job: 'Your ribs make a cage. It protects your heart and lungs.' },
      spine: { name: 'Backbone', that: 'That is the backbone.', job: 'Your backbone (spine) holds your body up straight.' },
      arms: { name: 'Arm bones', that: 'Those are the arm bones.', job: 'Arm bones meet at the elbow. A place where bones meet is called a joint. It lets your arm bend.' },
      legs: { name: 'Leg bones', that: 'Those are the leg bones.', job: 'Strong leg bones hold you up. They bend at the knee so you can walk and run.' }
    };
    const boneTasks = [
      { ask: 'Tap the bone that protects your brain.', key: 'skull', hint: 'Look at the very top, inside the head.' },
      { ask: 'Tap the bones that protect your heart and lungs.', key: 'ribs', hint: 'Look for bones that curve round the chest like a cage.' },
      { ask: 'Tap the bone that holds your body up straight.', key: 'spine', hint: 'It runs down the middle of your back.' },
      { ask: 'Tap the bones that bend at the knee.', key: 'legs', hint: 'You stand on them.' },
      { ask: 'Tap the bones that bend at the elbow.', key: 'arms', hint: 'They hang from your shoulders.' }
    ];
    const muscles = {
      biceps: 'Biceps: the muscle on the front of your upper arm. It pulls to bend your elbow.',
      triceps: 'Triceps: the muscle on the back of your upper arm. It pulls to straighten your elbow.'
    };
    const groups = {
      energy: { label: 'Energy to run and play', does: 'gives you energy to run and play', fill: c.amberSoft, line: c.amber, ink: c.amberDark },
      grow: { label: 'Grow and mend (protein)', does: 'has protein to help you grow and mend', fill: c.violetSoft, line: c.violet, ink: c.violetDark },
      healthy: { label: 'Stay healthy (vitamins)', does: 'has vitamins that keep you healthy', fill: c.greenSoft, line: c.green, ink: c.greenDark },
      bones: { label: 'Strong bones (calcium)', does: 'has calcium for strong bones and teeth', fill: c.blueSoft, line: c.blue, ink: c.blueDark }
    };
    const foods = ui.shuffle([['Bread', 'energy'], ['Pasta', 'energy'], ['Rice', 'energy'], ['Chicken', 'grow'], ['Eggs', 'grow'], ['Beans', 'grow'],
      ['Apple', 'healthy'], ['Carrot', 'healthy'], ['Broccoli', 'healthy'], ['Milk', 'bones'], ['Cheese', 'bones'], ['Yoghurt', 'bones']]).map(([name, group]) => ({ name, group }));
    const plateTasks = [
      { ask: 'Mia has a football match. Add a food that gives her energy.', group: 'energy', hint: 'Try bread, pasta or rice.' },
      { ask: 'Sam grazed his knee. Add a food that helps his body grow and mend.', group: 'grow', hint: 'Try chicken, eggs or beans.' },
      { ask: 'Add a food that helps make strong bones and teeth.', group: 'bones', hint: 'Think of foods made from milk.' },
      { ask: 'Add a food full of vitamins to keep you healthy.', group: 'healthy', hint: 'Look for a fruit or a vegetable.' },
      { ask: 'Build a balanced plate: one food for each of the 4 jobs.', all: true }
    ];

    function drawSkeleton() {
      const line = k => (picked === k ? c.teal : c.muted);
      const bone = (k, x1, y1, x2, y2, w) => ui.s('line', { x1, y1, x2, y2, stroke: line(k), 'stroke-width': w || 6, 'stroke-linecap': 'round' });
      const joint = (x, y) => ui.s('circle', { cx: x, cy: y, r: 4.5, fill: c.paper, stroke: c.ink });
      const spine = tap(ui, 'Backbone', () => pickBone('spine'), hit(ui, 185, 134, 30, 46), bone('spine', 200, 62, 200, 178, 7));
      const skull = tap(ui, 'Skull', () => pickBone('skull'), hit(ui, 176, 14, 48, 50),
        ui.s('circle', { cx: 200, cy: 40, r: 22, fill: c.paper, stroke: line('skull'), 'stroke-width': 4 }),
        ui.s('circle', { cx: 192, cy: 38, r: 4, fill: c.ink }), ui.s('circle', { cx: 208, cy: 38, r: 4, fill: c.ink }),
        ui.s('line', { x1: 193, y1: 52, x2: 207, y2: 52, stroke: c.ink, 'stroke-width': 2 }));
      const ribs = tap(ui, 'Ribs', () => pickBone('ribs'), hit(ui, 164, 82, 72, 50));
      [28, 33, 35, 32].forEach((rx, i) => ribs.append(ui.s('ellipse', { cx: 200, cy: 90 + i * 11.5, rx, ry: 5, fill: 'none', stroke: line('ribs'), 'stroke-width': 3.5 })));
      const arms = tap(ui, 'Arm bones', () => pickBone('arms'), hit(ui, 126, 70, 38, 110), hit(ui, 236, 70, 38, 110),
        bone('arms', 166, 76, 146, 126), bone('arms', 146, 126, 138, 172), bone('arms', 234, 76, 254, 126), bone('arms', 254, 126, 262, 172),
        joint(146, 126), joint(254, 126));
      const legs = tap(ui, 'Leg bones', () => pickBone('legs'), hit(ui, 164, 182, 72, 84),
        bone('legs', 182, 184, 218, 184), bone('legs', 182, 184, 178, 224), bone('legs', 178, 224, 178, 262),
        bone('legs', 218, 184, 222, 224), bone('legs', 222, 224, 222, 262), joint(178, 224), joint(222, 224));
      svg.append(spine, ribs, skull, arms, legs,
        txt(ui, 62, 30, 'Tap a bone', { 'font-weight': 700, fill: c.muted }),
        txt(ui, 108, 130, 'elbow', { 'font-size': 11, fill: c.muted }), txt(ui, 254, 228, 'knee', { 'font-size': 11, fill: c.muted }));
      if (picked) svg.append(
        ui.s('rect', { x: 280, y: 14, width: 108, height: 28, rx: 6, fill: c.tealSoft, stroke: c.teal }),
        txt(ui, 334, 33, bones[picked].name, { 'font-size': 13, 'font-weight': 700, fill: c.tealDark }));
    }

    function drawArm() {
      const a = bend * 100 * Math.PI / 180, cos = Math.cos(a), sin = Math.sin(a);
      const hx = 210 + 130 * cos, hy = 150 - 130 * sin;
      const b = { cx: 140, rx: 52 - 12 * bend, ry: 7 + 11 * bend }, t = { cx: 140, rx: 44 + 10 * bend, ry: 13 - 7 * bend };
      b.cy = 141 - b.ry; t.cy = 159 + t.ry;
      const fill = k => (pulled === k ? c.red : c.redSoft), ink = k => (pulled === k ? c.red : c.muted);
      const word = k => (pulled === null ? 'resting' : pulled === k ? 'PULLING, short and fat' : 'relaxed, long and thin');
      svg.append(
        ui.s('line', { x1: b.cx + b.rx, y1: b.cy, x2: 210 + 34 * cos, y2: 150 - 34 * sin, stroke: c.red, 'stroke-width': 2.5 }),
        ui.s('line', { x1: t.cx + t.rx, y1: t.cy, x2: 210 - 14 * cos, y2: 150 + 14 * sin, stroke: c.red, 'stroke-width': 2.5 }),
        ui.s('line', { x1: 70, y1: 150, x2: 210, y2: 150, stroke: c.line, 'stroke-width': 13, 'stroke-linecap': 'round' }),
        ui.s('line', { x1: 210 - 14 * cos, y1: 150 + 14 * sin, x2: hx, y2: hy, stroke: c.line, 'stroke-width': 11, 'stroke-linecap': 'round' }),
        ui.s('circle', { cx: hx, cy: hy, r: 13, fill: c.amberSoft, stroke: c.amber, 'stroke-width': 2 }),
        ui.s('circle', { cx: 210, cy: 150, r: 8, fill: c.paper, stroke: c.ink, 'stroke-width': 2 }),
        ui.s('circle', { cx: 66, cy: 150, r: 11, fill: c.paper, stroke: c.ink, 'stroke-width': 2 }),
        txt(ui, 40, 178, 'shoulder', { 'font-size': 11, fill: c.muted }), txt(ui, 226, 178, 'elbow (a joint)', { 'font-size': 11, fill: c.muted, 'text-anchor': 'start' }),
        tap(ui, 'Biceps muscle', () => pickMuscle('biceps'), hit(ui, 84, 96, 112, 46),
          ui.s('ellipse', { cx: b.cx, cy: b.cy, rx: b.rx, ry: b.ry, fill: fill('biceps'), stroke: c.red, 'stroke-width': 2 })),
        tap(ui, 'Triceps muscle', () => pickMuscle('triceps'), hit(ui, 84, 158, 112, 46),
          ui.s('ellipse', { cx: t.cx, cy: t.cy, rx: t.rx, ry: t.ry, fill: fill('triceps'), stroke: c.red, 'stroke-width': 2 })),
        ui.s('rect', { x: 20, y: 214, width: 360, height: 48, rx: 6, fill: c.paper, stroke: c.line }),
        txt(ui, 200, 233, `Biceps (top muscle): ${word('biceps')}`, { 'font-weight': 700, fill: ink('biceps') }),
        txt(ui, 200, 252, `Triceps (bottom muscle): ${word('triceps')}`, { 'font-weight': 700, fill: ink('triceps') }));
    }

    function drawPlate() {
      foods.forEach((f, i) => {
        const x = 12 + (i % 4) * 96, y = 8 + Math.floor(i / 4) * 32, on = plate.includes(f), g = groups[f.group];
        svg.append(tap(ui, `${f.name}${on ? ', on the plate' : ''}`, () => toggleFood(f),
          ui.s('rect', { x, y, width: 88, height: 26, rx: 13, fill: on ? g.fill : c.paper, stroke: on ? g.line : c.line, 'stroke-width': 1.5 }),
          txt(ui, x + 44, y + 17, f.name, { 'font-weight': on ? 700 : 500, fill: on ? g.ink : c.ink })));
      });
      svg.append(
        ui.s('circle', { cx: 100, cy: 188, r: 72, fill: c.paper, stroke: c.line, 'stroke-width': 3 }),
        ui.s('circle', { cx: 100, cy: 188, r: 58, fill: 'none', stroke: c.grid, 'stroke-width': 2 }));
      if (!plate.length) svg.append(txt(ui, 100, 184, 'Tap foods to', { fill: c.muted }), txt(ui, 100, 200, 'fill your plate', { fill: c.muted }));
      plate.forEach((f, i) => svg.append(txt(ui, 100, 192 - (plate.length - 1) * 9 + i * 18, f.name, { 'font-size': 13, 'font-weight': 700, fill: groups[f.group].ink })));
      Object.keys(groups).forEach((k, i) => {
        const g = groups[k], done = plate.some(f => f.group === k), y = 118 + i * 36;
        svg.append(
          ui.s('rect', { x: 196, y, width: 194, height: 28, rx: 6, fill: done ? g.fill : c.paper, stroke: done ? g.line : c.line }),
          txt(ui, 206, y + 18, `${done ? '✓' : '○'} ${g.label}`, { 'text-anchor': 'start', 'font-size': 11.5, 'font-weight': 700, fill: done ? g.ink : c.muted }));
      });
    }

    function draw() { ui.clear(svg); if (mode === 'skeleton') drawSkeleton(); else if (mode === 'arm') drawArm(); else drawPlate(); }
    const covered = () => Object.keys(groups).filter(k => plate.some(f => f.group === k)).length;

    function pickBone(key) {
      picked = key; draw();
      if (task && task.key === key) { ui.say(`Yes! ${bones[key].job}`, 'good'); task = null; }
      else if (task) ui.say(`${bones[key].that} ${task.hint}`, 'try');
      else ui.say(bones[key].job);
    }

    function pickMuscle(key) {
      if (task && task.key === key) { ui.say(`Yes! The ${key} pulled the bone. A muscle can only pull, so the other muscle has to pull it back.`, 'good'); task = null; }
      else if (task) ui.say('That one relaxed and went long and thin. Look for the muscle that got short and fat.', 'try');
      else ui.say(muscles[key]);
    }

    function move(to, after) {
      if (mode !== 'arm') return;
      if (Math.abs(bend - to) < 0.01) { ui.say(to ? 'The arm is already bent. Try straightening it.' : 'The arm is already straight. Try bending it.', 'try'); return; }
      pulled = to > bend ? 'biceps' : 'triceps';
      const from = bend, mine = ++run;
      if (!after) ui.say(to ? 'The biceps pulls and gets short and fat. The triceps relaxes. The arm bends!' : 'Now the triceps pulls and the biceps relaxes. The arm straightens!');
      ui.tween(600, t => { if (mine === run && mode === 'arm') { bend = from + (to - from) * t; draw(); } }, () => { if (mine === run && after) after(); });
    }

    function toggleFood(f) {
      const on = plate.includes(f), g = groups[f.group];
      if (!on && plate.length >= 5) { ui.say('The plate is full. Tap a food on it to take it off.', 'try'); return; }
      plate = on ? plate.filter(p => p !== f) : plate.concat(f);
      draw();
      if (on) ui.say(task ? task.ask : `${f.name} is off the plate.`);
      else if (task && task.group === f.group) { ui.say(`Yes! ${f.name} ${g.does}.`, 'good'); task = null; }
      else if (task && task.group) ui.say(`${f.name} ${g.does}. That is a different job. ${task.hint}`, 'try');
      else if (task && covered() === 4) { ui.say('A balanced plate! It has a food for all 4 jobs.', 'good'); task = null; }
      else if (task) ui.say(`${f.name} ${g.does}. ${covered()} of 4 jobs done. Which job is missing?`);
      else ui.say(`${f.name} ${g.does}.`);
    }

    function show(next) {
      mode = next; task = null; picked = null; run++;
      showIf(bBend, mode === 'arm'); showIf(bStraight, mode === 'arm'); showIf(bClear, mode === 'plate');
      draw();
      if (mode === 'skeleton') ui.say('Your skeleton holds you up, protects soft parts and helps you move. Tap a bone!');
      else if (mode === 'arm') ui.say('Bend and straighten the arm. Watch the two muscles take turns to pull.');
      else ui.say('Tap foods to fill the plate. Each kind of food does a different job for your body.');
    }

    ui.choices([{ value: 'skeleton', label: 'Skeleton' }, { value: 'arm', label: 'Arm muscles' }, { value: 'plate', label: 'Food plate' }], mode, show);
    ui.breakRow();
    ui.button('Give me one to try', () => {
      if (mode === 'skeleton') { task = another(ui, boneTasks, task); picked = null; draw(); ui.say(task.ask); }
      else if (mode === 'arm') {
        const to = bend < 0.5 ? 1 : 0;
        task = { key: to ? 'biceps' : 'triceps' };
        ui.say('Watch the arm...');
        move(to, () => ui.say(to ? 'The arm just bent. Tap the muscle that pulled it.' : 'The arm just straightened. Tap the muscle that pulled it.'));
      }
      else { task = another(ui, plateTasks, task); plate = []; draw(); ui.say(task.ask); }
    }, { primary: true });
    const bBend = ui.button('Bend the arm', () => { task = null; move(1); });
    const bStraight = ui.button('Straighten the arm', () => { task = null; move(0); });
    const bClear = ui.button('Clear the plate', () => { if (mode === 'plate') { plate = []; draw(); ui.say(task ? task.ask : 'The plate is empty.'); } });
    show(mode);
  });

  // ---------------------------------------------------------------------------------------------
  // y3-rocks-light-magnets: three small activities. Shadows: move a puppet between a torch and a
  // screen. Rocks: sort a rock into its group from the clues. Magnets: poles, and what a magnet pulls.
  // config: { start: 'shadows' | 'rocks' | 'magnets' }
  M.register('y3-rocks-light-magnets', (ui, config) => {
    const c = ui.colors;
    let mode = ['shadows', 'rocks', 'magnets'].includes(config.start) ? config.start : 'shadows';
    let task = null, run = 0;
    let steps = 5, card = true;                        // shadows: 1 (next to the torch) to 10; card or clear plastic
    let rock = null, sorted = false;                   // rocks
    let flipped = false, gap = 10, tested = {};        // magnets
    const svg = ui.svg(400, 250, 'Shadows, rocks and magnets');

    const puppetX = () => 110 + (steps - 1) * 20;
    const shadowCm = () => Math.round(4 * 325 / (puppetX() - 40));
    const shadowTasks = [
      { ask: 'Make the shadow as BIG as you can.', done: () => card && steps === 1, hint: () => (card ? 'Can the puppet go any nearer to the torch?' : 'There is no shadow. Swap back to the card puppet.') },
      { ask: 'Make the shadow as SMALL as you can.', done: () => card && steps === 10, hint: () => (card ? 'Move the puppet away from the torch, towards the screen.' : 'There is no shadow at all now. Swap back to the card puppet.') },
      { ask: 'Make the shadow disappear.', done: () => !card, hint: () => 'The light has to get through. Try a different puppet.' },
      { ask: 'Make a shadow about 10 cm tall.', done: () => card && shadowCm() === 10, hint: () => (!card ? 'There is no shadow. Swap back to the card puppet.' : shadowCm() > 10 ? 'Too big. Move the puppet away from the torch.' : 'Too small. Move the puppet nearer the torch.') }
    ];
    const kinds = {
      igneous: { name: 'Igneous', lines: ['made from hot,', 'melted rock'], clue: 'Clue: it was once hot, melted rock that cooled.' },
      sedimentary: { name: 'Sedimentary', lines: ['bits pressed', 'into layers'], clue: 'Clue: it was made from layers of tiny bits, pressed together.' },
      metamorphic: { name: 'Metamorphic', lines: ['changed by heat', 'and squeezing'], clue: 'Clue: it started as another rock, then heat and squeezing changed it.' }
    };
    const rocks = [
      { name: 'Granite', kind: 'igneous', look: 'speckles', fill: c.redSoft, clues: ['Very hard, with sparkly speckles.', 'Melted rock cooled deep underground.'] },
      { name: 'Basalt', kind: 'igneous', look: 'speckles', fill: c.muted, clues: ['Dark and heavy.', 'Lava from a volcano cooled quickly.'] },
      { name: 'Pumice', kind: 'igneous', look: 'holes', fill: c.grid, clues: ['So full of holes it can float!', 'Frothy lava cooled very fast.'] },
      { name: 'Sandstone', kind: 'sedimentary', look: 'layers', fill: c.amberSoft, clues: ['Feels gritty, with stripy layers.', 'Sand grains were pressed together.'] },
      { name: 'Chalk', kind: 'sedimentary', look: 'layers', fill: c.paper, clues: ['Soft, white and crumbly.', 'Tiny shells from the sea, pressed.'] },
      { name: 'Limestone', kind: 'sedimentary', look: 'fossil', fill: c.grid, clues: ['You can often find fossils in it.', 'Layers of shells on the sea bed.'] },
      { name: 'Marble', kind: 'metamorphic', look: 'swirls', fill: c.paper, clues: ['Smooth, with swirly patterns.', 'It was limestone, baked and squeezed.'] },
      { name: 'Slate', kind: 'metamorphic', look: 'sheets', fill: c.line, clues: ['Splits into thin, flat sheets.', 'It was mud rock, squeezed very hard.'] }
    ];
    const things = ui.shuffle([
      { name: 'Iron nail', stuff: 'Iron', pulls: true, metal: true }, { name: 'Steel paper clip', stuff: 'Steel', pulls: true, metal: true },
      { name: 'Aluminium foil', stuff: 'Aluminium', pulls: false, metal: true }, { name: 'Copper wire', stuff: 'Copper', pulls: false, metal: true },
      { name: 'Plastic ruler', stuff: 'Plastic', pulls: false, metal: false }, { name: 'Wooden pencil', stuff: 'Wood', pulls: false, metal: false }]);
    const magnetTasks = [
      { ask: 'Make the two magnets push apart.', pole: true }, { ask: 'Make the two magnets pull together.', pole: false },
      { ask: 'Tap something the magnet will pull.', want: t => t.pulls, hint: () => 'Look for something made of iron or steel.' },
      { ask: 'Tap a METAL thing the magnet will NOT pull.', want: t => t.metal && !t.pulls, hint: t => (t.pulls ? 'That one sticks to the magnet! Find a metal that stays still.' : 'That is not a metal. Look for a metal one.') }
    ];

    function drawShadows() {
      const x = puppetX(), half = 18 * 325 / (x - 40);
      svg.append(
        ui.s('polygon', { points: '40,125 365,15 365,235', fill: c.amberSoft }),
        ui.s('rect', { x: 365, y: 15, width: 10, height: 220, fill: c.paper, stroke: c.muted }),
        txt(ui, 376, 247, 'screen', { 'font-size': 11, fill: c.muted, 'text-anchor': 'end' }));
      if (card) svg.append(
        ui.s('polygon', { points: `${x},107 365,${125 - half} 365,${125 + half} ${x},143`, fill: c.muted, opacity: 0.55 }),
        ui.s('rect', { x: 365, y: 125 - half, width: 10, height: 2 * half, fill: c.ink }));
      svg.append(
        ui.s('line', { x1: 40, y1: 125, x2: 365, y2: 125 - half, stroke: c.amber, 'stroke-width': 1.5, 'stroke-dasharray': '5 4' }),
        ui.s('line', { x1: 40, y1: 125, x2: 365, y2: 125 + half, stroke: c.amber, 'stroke-width': 1.5, 'stroke-dasharray': '5 4' }),
        ui.s('rect', { x: 6, y: 114, width: 26, height: 22, rx: 4, fill: c.amber, stroke: c.amberDark }),
        ui.s('polygon', { points: '32,116 42,110 42,140 32,134', fill: c.amberDark }),
        txt(ui, 24, 156, 'torch', { 'font-size': 11, fill: c.amberDark, 'font-weight': 700 }),
        ui.s('circle', { cx: x, cy: 114, r: 7, fill: card ? c.violet : 'none', stroke: card ? c.violetDark : c.blue, 'stroke-width': 2, 'stroke-dasharray': card ? null : '3 2' }),
        ui.s('rect', { x: x - 5, y: 121, width: 10, height: 22, rx: 3, fill: card ? c.violet : 'none', stroke: card ? c.violetDark : c.blue, 'stroke-width': 2, 'stroke-dasharray': card ? null : '3 2' }),
        ui.s('line', { x1: x, y1: 143, x2: x, y2: 200, stroke: c.muted, 'stroke-width': 2 }),
        txt(ui, x, 214, card ? 'card puppet' : 'clear plastic', { 'font-size': 11, 'font-weight': 700, fill: card ? c.violetDark : c.blueDark }),
        txt(ui, x, 227, '4 cm tall', { 'font-size': 11, fill: c.muted }),
        ui.s('rect', { x: 100, y: 6, width: 200, height: 24, rx: 6, fill: c.paper, stroke: c.line }),
        txt(ui, 200, 23, card ? `Shadow: about ${shadowCm()} cm tall` : 'No shadow: light goes through', { 'font-weight': 700 }));
    }

    function drawRocks() {
      const r = rock, k = c.muted;
      svg.append(
        ui.s('rect', { x: 10, y: 8, width: 380, height: 112, rx: 8, fill: c.paper, stroke: c.line }),
        ui.s('path', { d: 'M30 78 Q26 40 62 30 Q100 18 126 44 Q142 70 122 96 Q84 112 46 102 Q32 96 30 78 Z', fill: r.fill, stroke: c.ink, 'stroke-width': 2 }));
      if (r.look === 'speckles') [[52, 52], [70, 40], [92, 46], [112, 60], [60, 74], [84, 66], [104, 84], [72, 92], [46, 88], [96, 32]].forEach(([x, y], i) => svg.append(ui.s('circle', { cx: x, cy: y, r: i % 2 ? 2.5 : 3.5, fill: i % 3 ? c.ink : c.paper })));
      if (r.look === 'holes') [[54, 54], [74, 42], [98, 50], [112, 70], [62, 78], [86, 70], [100, 90], [74, 94]].forEach(([x, y], i) => svg.append(ui.s('circle', { cx: x, cy: y, r: i % 2 ? 4 : 6, fill: c.paper, stroke: k })));
      if (r.look === 'layers' || r.look === 'fossil') [48, 64, 80, 94].forEach((y, i) => svg.append(ui.s('line', { x1: 36 + i * 2, y1: y, x2: 126 - i * 3, y2: y, stroke: r.fill === c.amberSoft ? c.amber : k, 'stroke-width': 2 })));
      if (r.look === 'fossil') svg.append(ui.s('circle', { cx: 80, cy: 64, r: 13, fill: c.paper, stroke: c.ink, 'stroke-width': 2 }), ui.s('circle', { cx: 83, cy: 66, r: 7, fill: 'none', stroke: c.ink, 'stroke-width': 2 }), ui.s('circle', { cx: 85, cy: 67, r: 2, fill: c.ink }));
      if (r.look === 'swirls') [44, 62, 80].forEach(y => svg.append(ui.s('path', { d: `M38 ${y} Q58 ${y - 14} 80 ${y} T122 ${y}`, fill: 'none', stroke: k, 'stroke-width': 2.5 })));
      if (r.look === 'sheets') [42, 54, 66, 78, 90].forEach(y => svg.append(ui.s('line', { x1: 38, y1: y, x2: 124, y2: y + 6, stroke: c.ink, 'stroke-width': 1.5 })));
      svg.append(
        txt(ui, 150, 40, r.name, { 'text-anchor': 'start', 'font-size': 17, 'font-weight': 700 }),
        txt(ui, 150, 64, r.clues[0], { 'text-anchor': 'start', 'font-size': 11.5 }), txt(ui, 150, 84, r.clues[1], { 'text-anchor': 'start', 'font-size': 11.5 }),
        txt(ui, 150, 108, sorted ? `It is ${kinds[r.kind].name.toLowerCase()} rock.` : 'Which group does it belong to?', { 'text-anchor': 'start', 'font-weight': 700, fill: sorted ? c.greenDark : c.blueDark }));
      Object.keys(kinds).forEach((key, i) => {
        const x = 10 + i * 130, right = sorted && key === r.kind;
        svg.append(tap(ui, `${kinds[key].name}: ${kinds[key].lines.join(' ')}`, () => sortRock(key),
          ui.s('rect', { x, y: 138, width: 120, height: 100, rx: 8, fill: right ? c.greenSoft : c.blueSoft, stroke: right ? c.green : c.blue, 'stroke-width': 1.5 }),
          txt(ui, x + 60, 166, kinds[key].name, { 'font-size': 14, 'font-weight': 700, fill: right ? c.greenDark : c.blueDark }),
          txt(ui, x + 60, 192, kinds[key].lines[0], { 'font-size': 11.5 }), txt(ui, x + 60, 208, kinds[key].lines[1], { 'font-size': 11.5 }),
          txt(ui, x + 60, 229, right ? '✓ Correct' : 'Tap to choose', { 'font-size': 11, fill: right ? c.greenDark : c.muted })));
      });
    }

    function drawMagnets() {
      const bar = (x, left, right) => [[left, x], [right, x + 45]].forEach(([pole, px]) => svg.append(
        ui.s('rect', { x: px, y: 20, width: 45, height: 32, fill: pole === 'N' ? c.red : c.blue, stroke: c.ink }),
        txt(ui, px + 22.5, 42, pole, { 'font-size': 16, 'font-weight': 700, fill: c.paper })));
      bar(60, 'S', 'N'); bar(150 + gap, flipped ? 'N' : 'S', flipped ? 'S' : 'N');
      svg.append(txt(ui, 200, 76, flipped ? 'N meets N. Same poles push apart (repel).' : 'N meets S. Different poles pull together (attract).', { 'font-weight': 700, fill: flipped ? c.amberDark : c.tealDark }),
        txt(ui, 200, 98, 'Now hold a magnet near each thing. Tap one to test it:', { 'font-size': 11.5, fill: c.muted }));
      things.forEach((t, i) => {
        const x = 14 + (i % 3) * 126, y = 108 + Math.floor(i / 3) * 68, seen = tested[t.name], stuck = seen && t.pulls;
        svg.append(tap(ui, `Test the ${t.name.toLowerCase()}`, () => testThing(t),
          ui.s('rect', { x, y, width: 120, height: 58, rx: 8, fill: stuck ? c.tealSoft : seen ? c.grid : c.paper, stroke: stuck ? c.teal : c.line, 'stroke-width': 1.5 }),
          txt(ui, x + 60, y + 24, t.name, { 'font-size': 12.5, 'font-weight': 700 }),
          txt(ui, x + 60, y + 44, stuck ? 'It sticks!' : seen ? 'No pull' : 'Tap to test', { 'font-size': 11.5, 'font-weight': seen ? 700 : 500, fill: stuck ? c.tealDark : c.muted })));
      });
    }

    function draw() { ui.clear(svg); if (mode === 'shadows') drawShadows(); else if (mode === 'rocks') drawRocks(); else drawMagnets(); }

    function checkShadow(note) {
      if (task && task.done && task.done()) {
        ui.say(!card ? 'You did it! Clear plastic lets light through, so there is no shadow.'
          : `You did it! The shadow is about ${shadowCm()} cm tall. ${steps <= 5 ? 'Near the torch, the shadow is big.' : 'Far from the torch, the shadow is small.'}`, 'good');
        task = null;
      }
      else if (task && task.done) ui.say(`${task.ask} ${task.hint()}`, 'try');
      else ui.say(note);
    }

    function sortRock(key) {
      if (mode !== 'rocks') return;
      if (key === rock.kind) { sorted = true; draw(); ui.say(`Yes! ${rock.name} is ${kinds[key].name.toLowerCase()} rock.${rock.look === 'fossil' ? ' Fossils are found in sedimentary rock.' : ''} Press "Give me one to try" for another rock.`, 'good'); }
      else ui.say(`Not ${kinds[key].name.toLowerCase()} this time. ${kinds[rock.kind].clue}`, 'try');
    }

    function flip() {
      if (mode !== 'magnets') return;
      flipped = !flipped;
      const from = gap, to = flipped ? 80 : 10, mine = ++run;
      ui.tween(450, t => { if (mine === run && mode === 'magnets') { gap = from + (to - from) * t; draw(); } });
      if (task && task.pole === flipped) { ui.say(flipped ? 'Yes! Two N poles face each other, so the magnets push apart.' : 'Yes! An N pole faces an S pole, so the magnets pull together.', 'good'); task = null; }
      else ui.say(flipped ? 'Same poles (N and N) push each other away. That is called repelling.' : 'Different poles (N and S) pull together. That is called attracting.');
    }

    function testThing(t) {
      tested[t.name] = true; draw();
      const result = t.pulls ? `The ${t.name.toLowerCase()} jumps to the magnet! Iron and steel are magnetic.`
        : t.metal ? `No pull. ${t.stuff} is a metal, but not every metal is magnetic.` : `No pull. ${t.stuff} is not magnetic.`;
      if (task && task.want && task.want(t)) { ui.say(`Yes! ${result}`, 'good'); task = null; }
      else if (task && task.want) ui.say(`${t.pulls ? '' : 'No pull. '}${task.hint(t)}`, 'try');
      else ui.say(result);
    }

    function show(next) {
      mode = next; task = null; run++;
      showIf(slider.input.parentNode, mode === 'shadows'); showIf(bSwap, mode === 'shadows'); showIf(bFlip, mode === 'magnets');
      if (mode === 'rocks' && !rock) rock = ui.pick(rocks);
      if (mode === 'magnets') gap = flipped ? 80 : 10;
      draw();
      if (mode === 'shadows') ui.say('Light travels in straight lines. The puppet blocks it and makes a shadow. Move the puppet!');
      else if (mode === 'rocks') ui.say('Read the clues, then tap the group this rock belongs to.');
      else ui.say('Turn the magnet round to see the poles pull or push. Then test what a magnet pulls.');
    }

    ui.choices([{ value: 'shadows', label: 'Shadows' }, { value: 'rocks', label: 'Rock sorter' }, { value: 'magnets', label: 'Magnets' }], mode, show);
    ui.breakRow();
    ui.button('Give me one to try', () => {
      if (mode === 'shadows') { task = another(ui, shadowTasks, task); steps = 5; card = true; slider.set(5); bSwap.textContent = 'Swap to clear plastic'; draw(); ui.say(task.ask); }
      else if (mode === 'rocks') { rock = another(ui, rocks, rock); sorted = false; draw(); ui.say(`Here is ${rock.name.toLowerCase()}. Read the clues, then tap its group.`); }
      else {
        task = another(ui, magnetTasks, task); tested = {};
        if (task.pole !== undefined) { flipped = !task.pole; gap = flipped ? 80 : 10; run++; }
        draw(); ui.say(task.ask);
      }
    }, { primary: true });
    const slider = ui.slider('Steps from the torch', 1, 10, steps, 1, v => {
      if (mode !== 'shadows') return;
      const nearer = v < steps; steps = v; draw();
      checkShadow(!card ? 'Clear plastic lets the light through, so there is no shadow.' : nearer ? `Nearer the torch: the puppet blocks more light. The shadow grows to about ${shadowCm()} cm.` : `Further from the torch: the puppet blocks less light. The shadow shrinks to about ${shadowCm()} cm.`);
    });
    const bSwap = ui.button('Swap to clear plastic', () => {
      if (mode !== 'shadows') return;
      card = !card; bSwap.textContent = card ? 'Swap to clear plastic' : 'Swap to card'; draw();
      checkShadow(card ? 'Card is opaque. It blocks the light, so you get a dark shadow.' : 'Clear plastic is transparent. Light goes through, so there is no shadow.');
    });
    const bFlip = ui.button('Turn the magnet on the right', flip);
    show(mode);
  });
})();
