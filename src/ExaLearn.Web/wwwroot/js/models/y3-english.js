// Year 3 working models: English (word classes, speech marks and joining words, reading clues).
// Each is registered with ExaLearnModels.register(key, (ui, config) => { ... }).

// y3-word-sorter: sort the words of a sentence into noun, verb, adjective, adverb and preposition boxes.
// config: { sentences: ['The hungry/adj fox/n ran/v quickly/adv under/p the gate/n .'] }  (word/class; plain words are not sorted)
ExaLearnModels.register('y3-word-sorter', (ui, config) => {
  const c = ui.colors;
  const boxes = [
    { key: 'n', name: 'Noun', job: 'names', hint: 'names a person, an animal, a place or a thing', fill: c.blueSoft, stroke: c.blue, ink: c.blueDark },
    { key: 'v', name: 'Verb', job: 'doing', hint: 'is something you do', fill: c.tealSoft, stroke: c.teal, ink: c.tealDark },
    { key: 'adj', name: 'Adjective', job: 'describes', hint: 'describes a noun: it tells you what the thing is like', fill: c.amberSoft, stroke: c.amber, ink: c.amberDark },
    { key: 'adv', name: 'Adverb', job: 'tells how', hint: 'tells you how the action is done', fill: c.violetSoft, stroke: c.violet, ink: c.violetDark },
    { key: 'p', name: 'Preposition', job: 'tells where', hint: 'tells you where something is or goes', fill: c.greenSoft, stroke: c.green, ink: c.greenDark }
  ];
  const defaults = [
    'The hungry/adj fox/n ran/v quickly/adv under/p the gate/n .',
    'A small/adj puppy/n slept/v quietly/adv on/p the sofa/n .',
    'The brave/adj girl/n climbed/v carefully/adv over/p the wall/n .',
    'A noisy/adj seagull/n landed/v softly/adv beside/p the chips/n .',
    'The old/adj bus/n rumbled/v slowly/adv through/p the town/n .',
    'The clever/adj cat/n hid/v silently/adv behind/p the bins/n .',
    'A red/adj kite/n floated/v gently/adv above/p the park/n .',
    'The tired/adj goalkeeper/n sat/v sadly/adv in/p the mud/n .'
  ];
  const sentences = (Array.isArray(config.sentences) && config.sentences.length ? config.sentences : defaults).map(String);
  const isBox = key => boxes.some(b => b.key === key);
  let words = [], selected = -1, last = -1;

  const svg = ui.svg(400, 262, 'Word sorter: put each word of the sentence in its word class box');
  const onKey = fn => e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } };
  const left = () => words.filter(w => w.cls && !w.done).length;

  function load() {
    let i = ui.random(0, sentences.length - 1);
    if (i === last && sentences.length > 1) i = (i + 1) % sentences.length;
    last = i;
    words = sentences[i].split(/\s+/).filter(Boolean).map(t => {
      const [text, cls] = t.split('/');
      return { text, cls: isBox(cls) ? cls : null, done: false };
    });
    selected = words.findIndex(w => w.cls);
    draw();
    ask();
  }

  function ask() {
    if (selected >= 0) ui.say(`Which box does "${words[selected].text}" go in? Tap a box.`);
    else ui.say('Every word is sorted. You are a word class expert!', 'good');
  }

  function drop(box) {
    if (selected < 0) { ui.say('All sorted! Press the button for a new sentence.', 'good'); return; }
    const w = words[selected];
    const right = boxes.find(b => b.key === w.cls);
    if (box.key !== w.cls) { ui.say(`Nearly! "${w.text}" ${right.hint}. Which box is that?`, 'try'); return; }
    w.done = true;
    selected = words.findIndex(x => x.cls && !x.done);
    draw();
    if (selected < 0) ui.say(`Yes, "${w.text}" is ${box.key === 'adj' || box.key === 'adv' ? 'an' : 'a'} ${box.name.toLowerCase()}. All sorted. Brilliant!`, 'good');
    else ui.say(`Yes! "${w.text}" ${right.hint}. Now try "${words[selected].text}". ${left()} to go.`, 'good');
  }

  // Redrawing replaces the tap targets, so put keyboard focus back on the one that was pressed.
  const keepFocus = paint => {
    const at = svg.contains(document.activeElement) ? document.activeElement.getAttribute('aria-label') : null;
    paint();
    if (at) { const again = [...svg.querySelectorAll('[data-tap]')].find(g => g.getAttribute('aria-label') === at); if (again) again.focus(); }
  };

  function draw() { keepFocus(paint); }

  function paint() {
    ui.clear(svg);
    // The sentence, wrapped over rows of word chips.
    let x = 10, y = 8;
    words.forEach((w, i) => {
      const plain = /^[.,!?]$/.test(w.text);
      const width = plain ? 8 : w.text.length * 8.2 + 16;
      if (!plain && x + width > 392) { x = 10; y += 36; }
      if (plain) x -= 6;
      const box = boxes.find(b => b.key === w.cls);
      const on = i === selected;
      const pickWord = () => { selected = i; draw(); ask(); };
      const label = ui.s('text', { x: x + width / 2, y: y + 20, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': w.cls ? 700 : 500,
        fill: w.done ? box.ink : on ? c.paper : w.cls ? c.ink : c.muted, text: w.text });
      if (!w.cls) svg.append(label);
      else if (w.done) svg.append(ui.s('rect', { x, y, width, height: 30, rx: 8, fill: box.fill, stroke: box.stroke }), label);
      else svg.append(ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': `Pick the word ${w.text}`, on: { click: pickWord, keydown: onKey(pickWord) } },
        ui.s('rect', { x, y, width, height: 30, rx: 8, fill: on ? c.ink : c.paper, stroke: on ? c.ink : c.line, 'stroke-width': 1.5 }), label));
      x += width + 6;
    });
    // The five boxes.
    boxes.forEach((box, i) => {
      const bx = 2 + i * 79.5, by = 88;
      const g = ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': `${box.name} box: a word that ${box.hint}`,
          on: { click: () => drop(box), keydown: onKey(() => drop(box)) } },
        ui.s('rect', { x: bx, y: by, width: 78, height: 166, rx: 8, fill: c.paper, stroke: box.stroke, 'stroke-width': 1.5 }),
        ui.s('rect', { x: bx, y: by, width: 78, height: 40, rx: 8, fill: box.fill, stroke: box.stroke, 'stroke-width': 1.5 }),
        ui.s('text', { x: bx + 39, y: by + 17, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: box.ink, text: box.name }),
        ui.s('text', { x: bx + 39, y: by + 32, 'text-anchor': 'middle', 'font-size': 11, fill: box.ink, text: box.job }));
      words.filter(w => w.done && w.cls === box.key).forEach((w, n) =>
        g.append(ui.s('text', { x: bx + 39, y: by + 62 + n * 20, 'text-anchor': 'middle', 'font-size': 12.5, 'font-weight': 700, fill: box.ink, text: w.text })));
      svg.append(g);
    });
  }

  ui.button('Give me a new sentence', load, { primary: true });
  ui.button('Start this one again', () => { words.forEach(w => { w.done = false; }); selected = words.findIndex(w => w.cls); draw(); ask(); });
  load();
});

