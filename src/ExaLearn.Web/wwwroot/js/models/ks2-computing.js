(() => {
  const { investigate } = window.ExaLearnModels;
  const primary = { primary: true };

  function robotActivity(key, debug) {
    investigate(key, ({ ui, set, label, play, cancel, say }) => {
      const words = { F: 'Forward', L: 'Left', R: 'Right' };
      const directions = [[1, 0, 'right'], [0, 1, 'down'], [-1, 0, 'left'], [0, -1, 'up']];
      const targetX = debug ? 1 : 2;
      let commands = debug ? ['F', 'R', 'F'] : [];
      let x, y, turns, next, blocked;
      function position(col, row, angle) {
        set('robot', { transform: `translate(${col * 40} ${(row - 2) * 40}) rotate(${angle} 136 133)` });
      }
      function controls() {
        label('out', commands.length ? commands.map((c, i) => `${i === next ? '▸' : ''}${c === 'F' ? 'Go' : words[c]}`).join(' · ') : 'Program empty');
        step.disabled = next >= commands.length || blocked;
        addButtons.forEach(button => { button.disabled = commands.length >= 8; });
        if (undo) undo.disabled = commands.length === 0;
      }
      function rewind() {
        cancel();
        x = 0; y = 2; turns = next = 0; blocked = false;
        position(x, y, 0);
        controls();
        say(debug ? `Middle command: ${words[commands[1]]}. Step through and check the heading after step two.` : `Start facing right. ${commands.length ? 'Step through your program to reach the star.' : 'Add forward and turn commands to plan a delivery to the star.'}`);
      }
      function advance() {
        const command = commands[next++];
        const oldX = x, oldY = y, oldTurns = turns;
        if (command === 'F') {
          const [dx, dy] = directions[((turns % 4) + 4) % 4];
          if (x + dx < 0 || x + dx > 3 || y + dy < 0 || y + dy > 2) blocked = true;
          else { x += dx; y += dy; }
        } else turns += command === 'R' ? 1 : -1;
        play(320, t => position(oldX + (x - oldX) * t, oldY + (y - oldY) * t, 90 * (oldTurns + (turns - oldTurns) * t)));
        controls();
        const heading = directions[((turns % 4) + 4) % 4][2];
        const location = `Column ${x + 1}, row ${3 - y} from the bottom, facing ${heading}.`;
        if (blocked) say(`Step ${next} reached the edge. ${location} Check the earlier turn and retest.`, 'try');
        else if (next === commands.length) {
          const delivered = x === targetX && y === 1;
          say(delivered ? `Delivered. ${location} Your program finishes on the star.` : `Program finished away from the star. ${location} Change a command and try again.`, delivered ? 'good' : 'try');
        } else say(`Step ${next}: ${words[command]}. ${location} Predict the next move.`);
      }
      const addButtons = [];
      let undo;
      if (debug) {
        ui.label('Middle command');
        ui.choices(Object.entries(words).map(([value, name]) => ({ value, label: name })), 'R', c => { commands[1] = c; rewind(); });
      } else {
        for (const [c, name] of Object.entries(words)) addButtons.push(ui.button(`Add ${name.toLowerCase()}`, () => { commands.push(c); rewind(); }));
        undo = ui.button('Undo last', () => { commands.pop(); rewind(); });
      }
      ui.breakRow();
      const step = ui.button('Run next command', advance, primary);
      ui.button('Rewind robot', rewind);
      rewind();
    });
  }
  robotActivity('y3-robot-route', false);
  robotActivity('y3-robot-debug', true);

  investigate('y4-lighthouse-loop', ({ ui, part, set, label, say }) => {
    let count = 3, beat = 0;
    function draw() {
      const total = count * 2, on = beat % 2 === 1;
      const cells = [];
      for (let i = 0; i < total; i++) {
        const x = 148 + i * 23;
        cells.push(ui.s('rect', { x, y: 79, width: 19, height: 25, rx: 3, fill: i % 2 ? ui.colors.paper : ui.colors.amberSoft, stroke: i + 1 === beat ? ui.colors.blue : ui.colors.muted, 'stroke-width': i + 1 === beat ? 3 : 1 }));
        cells.push(ui.s('text', { x: x + 9.5, y: 96, 'text-anchor': 'middle', 'font-size': 11, text: i % 2 ? '0' : '1' }));
      }
      part('beats').replaceChildren(...cells);
      set('lamp', { fill: on ? '#FCD34D' : '#CBD5E1' });
      label('pattern', '1 = lamp on  ·  0 = lamp off');
      label('out', `Beat ${beat} of ${total}  ·  Lamp ${on ? 'on' : 'off'}`);
      step.disabled = beat === total;
      say(beat === 0 ? `Repeat ON, OFF ${count} times. Predict how many beats are needed and step the signal.` : `Beat ${beat} of ${total}. Lamp ${on ? 'on' : 'off'}. ${Math.floor(beat / 2)} complete signals so far.`);
    }
    ui.slider('Number of repeats', 1, 5, count, 1, n => { count = n; beat = 0; draw(); });
    const step = ui.button('Advance one beat', () => { beat++; draw(); }, primary);
    ui.button('Restart signal', () => { beat = 0; draw(); });
    draw();
  });

  investigate('y4-pattern-printer', ({ ui, part, label, say }) => {
    const patterns = { 'Star, dot': ['★', '●'], 'Star, dot, dot': ['★', '●', '●'], 'Dot, star, star': ['●', '★', '★'] };
    let motif = 'Star, dot', printed = 0;
    function draw() {
      const stamps = part('strip').children;
      const sequence = patterns[motif];
      for (let i = 0; i < stamps.length; i++) {
        const glyph = stamps[i].querySelector('text');
        const shape = sequence[i % sequence.length];
        glyph.textContent = i < printed ? shape : '';
        glyph.setAttribute('fill', shape === '★' ? ui.colors.amberDark : ui.colors.tealDark);
      }
      label('out', `Motif: ${motif.toLowerCase()}`);
      next.disabled = printed === 8;
      const last = sequence[(printed - 1) % sequence.length] === '★' ? 'star' : 'dot';
      say(printed === 0 ? 'Empty strip. Predict the shape at position five, then print one stamp at a time.' : `Position ${printed} is a ${last}. ${printed === 8 ? 'The strip is full. Try a different motif.' : 'Predict the next stamp before printing.'}`);
    }
    ui.choices(Object.keys(patterns), motif, value => { motif = value; printed = 0; draw(); });
    const next = ui.button('Print one stamp', () => { printed++; draw(); }, primary);
    ui.button('Clear strip', () => { printed = 0; draw(); });
    draw();
  });

  investigate('y5-greenhouse-fan', ({ ui, label, set, play, say }) => {
    let temperature = 24, threshold = 25;
    function draw() {
      const active = temperature > threshold;
      label('reading', `${temperature} °C`);
      label('threshold', `${threshold} °C?`);
      label('state', active ? 'Fan on' : 'Fan off');
      label('out', `${temperature} > ${threshold} is ${active}`);
      play(700, t => set('fan', { transform: `rotate(${active ? t * 180 : 0} 332 91)` }));
      const reason = temperature === threshold ? 'is equal to' : active ? 'is greater than' : 'is below';
      say(`${temperature} °C ${reason} ${threshold} °C. The condition is ${active}, so the fan is ${active ? 'on' : 'off'}.`);
    }
    ui.slider('Sensor reading (°C)', 15, 35, temperature, 1, n => { temperature = n; draw(); });
    ui.slider('Threshold (°C)', 18, 30, threshold, 1, n => { threshold = n; draw(); });
    draw();
  });

  investigate('y5-rain-counter', ({ ui, set, label, play, cancel, say }) => {
    let total = 0;
    function tip(count) {
      const before = total;
      total += count;
      play(450 * count, t => {
        const elapsed = t * count;
        set('bucket', { transform: `rotate(${24 * Math.sin(elapsed * Math.PI * 2)} 98 126)` });
        label('total', `${before + Math.floor(elapsed)} mm`);
      });
      say(`${before} + ${count} = ${total} mm stored in total. Each tip adds one millimetre.`);
    }
    ui.button('Send one tip', () => tip(1), primary);
    ui.button('Send three tips', () => tip(3));
    ui.button('Start new day', () => {
      cancel(); total = 0;
      set('bucket', { transform: 'rotate(0 98 126)' });
      label('total', '0 mm');
      say('New day. The reset sets total to zero. The next tip will add one.');
    });
    say('The gauge starts at zero. Predict the display after three tip signals.');
  });
})();
