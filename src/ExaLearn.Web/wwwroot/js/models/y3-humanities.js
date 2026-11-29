// Year 3 working models: geography (UK map and compass, water cycle), history (timeline) and
// computing (robot program). Each is registered with ExaLearnModels.register(key, (ui, config) => { ... }).
(() => {
  // An SVG group a child can press: works with a tap, a click, Enter and Space.
  const tap = (ui, label, fn, ...children) => ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label,
    on: { click: fn, keydown: e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } } } }, ...children);
  // Several lines of SVG text, one under the other.
  const lines = (ui, svg, x, y, list, attrs, gap) => list.forEach((text, i) =>
    svg.append(ui.s('text', { x, y: y + i * (gap || 15), 'font-size': 12, fill: ui.colors.ink, ...attrs, text })));

  // y3-uk-compass: tap the four countries of the UK, or follow compass clues to buried treasure.
  // config: { start: 'map' | 'compass' }
  ExaLearnModels.register('y3-uk-compass', (ui, config) => {
    const c = ui.colors;
    const svg = ui.svg(400, 270, 'A map of the United Kingdom and a compass treasure hunt');
    let mode = config.start === 'compass' ? 'compass' : 'map';

    const countries = [
      { name: 'Scotland', capital: 'Edinburgh', dot: [166, 99], fill: c.blueSoft, stroke: c.blue, where: 'the country at the top of the map, in the north',
        pts: '128,22 160,14 176,22 158,44 186,48 190,70 172,92 182,104 150,116 138,104 144,88 122,84 130,60 116,50 132,40' },
      { name: 'England', capital: 'London', dot: [204, 217], fill: c.amberSoft, stroke: c.amber, where: 'the biggest country, in the south and east',
        pts: '182,104 196,130 204,156 222,176 232,188 226,206 214,214 232,222 218,232 180,236 150,240 118,252 128,238 148,226 160,214 156,196 158,176 162,160 158,138 148,128 150,116' },
      { name: 'Wales', capital: 'Cardiff', dot: [150, 212], fill: c.tealSoft, stroke: c.teal, where: 'the country on the west side of Great Britain, joined to England',
        pts: '158,176 156,196 160,214 146,218 126,216 112,212 126,200 130,188 120,178 136,170' },
      { name: 'Northern Ireland', capital: 'Belfast', dot: [100, 124], fill: c.violetSoft, stroke: c.violet, where: 'the country across the sea to the west, on the island of Ireland',
        pts: '70,112 96,104 108,116 104,136 86,142 66,136 58,124' }
    ];
    let picked = null, mapTask = null;

    const dirs = [
      { k: 'N', name: 'north', dx: 0, dy: -1, hint: 'North is straight up the map.' },
      { k: 'NE', name: 'north-east', dx: 1, dy: -1, hint: 'North-east is halfway between north and east.' },
      { k: 'E', name: 'east', dx: 1, dy: 0, hint: 'East is to the right of the map.' },
      { k: 'SE', name: 'south-east', dx: 1, dy: 1, hint: 'South-east is halfway between south and east.' },
      { k: 'S', name: 'south', dx: 0, dy: 1, hint: 'South is straight down the map.' },
      { k: 'SW', name: 'south-west', dx: -1, dy: 1, hint: 'South-west is halfway between south and west.' },
      { k: 'W', name: 'west', dx: -1, dy: 0, hint: 'West is to the left of the map.' },
      { k: 'NW', name: 'north-west', dx: -1, dy: -1, hint: 'North-west is halfway between north and west.' }
    ];
    let pos = { x: 2, y: 2 }, trail = [], clue = null, found = false;
    const squares = n => `${n} ${n === 1 ? 'square' : 'squares'}`;

    function pickCountry(country) {
      picked = country;
      if (mapTask && mapTask.country === country) {
        mapTask = null;
        ui.say(`Yes! That is ${country.name}. Its capital city is ${country.capital}.`, 'good');
      } else if (mapTask) {
        ui.say(`That is ${country.name}. Its capital city is ${country.capital}. Look again: you want ${mapTask.country.where}.`, 'try');
      } else ui.say(`This is ${country.name}. Its capital city is ${country.capital}.`);
      draw(true);
    }

    // A clue with two walks that ends on the island and away from the start.
    function newClue() {
      for (let tries = 0; tries < 60; tries++) {
        const a = ui.random(0, 7), b = ui.random(0, 7), n = ui.random(1, 2), m = ui.random(1, 2);
        const x = 2 + dirs[a].dx * n + dirs[b].dx * m, y = 2 + dirs[a].dy * n + dirs[b].dy * m;
        if (a === b || (a + 4) % 8 === b || x < 0 || x > 4 || y < 0 || y > 4 || (x === 2 && y === 2)) continue;
        return { legs: [[a, n], [b, m]], x, y };
      }
      return { legs: [[1, 2], [4, 1]], x: 4, y: 1 };
    }

    function walk(d) {
      const x = pos.x + d.dx, y = pos.y + d.dy;
      if (found) { ui.say('You have the treasure! Press "Give me one to try" for a new clue.'); return; }
      if (x < 0 || x > 4 || y < 0 || y > 4) { ui.say('That is the edge of the island. Try another way.', 'try'); return; }
      trail.push({ x: pos.x, y: pos.y }); pos = { x, y };
      ui.say(`You walked 1 square ${d.name}.`);
      draw(true);
    }

    function restart() { pos = { x: 2, y: 2 }; trail = []; found = false; }

    function dig() {
      if (!clue) { ui.say('Press "Give me one to try" to get a treasure clue first.', 'try'); return; }
      if (pos.x === clue.x && pos.y === clue.y) { found = true; ui.say('You found the treasure! You followed the compass perfectly.', 'good'); draw(true); return; }
      ui.say(`No treasure here. Press "Back to the start" and follow the clue again. ${dirs[clue.legs[0][0]].hint}`, 'try');
    }

    function drawMap() {
      svg.append(ui.s('rect', { x: 4, y: 4, width: 248, height: 262, rx: 8, fill: c.blueSoft, opacity: 0.45 }),
        ui.s('polygon', { points: '70,112 58,124 66,136 86,142 92,160 88,190 70,210 40,214 22,196 30,170 20,150 36,130 44,112 60,100', fill: c.grid, stroke: c.line }),
        ui.s('text', { x: 56, y: 176, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: 'Ireland' }),
        ui.s('text', { x: 224, y: 112, 'text-anchor': 'middle', 'font-size': 11, fill: c.blueDark, text: 'North Sea' }),
        ui.s('text', { x: 50, y: 50, 'text-anchor': 'middle', 'font-size': 11, fill: c.blueDark, text: 'Atlantic Ocean' }),
        ui.s('path', { d: 'M 232 58 L 232 26 M 226 34 L 232 24 L 238 34', fill: 'none', stroke: c.ink, 'stroke-width': 1.6 }),
        ui.s('text', { x: 232, y: 20, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.ink, text: 'N' }));
      countries.forEach(country => svg.append(tap(ui, picked === country ? `${country.name}, capital city ${country.capital}` : `On the map: ${country.where}`, () => pickCountry(country),
        ui.s('polygon', { points: country.pts, fill: country.fill, stroke: country.stroke, 'stroke-width': picked === country ? 3 : 1.4, 'stroke-linejoin': 'round' }),
        ui.s('circle', { cx: country.dot[0], cy: country.dot[1], r: 4, fill: c.red, stroke: c.paper, 'stroke-width': 1.2 }))));
      svg.append(ui.s('rect', { x: 262, y: 4, width: 134, height: 262, rx: 8, fill: c.paper, stroke: c.line }));
      lines(ui, svg, 329, 30, mapTask ? ['Find it!', ...mapTask.text] : ['The UK has', '4 countries.', 'Tap one!'], { 'text-anchor': 'middle', 'font-weight': 700, fill: c.blueDark });
      if (picked) {
        svg.append(ui.s('rect', { x: 270, y: 112, width: 118, height: 92, rx: 6, fill: picked.fill, stroke: picked.stroke }));
        lines(ui, svg, 329, 134, [picked.name], { 'text-anchor': 'middle', 'font-weight': 700, 'font-size': 12 });
        lines(ui, svg, 329, 160, ['Capital city:', picked.capital], { 'text-anchor': 'middle' }, 18);
      }
      svg.append(ui.s('circle', { cx: 278, cy: 244, r: 4, fill: c.red }),
        ui.s('text', { x: 288, y: 248, 'font-size': 11, fill: c.muted, text: '= a capital city' }));
    }

    function drawCompass() {
      const cx = v => 40 + v * 40, cy = v => 64 + v * 40;
      const text = clue ? `Walk ${squares(clue.legs[0][1])} ${dirs[clue.legs[0][0]].name}, then ${squares(clue.legs[1][1])} ${dirs[clue.legs[1][0]].name}.`
        : 'Tap the compass to walk the explorer around the island.';
      svg.append(ui.s('rect', { x: 8, y: 6, width: 384, height: 28, rx: 6, fill: c.amberSoft, stroke: c.amber }),
        ui.s('text', { x: 200, y: 25, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.amberDark, text }));
      for (let y = 0; y < 5; y++) for (let x = 0; x < 5; x++)
        svg.append(ui.s('rect', { x: 20 + x * 40, y: 44 + y * 40, width: 40, height: 40, fill: c.greenSoft, stroke: c.green, 'stroke-width': 0.8 }));
      svg.append(ui.s('text', { x: cx(2), y: cy(2) + 17, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: c.greenDark, text: 'Start' }));
      if (trail.length) svg.append(ui.s('polyline', { points: [...trail, pos].map(p => `${cx(p.x)},${cy(p.y)}`).join(' '), fill: 'none', stroke: c.teal, 'stroke-width': 3, 'stroke-dasharray': '5 4', 'stroke-linecap': 'round' }));
      const lift = found ? 12 : 0;
      if (found) svg.append(ui.s('rect', { x: cx(pos.x) - 15, y: cy(pos.y) - 4, width: 30, height: 20, rx: 3, fill: c.amber, stroke: c.amberDark }),
        ui.s('rect', { x: cx(pos.x) - 3, y: cy(pos.y) + 2, width: 6, height: 7, fill: c.amberSoft }));
      svg.append(ui.s('circle', { cx: cx(pos.x), cy: cy(pos.y) - lift, r: 10, fill: c.teal, stroke: c.tealDark, 'stroke-width': 1.5 }),
        ui.s('circle', { cx: cx(pos.x) - 3.5, cy: cy(pos.y) - 2 - lift, r: 1.6, fill: c.paper }),
        ui.s('circle', { cx: cx(pos.x) + 3.5, cy: cy(pos.y) - 2 - lift, r: 1.6, fill: c.paper }));
      // The compass: eight buttons round a centre, with north at the top like the map.
      svg.append(ui.s('circle', { cx: 312, cy: 144, r: 12, fill: c.blueSoft, stroke: c.blue }),
        ui.s('path', { d: 'M 312 134 L 316 144 L 312 154 L 308 144 Z', fill: c.blue }));
      dirs.forEach(d => {
        const bx = 312 + d.dx * 44 - 19, by = 144 + d.dy * 40 - 15, main = d.k.length === 1;
        svg.append(tap(ui, `Walk 1 square ${d.name}`, () => walk(d),
          ui.s('rect', { x: bx, y: by, width: 38, height: 30, rx: 7, fill: main ? c.blueSoft : c.paper, stroke: c.blue, 'stroke-width': 1.5 }),
          ui.s('text', { x: bx + 19, y: by + 20, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: c.blueDark, text: d.k })));
      });
      lines(ui, svg, 312, 226, ['N = north (up)', 'NE = north-east'], { 'text-anchor': 'middle', 'font-size': 11, fill: c.muted }, 14);
    }

    function draw(keepMessage) {
      ui.clear(svg);
      if (mode === 'map') drawMap(); else drawCompass();
      digButton.style.display = backButton.style.display = mode === 'compass' ? '' : 'none';
      if (keepMessage) return;
      if (mode === 'map') ui.say(mapTask ? 'Tap the country on the map.' : 'Tap a country to find its name and its capital city.');
      else ui.say(clue ? 'Follow the clue with the compass. Then press "Dig here!"' : 'North is up. Tap a compass point to walk 1 square that way.');
    }

    ui.choices([{ value: 'map', label: 'UK map' }, { value: 'compass', label: 'Compass treasure hunt' }], mode, value => { mode = value; draw(); });
    ui.breakRow();
    ui.button('Give me one to try', () => {
      if (mode === 'map') {
        const country = ui.pick(countries.filter(k => !mapTask || k !== mapTask.country));
        mapTask = ui.random(0, 1) ? { country, text: ['Tap', country.name + '.'] } : { country, text: ['Tap the country', 'whose capital', `is ${country.capital}.`] };
        picked = null;
      } else { clue = newClue(); restart(); }
      draw();
    }, { primary: true });
    const digButton = ui.button('Dig here!', dig);
    const backButton = ui.button('Back to the start', () => { restart(); draw(); });
    draw();
  });

  // y3-water-cycle: warm the sea, cool the air and fill the cloud until it rains.
  // config: { full: 3 }  (how many times the air is cooled before the cloud is full)
  ExaLearnModels.register('y3-water-cycle', (ui, config) => {
    const c = ui.colors;
    const full = Math.max(2, Math.min(4, Number(config.full) || 3));
    const svg = ui.svg(400, 266, 'The water cycle: sea, Sun, cloud, rain and a river');
    const stages = [
      { name: 'Evaporation', spot: [118, 130], scene: [2, 0, false], tells: 'The Sun warms the sea. Some water turns into vapour, a gas you cannot see, and rises.' },
      { name: 'Condensation', spot: [254, 42], scene: [1, 2, false], tells: 'High up the air is cold. The vapour cools into tiny drops of water. The drops make a cloud.' },
      { name: 'Precipitation', spot: [314, 70], scene: [0, 0, true], tells: 'The drops get too heavy to float. They fall as rain, snow, sleet or hail.' },
      { name: 'Collection', spot: [228, 164], scene: [0, 0, true], tells: 'The water runs down streams and rivers. It collects in the sea, ready to go round again.' }
    ];
    let vapour = 0, cloud = 0, raining = false, hot = false, shown = null, task = null;

    function tapWord(stage) {
      if (task && task === stage) { task = null; shown = stage; ui.say(`Yes, ${stage.name.toLowerCase()}! ${stage.tells}`, 'good'); }
      else if (task) ui.say(`${stage.name} means: ${stage.tells} Is that what is happening at the question mark?`, 'try');
      else { shown = stage; ui.say(`${stage.name}: ${stage.tells}`); }
      draw();
    }

    function draw() {
      ui.clear(svg);
      svg.append(ui.s('rect', { x: 0, y: 0, width: 400, height: 214, rx: 8, fill: c.blueSoft, opacity: 0.5 }),
        ui.s('rect', { x: 0, y: 172, width: 200, height: 42, fill: c.blue, opacity: 0.45 }),
        ui.s('path', { d: 'M 176 214 L 216 152 L 300 84 L 400 132 L 400 214 Z', fill: c.greenSoft, stroke: c.green, 'stroke-width': 1.5 }),
        ui.s('path', { d: 'M 298 92 Q 286 126 256 140 T 204 180', fill: 'none', stroke: c.blue, 'stroke-width': raining ? 6 : 2, 'stroke-linecap': 'round', opacity: raining ? 0.9 : 0.5 }),
        ui.s('text', { x: 50, y: 200, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.blueDark, text: 'Sea' }),
        ui.s('text', { x: 345, y: 190, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.greenDark, text: 'Hills' }),
        ui.s('text', { x: 264, y: 162, 'font-size': 11, fill: c.blueDark, text: 'river' }));
      // The Sun grows when it is turned up.
      const r = hot ? 22 : 15;
      for (let i = 0; i < 8; i++) {
        const a = i * Math.PI / 4;
        svg.append(ui.s('line', { x1: 46 + Math.cos(a) * (r + 4), y1: 42 + Math.sin(a) * (r + 4), x2: 46 + Math.cos(a) * (r + 11), y2: 42 + Math.sin(a) * (r + 11), stroke: c.amber, 'stroke-width': 2.5, 'stroke-linecap': 'round' }));
      }
      svg.append(ui.s('circle', { cx: 46, cy: 42, r, fill: c.amberSoft, stroke: c.amber, 'stroke-width': 2 }));
      // Water vapour rising from the sea.
      for (let i = 0; i < vapour; i++) {
        const x = 100 + i * 36;
        svg.append(ui.s('path', { d: `M ${x} 166 q 8 -12 0 -24 q -8 -12 0 -24 q 8 -12 0 -24 M ${x - 6} 102 L ${x} 92 L ${x + 6} 102`, fill: 'none', stroke: c.blue, 'stroke-width': 2, 'stroke-dasharray': '5 4', 'stroke-linecap': 'round' }));
      }
      if (vapour) svg.append(ui.s('text', { x: 94, y: 84, 'font-size': 11, fill: c.blueDark, text: 'water vapour' }));
      // The cloud grows as vapour cools, and goes dark when it is full.
      if (cloud) {
        const k = 0.55 + 0.45 * cloud / full, dark = cloud >= full;
        [[-26, 6, 24], [0, -6, 30], [28, 6, 24], [0, 10, 34]].forEach(([dx, dy, rad]) => svg.append(
          ui.s('ellipse', { cx: 300 + dx * k, cy: 42 + dy * k, rx: rad * k, ry: rad * k * 0.62, fill: dark ? c.line : c.paper, stroke: c.muted })));
        svg.append(ui.s('text', { x: 300, y: 49, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: c.ink, text: dark ? 'full!' : `${cloud} of ${full}` }));
      }
      if (raining) {
        svg.append(ui.s('ellipse', { cx: 310, cy: 36, rx: 44, ry: 18, fill: c.line, stroke: c.muted }));
        for (let i = 0; i < 7; i++) svg.append(ui.s('line', { x1: 280 + i * 11, y1: 58 + (i % 2) * 8, x2: 275 + i * 11, y2: 72 + (i % 2) * 8, stroke: c.blue, 'stroke-width': 2.5, 'stroke-linecap': 'round' }));
      }
      const mark = task || shown;
      if (mark) svg.append(ui.s('circle', { cx: mark.spot[0], cy: mark.spot[1], r: 14, fill: task ? c.amberSoft : 'none', stroke: c.amber, 'stroke-width': 3 }),
        task ? ui.s('text', { x: mark.spot[0], y: mark.spot[1] + 6, 'text-anchor': 'middle', 'font-size': 17, 'font-weight': 700, fill: c.amberDark, text: '?' }) : '');
      stages.forEach((stage, i) => {
        const x = 6 + i * 98, on = shown === stage && !task;
        svg.append(tap(ui, `The word ${stage.name}`, () => tapWord(stage),
          ui.s('rect', { x, y: 226, width: 94, height: 32, rx: 7, fill: on ? c.amberSoft : c.paper, stroke: on ? c.amber : c.blue, 'stroke-width': 1.5 }),
          ui.s('text', { x: x + 47, y: 247, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: on ? c.amberDark : c.blueDark, text: stage.name })));
      });
    }

    const act = fn => () => { task = null; shown = null; fn(); draw(); };
    ui.button('Turn up the Sun', act(() => {
      hot = true; raining = false;
      if (vapour >= 3) { ui.say('The air is full of water vapour now. Cool the air to make a cloud.', 'try'); return; }
      vapour++; shown = stages[0];
      ui.say('Evaporation! The warm Sun turns sea water into vapour. The vapour rises into the sky.');
    }));
    ui.button('Cool the air', act(() => {
      raining = false;
      if (!vapour) { ui.say('There is no water vapour in the air yet. Turn up the Sun first.', 'try'); return; }
      if (cloud >= full) { ui.say('The cloud is full and heavy. Time to make it rain!', 'try'); return; }
      vapour--; cloud++; hot = false; shown = stages[1];
      ui.say(cloud >= full ? 'Condensation! The cloud is full of drops now. Make it rain!' : 'Condensation! The cold air turns the vapour into tiny drops. The cloud grows.');
    }));
    ui.button('Make it rain', act(() => {
      if (cloud < full) { ui.say(`The cloud is not heavy enough yet. It is ${cloud} of ${full} full. Turn up the Sun, then cool the air.`, 'try'); return; }
      cloud = 0; raining = true; hot = false; shown = stages[2];
      ui.say('Precipitation! Rain falls on the hills. The river carries it back to the sea. Now the cycle can start again.', 'good');
    }));
    ui.breakRow();
    ui.button('Give me one to try', () => {
      task = ui.pick(stages.filter(s => s !== task)); shown = null;
      [vapour, cloud, raining] = task.scene; cloud = Math.min(cloud, full - 1); hot = vapour > 0;
      ui.say('Look at the question mark. Which word names what is happening there? Tap a word.');
      draw();
    }, { primary: true });
    draw();
    ui.say('Start the water cycle: turn up the Sun and watch the sea.');
  });

  // y3-history-timeline: put the Stone Age, Bronze Age, Iron Age and the Romans in order,
  // then match each clue to the right time.
  // config: { start: 'order' | 'clues' }
  ExaLearnModels.register('y3-history-timeline', (ui, config) => {
    const c = ui.colors;
    const ages = [
      { name: 'Stone Age', the: 'the Stone Age', when: ['the longest', 'age of all'], facts: ['stone tools', 'first farms'], fill: c.grid, stroke: c.muted, ink: c.ink,
        hint: 'Which age had no metal at all? People made tools from flint and other stone.' },
      { name: 'Bronze Age', the: 'the Bronze Age', when: ['about 4,500', 'years ago'], facts: ['first metal', 'bronze axes'], fill: c.amberSoft, stroke: c.amber, ink: c.amberDark,
        hint: 'After stone came the very first metal. It is a golden-brown colour.' },
      { name: 'Iron Age', the: 'the Iron Age', when: ['about 2,800', 'years ago'], facts: ['iron tools', 'hill forts'], fill: c.blueSoft, stroke: c.blue, ink: c.blueDark,
        hint: 'Next people learned to make a harder, stronger metal. We still use it for gates and nails.' },
      { name: 'Romans', the: 'the Romans', when: ['about 2,000', 'years ago'], facts: ['straight roads', 'towns, baths'], fill: c.redSoft, stroke: c.red, ink: c.red,
        hint: 'Last came the soldiers from Rome. They arrived after all three ages.' }
    ];
    const clues = [
      ['Who built long, straight roads across Britain?', 3, 'Think of soldiers marching from town to town.'],
      ['When did people make tools by chipping flint?', 0, 'Flint is a kind of stone.'],
      ['When did people in Britain first make metal tools?', 1, 'The first metal was a mix of copper and tin.'],
      ['Who lived in hill forts with deep ditches round them?', 2, 'Hill forts belong to the last age before the Romans.'],
      ['When did people start to build Stonehenge?', 0, 'Stonehenge was begun about 5,000 years ago, before anyone in Britain used metal.'],
      ['Who built Hadrian\'s Wall and public baths?', 3, 'Hadrian was an emperor of Rome.'],
      ['When did strong iron ploughs and swords arrive?', 2, 'The metal is named in the question.'],
      ['When did people in Britain first start farming?', 0, 'Farming began before any metal was used.']
    ];
    const svg = ui.svg(400, 230, 'A timeline from the Stone Age to the Romans in Britain');
    let mode = config.start === 'clues' ? 'clues' : 'order';
    let placed = 0, cards = ui.shuffle(ages), clue = null;

    function tapCard(age) {
      if (age === ages[placed]) {
        placed++;
        ui.say(placed === 4 ? 'You built the whole timeline! Stone, then bronze, then iron, then the Romans.' : `Yes! ${age.name} goes there. What came next?`, 'good');
      } else ui.say(`Not yet. ${ages[placed].hint}`, 'try');
      draw();
    }

    function tapAge(age) {
      if (!clue) { ui.say(`${age.name}: ${age.when.join(' ')}. New things: ${age.facts.join(' and ')}.`); return; }
      if (ages[clue[1]] !== age) { ui.say(`Not ${age.the}. ${clue[2]}`, 'try'); return; }
      clue = null;
      ui.say(`Yes! That clue belongs to ${age.the}. Press "Give me one to try" for another clue.`, 'good');
      draw();
    }

    // One box on the timeline: empty with its number, or filled with an age and what was new.
    function slot(i, age) {
      const x = 6 + i * 98;
      const parts = [ui.s('rect', { x, y: 34, width: 94, height: 108, rx: 6, fill: age ? age.fill : c.paper, stroke: age ? age.stroke : c.line, 'stroke-width': 1.5, 'stroke-dasharray': age ? null : '5 4' })];
      if (!age) parts.push(ui.s('text', { x: x + 47, y: 96, 'text-anchor': 'middle', 'font-size': 22, 'font-weight': 700, fill: c.line, text: i + 1 }));
      else {
        parts.push(ui.s('text', { x: x + 47, y: 54, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: age.ink, text: age.name }));
        [...age.when, ...age.facts].forEach((text, n) => parts.push(ui.s('text', { x: x + 47, y: 74 + n * 15 + (n > 1 ? 8 : 0), 'text-anchor': 'middle', 'font-size': 11, 'font-weight': n > 1 ? 700 : 400, fill: c.ink, text })));
      }
      return parts;
    }

    function draw() {
      ui.clear(svg);
      svg.append(ui.s('path', { d: 'M 60 18 L 338 18 M 330 12 L 340 18 L 330 24', fill: 'none', stroke: c.muted, 'stroke-width': 1.6 }),
        ui.s('text', { x: 6, y: 22, 'font-size': 12, 'font-weight': 700, fill: c.muted, text: 'Oldest' }),
        ui.s('text', { x: 394, y: 22, 'text-anchor': 'end', 'font-size': 12, 'font-weight': 700, fill: c.muted, text: 'Newest' }));
      if (mode === 'order') {
        ages.forEach((age, i) => svg.append(...slot(i, i < placed ? age : null)));
        cards.filter(age => ages.indexOf(age) >= placed).forEach((age, i) => svg.append(tap(ui, `Card: ${age.name}`, () => tapCard(age),
          ui.s('rect', { x: 6 + i * 98, y: 172, width: 94, height: 44, rx: 8, fill: age.fill, stroke: age.stroke, 'stroke-width': 1.5 }),
          ui.s('text', { x: 53 + i * 98, y: 199, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 700, fill: age.ink, text: age.name }))));
        svg.append(ui.s('text', { x: 200, y: placed === 4 ? 190 : 162, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.muted,
          text: placed === 4 ? 'Timeline complete! Read what was new in each time.' : `Tap the card that comes ${placed === 0 ? 'first (the oldest)' : 'next'}.` }));
      } else {
        ages.forEach((age, i) => svg.append(tap(ui, age.name, () => tapAge(age), ...slot(i, age))));
        svg.append(ui.s('rect', { x: 6, y: 158, width: 388, height: 58, rx: 8, fill: c.greenSoft, stroke: c.green }),
          ui.s('text', { x: 200, y: 182, 'text-anchor': 'middle', 'font-size': 12, 'font-weight': 700, fill: c.greenDark, text: clue ? clue[0] : 'Press "Give me one to try" for a clue.' }),
          ui.s('text', { x: 200, y: 202, 'text-anchor': 'middle', 'font-size': 11, fill: c.greenDark, text: clue ? 'Tap the right time on the timeline.' : 'Or tap a time to read about it.' }));
      }
    }

    function begin() {
      if (mode === 'order') { placed = 0; cards = ui.shuffle(ages); ui.say('Which came first? Tap the cards from the oldest to the newest.'); }
      else { clue = ui.pick(clues.filter(k => k !== clue)); ui.say('Read the clue. Then tap the time it belongs to.'); }
      draw();
    }

    ui.choices([{ value: 'order', label: 'Put them in order' }, { value: 'clues', label: 'Match the clue' }], mode, value => { mode = value; clue = null; begin(); });
    ui.breakRow();
    ui.button('Give me one to try', begin, { primary: true });
    begin();
  });

  // y3-robot-program: write a program of steps for a robot, run it, and fix (debug) a broken one.
  // config: { start: 'write' | 'debug', maxSteps: 10 }
  ExaLearnModels.register('y3-robot-program', (ui, config) => {
    const c = ui.colors;
    const max = Math.max(4, Math.min(10, Number(config.maxSteps) || 10));
    const steps = { F: { name: 'forward' }, L: { name: 'turn left' }, R: { name: 'turn right' } };
    // The sign for a step, drawn round (x, y): an arrow straight up, or one that bends left or right.
    const sign = (s, x, y, stroke) => { const k = s === 'L' ? -1 : 1; return ui.s('path', { fill: 'none', stroke, 'stroke-width': 2.4, 'stroke-linecap': 'round', 'stroke-linejoin': 'round',
      d: s === 'F' ? `M ${x} ${y + 8} L ${x} ${y - 8} M ${x - 5} ${y - 3} L ${x} ${y - 8} L ${x + 5} ${y - 3}`
        : `M ${x - 6 * k} ${y + 8} L ${x - 6 * k} ${y} Q ${x - 6 * k} ${y - 4} ${x - 2 * k} ${y - 4} L ${x + 7 * k} ${y - 4} M ${x + 3 * k} ${y - 8} L ${x + 7 * k} ${y - 4} L ${x + 3 * k} ${y}` }); };
    // Each broken program is one changed step away from reaching its star.
    const bugs = [
      { star: [2, 2], prog: 'FFLFF' }, { star: [0, 1], prog: 'FFR' }, { star: [3, 4], prog: 'LFFF' },
      { star: [2, 3], prog: 'FRFR' }, { star: [1, 2], prog: 'FRRF' }
    ];
    const svg = ui.svg(400, 256, 'A robot on a grid, a star and a program of steps');
    const home = { x: 0, y: 4, d: 0 }, dx = [0, 1, 0, -1], dy = [-1, 0, 1, 0];   // d: 0 up, 1 right, 2 down, 3 left
    let mode = config.start === 'debug' ? 'debug' : 'write';
    let star = [2, 2], prog = [], robot = { ...home }, at = -1, bug = null, stopRun = null;

    function halt() { if (stopRun) stopRun(); stopRun = null; }
    function reset() { halt(); robot = { ...home }; at = -1; }

    function finish() {
      halt();
      const away = Math.abs(robot.x - star[0]) + Math.abs(robot.y - star[1]);
      if (!away) ui.say(mode === 'debug' ? 'You fixed the bug! The robot reached the star. That is debugging.' : `The robot reached the star in ${prog.length} steps. Your algorithm works!`, 'good');
      else ui.say(`The robot stopped ${away} ${away === 1 ? 'square' : 'squares'} from the star. Find the step that goes wrong. Tap it to change it, or add more steps.`, 'try');
    }

    // Do the next step of the program. Returns false when the run is over.
    function step() {
      if (at + 1 >= prog.length) { finish(); return false; }
      const s = prog[++at];
      if (s === 'F') {
        const x = robot.x + dx[robot.d], y = robot.y + dy[robot.d];
        if (x < 0 || x > 4 || y < 0 || y > 4) {
          halt(); draw();
          ui.say(`Bump! Step ${at + 1} sends the robot into the wall. Which step pointed it the wrong way? Tap a step to change it.`, 'try');
          return false;
        }
        robot.x = x; robot.y = y;
      } else robot.d = (robot.d + (s === 'R' ? 1 : 3)) % 4;
      draw();
      if (at + 1 >= prog.length) { finish(); return false; }
      return true;
    }

    function run() {
      if (!prog.length) { ui.say('Your program is empty. Add some steps first.', 'try'); return; }
      reset(); draw();
      ui.say('Running... watch the robot do each step in order.');
      if (ui.reducedMotion()) { while (step()); return; }
      stopRun = ui.every(500, step);
    }

    function add(s) {
      if (prog.length >= max) { ui.say(`A program here holds ${max} steps. Press Undo to take one away.`, 'try'); return; }
      reset(); prog.push(s); draw();
      ui.say(`Step ${prog.length}: ${steps[s].name}. Press "Run the program" to test it.`);
    }

    function change(i) {
      reset();
      prog[i] = prog[i] === 'F' ? 'L' : prog[i] === 'L' ? 'R' : 'F';
      draw();
      ui.say(`Step ${i + 1} is now "${steps[prog[i]].name}". Run the program to test it.`);
    }

    function draw() {
      ui.clear(svg);
      for (let y = 0; y < 5; y++) for (let x = 0; x < 5; x++)
        svg.append(ui.s('rect', { x: 14 + x * 36, y: 10 + y * 36, width: 36, height: 36, fill: (x + y) % 2 ? c.paper : c.blueSoft, stroke: c.line }));
      const sx = 32 + star[0] * 36, sy = 28 + star[1] * 36, pts = [];
      for (let i = 0; i < 10; i++) { const a = -Math.PI / 2 + i * Math.PI / 5, r = i % 2 ? 6 : 13; pts.push(`${(sx + Math.cos(a) * r).toFixed(1)},${(sy + Math.sin(a) * r).toFixed(1)}`); }
      svg.append(ui.s('polygon', { points: pts.join(' '), fill: c.amber, stroke: c.amberDark }));
      const rx = 32 + robot.x * 36, ry = 28 + robot.y * 36;
      svg.append(ui.s('g', { transform: `rotate(${robot.d * 90} ${rx} ${ry})` },
        ui.s('rect', { x: rx - 12, y: ry - 9, width: 24, height: 21, rx: 5, fill: c.teal, stroke: c.tealDark, 'stroke-width': 1.5 }),
        ui.s('polygon', { points: `${rx},${ry - 17} ${rx - 6},${ry - 8} ${rx + 6},${ry - 8}`, fill: c.tealDark }),
        ui.s('circle', { cx: rx - 5, cy: ry - 1, r: 2.4, fill: c.paper }), ui.s('circle', { cx: rx + 5, cy: ry - 1, r: 2.4, fill: c.paper })));
      svg.append(ui.s('rect', { x: 206, y: 10, width: 188, height: 180, rx: 8, fill: c.paper, stroke: c.line }));
      lines(ui, svg, 300, 32, mode === 'debug' ? ['This program has a bug.', 'Run it. Then fix one step.'] : ['Write a program to get', 'the robot to the star.'], { 'text-anchor': 'middle', 'font-weight': 700, fill: c.blueDark }, 16);
      lines(ui, svg, 240, 82, ['forward 1 square', 'turn left (on the spot)', 'turn right (on the spot)'], {}, 24);
      ['F', 'L', 'R'].forEach((s, i) => svg.append(sign(s, 224, 78 + i * 24, c.blueDark)));
      lines(ui, svg, 300, 160, ['The arrow on the robot', 'shows which way it faces.'], { 'text-anchor': 'middle', 'font-size': 11, fill: c.muted }, 14);
      svg.append(ui.s('text', { x: 14, y: 208, 'font-size': 12, 'font-weight': 700, fill: c.muted, text: prog.length ? 'Your program (tap a step to change it):' : 'Your program will show here. Add a step!' }));
      prog.forEach((s, i) => {
        const x = 14 + i * 37.5, now = i === at;
        svg.append(tap(ui, `Step ${i + 1}: ${steps[s].name}. Press to change it.`, () => change(i),
          ui.s('rect', { x, y: 214, width: 34, height: 28, rx: 6, fill: now ? c.amberSoft : c.paper, stroke: now ? c.amber : c.blue, 'stroke-width': now ? 2.5 : 1.5 }),
          sign(s, x + 17, 228, now ? c.amberDark : c.blueDark)),
          ui.s('text', { x: x + 17, y: 253, 'text-anchor': 'middle', 'font-size': 11, fill: c.muted, text: i + 1 }));
      });
    }

    function begin() {
      reset();
      if (mode === 'debug') {
        bug = ui.pick(bugs.filter(b => b !== bug)); star = bug.star.slice(); prog = bug.prog.split('');
        ui.say('This program should reach the star, but one step is wrong. Run it and watch. Then tap the wrong step to change it.');
      } else {
        do { star = [ui.random(0, 4), ui.random(0, 4)]; } while (star[0] === 0 && star[1] > 2);
        prog = [];
        ui.say('Add steps to make a program. Then run it. Can the robot reach the star?');
      }
      draw();
    }

    ui.choices([{ value: 'write', label: 'Write a program' }, { value: 'debug', label: 'Fix the bug' }], mode, value => { mode = value; begin(); });
    ui.breakRow();
    ui.button('Forward', () => add('F'));
    ui.button('Turn left', () => add('L'));
    ui.button('Turn right', () => add('R'));
    ui.button('Undo', () => { reset(); prog.pop(); draw(); ui.say(prog.length ? 'The last step is taken away.' : 'Your program is empty.'); });
    ui.breakRow();
    ui.button('Run the program', run, { primary: true });
    ui.button('Give me one to try', begin, { primary: true });
    begin();
  });
})();