// y3-speech-and-joiners: two activities. Speech marks: tap the first and last spoken word to wrap them in
// inverted commas. Joining words: pick the conjunction that makes the sentence make sense.
// config: { start: 'speech' | 'join' }
ExaLearnModels.register('y3-speech-and-joiners', (ui, config) => {
  const c = ui.colors;
  // Each speech task: the words, the first and last spoken word, and the person talking.
  const speech = [
    { words: ['Come', 'inside,', 'called', 'Mum.'], from: 0, to: 1, who: 'Mum' },
    { words: ['Where', 'is', 'my', 'coat?', 'asked', 'Ben.'], from: 0, to: 3, who: 'Ben' },
    { words: ['Watch', 'out!', 'shouted', 'Leo.'], from: 0, to: 1, who: 'Leo' },
    { words: ['I', 'love', 'football,', 'said', 'Amina.'], from: 0, to: 2, who: 'Amina' },
    { words: ['Can', 'we', 'have', 'chips?', 'asked', 'Zara.'], from: 0, to: 3, who: 'Zara' },
    { words: ['That', 'is', 'my', 'sticker!', 'cried', 'Tom.'], from: 0, to: 3, who: 'Tom' },
    { words: ['Dad', 'whispered,', 'The', 'baby', 'is', 'asleep.'], from: 2, to: 5, who: 'Dad' },
    { words: ['Miss', 'Patel', 'said,', 'Line', 'up', 'quietly.'], from: 3, to: 5, who: 'Miss Patel' }
  ];
  const joiners = ['because', 'when', 'if', 'although', 'so'];
  const means = { because: 'It tells you the reason.', when: 'It tells you the time.', if: 'It tells you what has to happen first.',
    although: 'It joins on a surprise.', so: 'It tells you what happens next.' };
  // Each joining task: the two halves, every word that makes sense, and a hint.
  const joins = [
    { a: 'My shoes are muddy,', b: 'I will leave them outside.', ok: ['so'], hint: 'Leaving them outside comes next, after the mud. Find the word for what happens next.' },
    { a: 'The bell has rung,', b: 'we must line up.', ok: ['so'], hint: 'Lining up comes next, after the bell. Find the word for what happens next.' },
    { a: 'Zara is smiling', b: 'she won the race.', ok: ['because'], hint: 'Winning is the reason for the smile. Find the word that gives a reason.' },
    { a: 'Lena stayed in bed', b: 'she had a bad cold.', ok: ['because', 'when'], hint: 'The cold is the reason. Find the word that gives a reason.' },
    { a: 'Sam loves swimming', b: 'the water is always freezing.', ok: ['although'], hint: 'Loving freezing water is a surprise! Find the word that means "even though".' },
    { a: 'Ben smiled', b: 'he had lost the match.', ok: ['although'], hint: 'Smiling after you lose is a surprise! Find the word that means "even though".' },
    { a: 'You can have pudding', b: 'you eat your peas.', ok: ['if', 'when'], hint: 'The peas have to be eaten first. Find a word for what must happen first.' },
    { a: 'We will go to the park', b: 'it stops raining.', ok: ['if', 'when'], hint: 'The rain has to stop first. Find a word for what must happen first.' },
    { a: 'The dog barked', b: 'the postman knocked.', ok: ['when', 'because'], hint: 'The knock made the dog bark. Find a word for the time or the reason.' },
    { a: 'Dad was late', b: 'the bus broke down.', ok: ['because', 'when'], hint: 'The bus is the reason. Find the word that gives a reason.' }
  ];
  let mode = config.start === 'join' ? 'join' : 'speech';
  let task = null, a = -1, b = -1, picked = null, solved = false;

  const svg = ui.svg(400, 250, 'Speech marks and joining words');
  const onKey = fn => e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } };
  const tap = (label, fn, ...children) => ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label, on: { click: fn, keydown: onKey(fn) } }, ...children);
  const text = (x, y, value, size, fill, weight, anchor) => ui.s('text', { x, y, 'text-anchor': anchor || 'middle', 'font-size': size, 'font-weight': weight || 700, fill, text: value });
  const endMark = spoken => /,$/.test(spoken) ? 'comma' : /\?$/.test(spoken) ? 'question mark' : /!$/.test(spoken) ? 'exclamation mark' : 'full stop';

  function next() {
    const list = mode === 'speech' ? speech : joins;
    let t = ui.pick(list);
    if (t === task) t = list[(list.indexOf(t) + 1) % list.length];
    task = t; a = -1; b = -1; picked = null; solved = false;
    draw();
    ui.say(mode === 'speech' ? 'Tap the FIRST word that is said out loud.' : 'Tap the joining word that makes sense.');
  }

  function tapWord(i) {
    if (solved) { ui.say('You got this one. Press the button for another.', 'good'); return; }
    if (a < 0 || b >= 0) { a = i; b = -1; draw(); ui.say(`The opening marks go before "${task.words[i]}". Now tap the LAST word said out loud.`); return; }
    b = i;
    if (b < a) [a, b] = [b, a];
    const spoken = task.words.slice(task.from, task.to + 1).join(' ');
    const speaker = task.words.filter((w, n) => n < task.from || n > task.to).join(' ').replace(/[.,]$/, '');
    if (a === task.from && b === task.to) {
      solved = true;
      ui.say(`Perfect! ${task.who} said “${spoken}” and the ${endMark(spoken)} sits inside the marks.`, 'good');
    } else if (a < task.from || b > task.to) {
      ui.say(`Look at the bubble. Did ${task.who} say “${speaker}” out loud? Wrap only the spoken words. Tap again.`, 'try');
    } else ui.say('Nearly! Some spoken words are left outside the marks. Tap the first spoken word again.', 'try');
    draw();
  }

  function pickJoiner(word) {
    picked = word;
    solved = task.ok.includes(word);
    draw();
    if (solved) ui.say(`Yes! "${word}" makes sense here. ${means[word]}`, 'good');
    else ui.say(`Read it aloud. Does it sound right? ${task.hint}`, 'try');
  }

  function drawSpeech() {
    svg.append(text(200, 20, 'Wrap the spoken words in inverted commas', 12, c.muted));
    let x = 16, y = 34;
    task.words.forEach((w, i) => {
      const width = w.length * 8.6 + 14;
      if (x + width > 376) { x = 16; y += 42; }
      const inside = a >= 0 && (b >= 0 ? i >= a && i <= b : i === a);
      if (i === a) svg.append(text(x - 1, y + 24, '“', 26, c.blue, 700, 'end'));
      svg.append(tap(`The word ${w}`, () => tapWord(i),
        ui.s('rect', { x, y, width, height: 30, rx: 8, fill: inside ? c.blueSoft : c.paper, stroke: inside ? c.blue : c.line, 'stroke-width': 1.5 }),
        text(x + width / 2, y + 20, w, 14, inside ? c.blueDark : c.ink)));
      if (i === b) svg.append(text(x + width + 1, y + 24, '”', 26, c.blue, 700, 'start'));
      x += width + 18;
    });
    // The speech bubble shows the words the child has wrapped, so a wrong wrap looks odd at once.
    const said = a < 0 ? '...' : task.words.slice(a, (b < 0 ? a : b) + 1).join(' ');
    svg.append(
      ui.s('circle', { cx: 52, cy: 186, r: 26, fill: c.amberSoft, stroke: c.amber, 'stroke-width': 1.5 }),
      ui.s('circle', { cx: 43, cy: 180, r: 3, fill: c.ink }), ui.s('circle', { cx: 61, cy: 180, r: 3, fill: c.ink }),
      ui.s('path', { d: 'M42 194 Q52 204 62 194', fill: 'none', stroke: c.ink, 'stroke-width': 2, 'stroke-linecap': 'round' }),
      text(52, 232, task.who, 12, c.ink),
      ui.s('path', { d: 'M104 150 H380 a8 8 0 0 1 8 8 V206 a8 8 0 0 1 -8 8 H104 a8 8 0 0 1 -8 -8 V192 L80 186 L96 180 V158 a8 8 0 0 1 8 -8 Z',
        fill: solved ? c.greenSoft : c.paper, stroke: solved ? c.green : c.line, 'stroke-width': 1.5 }),
      text(242, 172, `${task.who} says:`, 11, c.muted, 600),
      text(242, 196, said, said.length > 26 ? 12 : 15, solved ? c.greenDark : c.ink));
  }

  function drawJoin() {
    svg.append(text(200, 20, 'Join the two parts with one word', 12, c.muted));
    const tone = picked === null ? null : solved ? { fill: c.greenSoft, stroke: c.green, ink: c.greenDark } : { fill: c.amberSoft, stroke: c.amber, ink: c.amberDark };
    svg.append(
      ui.s('rect', { x: 14, y: 34, width: 372, height: 34, rx: 8, fill: c.blueSoft, stroke: c.blue }),
      text(200, 56, task.a, 15, c.blueDark),
      ui.s('rect', { x: 140, y: 76, width: 120, height: 34, rx: 8, fill: tone ? tone.fill : c.paper, stroke: tone ? tone.stroke : c.muted, 'stroke-width': 1.5, 'stroke-dasharray': tone ? null : '5 4' }),
      text(200, 98, picked || '?', 15, tone ? tone.ink : c.muted),
      ui.s('rect', { x: 14, y: 118, width: 372, height: 34, rx: 8, fill: c.tealSoft, stroke: c.teal }),
      text(200, 140, task.b, 15, c.tealDark),
      text(200, 176, 'Tap a joining word (a conjunction):', 12, c.muted));
    joiners.forEach((word, i) => {
      const x = 6 + i * 78;
      svg.append(tap(`Use the joining word ${word}`, () => pickJoiner(word),
        ui.s('rect', { x, y: 188, width: 74, height: 34, rx: 17, fill: word === picked ? c.ink : c.paper, stroke: c.ink, 'stroke-width': 1.5 }),
        text(x + 37, 210, word, 13, word === picked ? c.paper : c.ink)));
    });
  }

  // Redrawing replaces the tap targets, so put keyboard focus back on the one that was pressed.
  const keepFocus = paint => {
    const at = svg.contains(document.activeElement) ? document.activeElement.getAttribute('aria-label') : null;
    paint();
    if (at) { const again = [...svg.querySelectorAll('[data-tap]')].find(g => g.getAttribute('aria-label') === at); if (again) again.focus(); }
  };

  function draw() {
    keepFocus(() => { ui.clear(svg); if (mode === 'speech') drawSpeech(); else drawJoin(); });
  }

  ui.choices([{ value: 'speech', label: 'Speech marks' }, { value: 'join', label: 'Joining words' }], mode, value => { mode = value; task = null; next(); });
  ui.breakRow();
  ui.button('Give me one to try', next, { primary: true });
  next();
});

// y3-clue-detective: a short text of four sentences. Find it (retrieval): tap the sentence that tells you
// the answer. Work it out (inference): tap a clue sentence, then pick the meaning of the clue.
// config: { start: 'find' | 'clue' }  (the kind of question shown first; they then take turns)
ExaLearnModels.register('y3-clue-detective', (ui, config) => {
  const c = ui.colors;
  const texts = [
    { lines: ["Jack ate his toast at seven o'clock.", 'He grabbed his big blue umbrella.', 'Outside, his wellies squelched on the path.', 'Drops ran down the window of the bus.'],
      find: { q: "What colour was Jack's umbrella?", at: 1, answer: 'blue', look: 'umbrella' },
      clue: { q: 'What was the weather like?', at: [1, 2, 3], options: ['It was raining', 'It was sunny', 'It was snowing'],
        miss: 'Toast is eaten in any weather. Find something you would see or hear on one kind of day.', why: 'An umbrella, squelchy wellies and drops on the window all point to rain.' } },
    { lines: ['Maya waited at the side of the stage.', 'Her hands were shaking and her mouth felt dry.', 'She was holding a silver recorder.', 'The hall was full of mums and dads.'],
      find: { q: 'What was Maya holding?', at: 2, answer: 'a silver recorder', look: 'holding' },
      clue: { q: 'How did Maya feel?', at: [1], options: ['Nervous', 'Bored', 'Angry'],
        miss: "That does not show a feeling. Look for what Maya's body is doing.", why: 'Shaking hands and a dry mouth happen when you feel nervous.' } },
    { lines: ["Biscuit's bowl was empty again.", 'He wagged his tail and ran to the cupboard.', 'Then he sat down and looked up at Dad.', 'Dad laughed and reached for the tin.'],
      find: { q: 'Where did Biscuit run to?', at: 1, answer: 'to the cupboard', look: 'ran' },
      clue: { q: 'What kind of pet is Biscuit?', at: [1], options: ['A dog', 'A goldfish', 'A hamster'],
        miss: 'That does not tell you what kind of pet he is. Find something only one kind of pet does.', why: 'Dogs wag their tails when they are pleased.' } },
    { lines: ['Gran put eight candles on the cake.', 'Balloons hung from every door.', 'Ali kept running to the window to look out.', 'At last, the doorbell rang.'],
      find: { q: 'How many candles were on the cake?', at: 0, answer: 'eight', look: 'candles' },
      clue: { q: "What is happening at Ali's house today?", at: [0, 1], options: ['Birthday party', 'School trip', 'Bedtime'],
        miss: 'That shows somebody is coming, but not the reason. Look at the things in the house.', why: 'Candles on a cake and balloons mean a birthday party.' } }
  ];
  let kind = config.start === 'clue' ? 'find' : 'clue';   // flipped by the first next()
  let story = null, clueAt = -1, picked = -1, solved = false, options = [];

  const svg = ui.svg(400, 280, 'Clue detective: a short text with a question to answer');
  const onKey = fn => e => { if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); fn(); } };
  const tap = (label, fn, ...children) => ui.s('g', { 'data-tap': 1, role: 'button', tabindex: 0, 'aria-label': label, on: { click: fn, keydown: onKey(fn) } }, ...children);
  const text = (x, y, value, size, fill, weight, anchor) => ui.s('text', { x, y, 'text-anchor': anchor || 'middle', 'font-size': size, 'font-weight': weight || 700, fill, text: value });

  function next() {
    kind = kind === 'find' ? 'clue' : 'find';              // take turns: find it, then work it out
    let s = ui.pick(texts);
    if (s === story) s = texts[(texts.indexOf(s) + 1) % texts.length];
    story = s; clueAt = -1; picked = -1; solved = false;
    options = ui.shuffle(story.clue.options);
    draw();
    ui.say(kind === 'find' ? 'The answer is written in the text. Tap the sentence that tells you.' : 'The text never says it! Tap a sentence that gives you a clue.');
  }

  function tapLine(i) {
    if (solved) { ui.say('Case closed! Press the button for a new one.', 'good'); return; }
    if (kind === 'find') {
      if (i === story.find.at) { solved = true; clueAt = i; draw(); ui.say(`Found it! The text says it: ${story.find.answer}. Finding the words is called retrieval.`, 'good'); }
      else ui.say(`That sentence does not tell you. Hunt for the word "${story.find.look}".`, 'try');
      return;
    }
    if (!story.clue.at.includes(i)) { ui.say(story.clue.miss, 'try'); return; }
    clueAt = i; picked = -1;
    draw();
    ui.say('Good clue! Now use the things you already know. Tap the answer the clue points to.');
  }

  function pickAnswer(n) {
    if (solved) return;
    picked = n;
    solved = options[n] === story.clue.options[0];
    draw();
    if (solved) ui.say(`Great detective work! ${story.clue.why} Clue + your own knowledge = inference.`, 'good');
    else ui.say('Does your clue really show that? Read the yellow sentence again and think.', 'try');
  }

  // Redrawing replaces the tap targets, so put keyboard focus back on the one that was pressed.
  const keepFocus = paint => {
    const at = svg.contains(document.activeElement) ? document.activeElement.getAttribute('aria-label') : null;
    paint();
    if (at) { const again = [...svg.querySelectorAll('[data-tap]')].find(g => g.getAttribute('aria-label') === at); if (again) again.focus(); }
  };

  function draw() { keepFocus(paint); }

  function paint() {
    ui.clear(svg);
    const find = kind === 'find';
    svg.append(
      ui.s('rect', { x: 8, y: 6, width: 384, height: 48, rx: 8, fill: find ? c.blueSoft : c.violetSoft, stroke: find ? c.blue : c.violet }),
      text(200, 24, find ? 'FIND IT (retrieval)' : 'WORK IT OUT (inference)', 11, find ? c.blueDark : c.violetDark),
      text(200, 44, find ? story.find.q : story.clue.q, 14, c.ink));
    story.lines.forEach((line, i) => {
      const y = 62 + i * 40, on = i === clueAt;
      svg.append(tap(`Sentence ${i + 1}: ${line}`, () => tapLine(i),
        ui.s('rect', { x: 8, y, width: 384, height: 34, rx: 8, fill: on ? (find ? c.greenSoft : c.amberSoft) : c.paper, stroke: on ? (find ? c.green : c.amber) : c.line, 'stroke-width': 1.5 }),
        text(20, y + 22, line, 13, c.ink, on ? 700 : 500, 'start')));
    });
    if (find || clueAt < 0) {
      svg.append(text(200, 252, find ? 'Retrieval: the answer is in the words.' : 'Inference: use clues to work it out.', 12, c.muted, 600));
      return;
    }
    options.forEach((option, n) => {
      const x = 8 + n * 130, right = solved && n === picked, tried = !solved && n === picked;
      svg.append(tap(`Answer: ${option}`, () => pickAnswer(n),
        ui.s('rect', { x, y: 230, width: 124, height: 38, rx: 19, fill: right ? c.greenSoft : tried ? c.amberSoft : c.paper, stroke: right ? c.green : tried ? c.amber : c.ink, 'stroke-width': 1.5 }),
        text(x + 62, 254, option, 12, right ? c.greenDark : c.ink)));
    });
  }

  ui.button('Give me one to try', next, { primary: true });
  next();
});
