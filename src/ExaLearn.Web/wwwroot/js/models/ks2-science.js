(() => {
  const { investigate } = window.ExaLearnModels;
  const primary = { primary: true };

  investigate('y3-pole-trolley', ({ ui, part, label, move, play, cancel, say }) => {
    let held = 'N', free = 'S';
    function face(group, left, right) {
      for (const [side, pole] of [['left', left], ['right', right]]) {
        group.querySelector(`[data-part="${side}"]`).textContent = pole;
        group.querySelector(`[data-part="${side}-half"]`).setAttribute('fill', pole === 'N' ? '#B91C1C' : ui.colors.blue);
      }
    }
    const other = pole => pole === 'N' ? 'S' : 'N';
    function reset() {
      cancel();
      move('moving', 0, 0);
      face(part('fixed'), other(held), held);
      face(part('free'), free, other(free));
      label('out', `${held} faces ${free}`);
      say(`${held} faces ${free}. Predict what the free trolley will do.`);
    }
    ui.button('Turn held magnet', () => { held = other(held); reset(); });
    ui.button('Turn free magnet', () => { free = other(free); reset(); });
    ui.breakRow();
    function release(guess) {
      const repel = held === free;
      play(750, t => move('moving', t * (repel ? 68 : -55), 0));
      label('out', repel ? 'The gap grows' : 'The gap shrinks');
      const result = repel ? 'Matching poles repel, so the free trolley rolls away.' : 'Different poles attract, so the free trolley rolls closer.';
      say((guess === repel ? 'You predicted it. ' : 'Watch the gap. ') + result, guess === repel ? 'good' : 'try');
    }
    ui.button('Predict closer & release', () => release(false), primary);
    ui.button('Predict away & release', () => release(true));
    reset();
  });

  investigate('y3-magnetic-materials', ({ ui, set, label, move, play, cancel, say }) => {
    const samples = {
      'Steel paper clip': { d: 'M187 134v-17q0-11 10-11t10 11v23q0 14-14 14t-14-14v-24', colour: '#475569', lifts: true },
      'Iron washer': { d: 'M179 129a18 18 0 1 0 36 0a18 18 0 1 0-36 0 M189 129a8 8 0 1 1 16 0a8 8 0 1 1-16 0', colour: '#475569', lifts: true },
      'Copper ring': { d: 'M181 130a17 17 0 1 0 34 0a17 17 0 1 0-34 0', colour: '#B45309', lifts: false },
      'Wooden stick': { d: 'M173 145l40-36 5 6-40 36Z', colour: '#92400E', lifts: false }
    };
    let name = 'Steel paper clip';
    function select(next) {
      cancel();
      name = next;
      move('sample', 0, 0);
      set('shape', { d: samples[name].d, stroke: samples[name].colour });
      label('name', name);
      say(`The ${name.toLowerCase()} is behind thin card. Will it lift to the card or stay still?`);
    }
    ui.choices(Object.keys(samples), name, select);
    ui.breakRow();
    function test(guess) {
      const lifted = samples[name].lifts;
      play(550, t => move('sample', 0, lifted ? -13 * t : 0));
      say(`${guess === lifted ? 'You predicted it.' : 'Look again.'} ${name} ${lifted ? 'rises to the underside of the card. The magnet attracts it through the card.' : 'stays still. This material shows no noticeable pull from the classroom magnet.'}`, guess === lifted ? 'good' : 'try');
    }
    ui.button('Predict lift & test', () => test(true), primary);
    ui.button('Predict stay & test', () => test(false));
    select(name);
  });

  investigate('y3-magnet-gap', ({ ui, label, move, cancel, play, say }) => {
    const reach = { 'Magnet A': 2, 'Magnet B': 4 };
    let magnet = 'Magnet A', gap = 5;
    function position(fraction = 0) {
      move('clip', 116 + 29 * gap - 257 - 29 * gap * fraction, 0);
    }
    function ready() {
      cancel();
      position();
      label('out', `${magnet} · starting gap ${gap} cm`);
      say(`${magnet}, ${gap} cm gap. Test the clip, then find the largest marked gap that works.`);
    }
    ui.choices(Object.keys(reach), magnet, value => { magnet = value; ready(); });
    ui.slider('Starting gap (cm)', 1, 6, gap, 1, value => { gap = value; ready(); });
    ui.button('Test this gap', () => {
      const pulls = gap <= reach[magnet];
      play(550, t => position(pulls ? t : 0));
      label('out', `${magnet} at ${gap} cm · ${pulls ? 'clip moved' : 'clip stayed still'}`);
      say(`${magnet} ${pulls ? 'pulled the clip' : 'did not move the clip'} from ${gap} cm in this model. ${pulls ? 'Try a wider gap.' : 'Try a smaller gap.'}`);
    }, primary);
    ready();
  });

  investigate('y3-reflected-light', ({ ui, svg, set, label, say }) => {
    let lit = true, blocked = false;
    const screen = ui.s('path', { d: 'M268 78v64', stroke: ui.colors.violet, 'stroke-width': 7 });
    svg.append(screen);
    function draw() {
      set('incoming', { visibility: lit ? 'visible' : 'hidden' });
      set('reflected', { visibility: lit ? 'visible' : 'hidden' });
      set('reflected', { transform: blocked ? 'translate(228 86) scale(.56) translate(-228 -86)' : '' });
      set('toy', { opacity: lit ? 1 : .35 });
      screen.setAttribute('visibility', blocked ? 'visible' : 'hidden');
      const visible = lit && !blocked;
      label('out', visible ? 'Torch → toy → eye' : 'No light from the toy reaches the eye');
      torch.textContent = lit ? 'Switch torch off' : 'Switch torch on';
      card.textContent = blocked ? 'Remove screen' : 'Add screen';
      say(!lit ? 'The torch is off. In this dark den no light reaches the toy.' : blocked ? 'Light reaches the toy, but the screen blocks the reflected light on its way to the eye.' : 'The torch lights the toy. Some reflected light reaches the eye, so the toy is visible.');
    }
    const torch = ui.button('', () => { lit = !lit; draw(); }, primary);
    const card = ui.button('', () => { blocked = !blocked; draw(); });
    draw();
  });

  investigate('y3-shadow-stage', ({ ui, set, say }) => {
    function draw(distance) {
      // The point lamp is 10 model units from the screen. Similar triangles give the shadow height.
      const x = 45 + 29.5 * distance;
      const halfPuppet = 16, halfShadow = halfPuppet * 10 / distance;
      set('puppet', { x: x - 3, y: 102 - halfPuppet, height: 2 * halfPuppet });
      set('shadow', { d: `M340 ${102 - halfShadow}v${halfShadow * 2}` });
      set('rays', { d: `M45 102L340 ${102 - halfShadow} M45 102L340 ${102 + halfShadow}` });
      say(`Puppet ${distance} steps from the lamp. The shadow is about ${(10 / distance).toFixed(1)} times the puppet’s height. Try moving it ${distance > 5 ? 'closer to the lamp' : 'towards the screen'}.`);
    }
    ui.slider('Steps from lamp', 3, 9, 5, 1, draw);
    draw(5);
  });

  function bulb({ ui, part, set, play }) {
    const lamp = part('lamp');
    const halo = ui.s('circle', { cx: lamp.getAttribute('cx'), cy: lamp.getAttribute('cy'), r: 28, fill: '#FDE68A', opacity: 0 });
    lamp.before(halo);
    return on => {
      set('lamp', { fill: on ? '#FDE68A' : ui.colors.paper });
      const from = Number(halo.getAttribute('opacity'));
      play(320, t => halo.setAttribute('opacity', from + ((on ? .65 : 0) - from) * t));
    };
  }

  investigate('y4-circuit-loop', model => {
    const { ui, svg, set, label, say, play } = model;
    const light = bulb(model);
    const arrows = [[70, 129, -90], [112, 62, 0], [350, 82, 90], [310, 142, 180]]
      .map(([x, y, angle]) => {
        const arrow = ui.s('path', { d: 'M-7 -4l7 4-7 4', stroke: ui.colors.tealDark, fill: 'none', 'stroke-width': 3 });
        svg.append(ui.s('g', { transform: `translate(${x} ${y}) rotate(${angle})` }, arrow));
        return arrow;
      });
    function connect(closed) {
      set('link', { d: closed ? 'M145 62H253' : 'M145 62h58l21-15' });
      label('gap-label', closed ? 'Contacts joined' : 'Loose lead');
      light(closed);
      trace.disabled = !closed;
      arrows.forEach(arrow => arrow.setAttribute('visibility', 'hidden'));
      say(closed ? 'Bulb on. Both bulb contacts connect to opposite cell terminals. Charge flows all the way around the loop.' : 'Bulb off. The loose wire leaves a gap. Trace from the positive end to find the break.');
    }
    ui.choices(['Loose lead', 'Join lead'], 'Loose lead', choice => connect(choice === 'Join lead'));
    const trace = ui.button('Trace current', () => {
      arrows.forEach(arrow => arrow.setAttribute('visibility', 'visible'));
      play(1400, t => arrows.forEach(arrow => arrow.setAttribute('transform', `translate(${36 * t} 0)`)));
      say('The arrows show current around the complete loop, from + through the bulb and back to −. Current flows on both sides of the glowing bulb.');
    }, primary);
    connect(false);
  });

  investigate('y4-switch-detective', model => {
    const { ui, set, say } = model;
    const light = bulb(model);
    let closed = false, connected = false;
    function draw() {
      const on = closed && connected;
      set('switch', { d: closed ? 'M112 67h78' : 'M112 67l65-25' });
      set('lead', { d: connected ? 'M340 97v28' : 'M340 97l-11 17' });
      light(on);
      toggle.textContent = closed ? 'Open switch' : 'Close switch';
      wire.textContent = connected ? 'Loosen return lead' : 'Attach return lead';
      const reason = on ? 'The switch and return lead both complete the loop.' : !closed && !connected ? 'Find the two gaps. Is closing only the switch enough?' : !closed ? 'The return lead is attached, but the switch leaves a gap.' : 'The switch is closed, but the return lead still has a gap.';
      say(`Bulb ${on ? 'on' : 'off'}. ${reason}`, on ? 'good' : undefined);
    }
    const toggle = ui.button('', () => { closed = !closed; draw(); }, primary);
    const wire = ui.button('', () => { connected = !connected; draw(); });
    draw();
  });

  investigate('y4-conductor-bench', model => {
    const { ui, set, label, say } = model;
    const light = bulb(model);
    const samples = {
      'Copper': { fill: '#FDBA74', conducts: true }, 'Aluminium': { fill: '#CBD5E1', conducts: true },
      'Dry plastic': { fill: '#C4B5FD', conducts: false }, 'Dry rubber': { fill: '#64748B', conducts: false }
    };
    let material = 'Copper';
    function select(value) {
      material = value;
      set('strip', { x: 162, width: 74, fill: samples[value].fill });
      label('gap-label', value);
      light(false);
      say(`${value} is ready. Predict the bulb state when both clips touch the sample.`);
    }
    function test(guess) {
      const conducts = samples[material].conducts;
      set('strip', { x: 145, width: 108 });
      light(conducts);
      say(`${guess === conducts ? 'You predicted it.' : 'Look at the bulb.'} ${material} ${conducts ? 'conducts. Current passes through the sample and the bulb lights.' : 'insulates. The bulb stays off even with the sample touching both clips.'}`, guess === conducts ? 'good' : 'try');
    }
    ui.choices(Object.keys(samples), material, select);
    ui.breakRow();
    ui.button('Predict on & test', () => test(true), primary);
    ui.button('Predict off & test', () => test(false));
    select(material);
  });

  function soundActivity(key, changePitch) {
    investigate(key, ({ ui, svg, label, set, play, cancel, say }) => {
      let cycles = 3, height = changePitch ? 22 : 8;
      const dot = ui.s('circle', { r: 4, fill: ui.colors.violet, cx: 117, cy: 91 });
      svg.append(dot);
      function draw() {
        cancel();
        const points = [];
        for (let i = 0; i <= 144; i++) {
          const phase = i / 144;
          points.push(`${i ? 'L' : 'M'}${117 + phase * 257} ${91 - height * Math.sin(phase * cycles * 2 * Math.PI)}`);
        }
        set('trace', { d: points.join(' ') });
        set('speaker', { transform: 'translate(0 0)' });
        dot.setAttribute('cx', 117);
        dot.setAttribute('cy', 91);
        const detail = changePitch ? `${cycles} complete vibrations in the same time window` : `Vibration size ${height / 8} of 4 · same pitch`;
        label('out', detail);
        say(changePitch ? `${detail}. Increase the count for a higher note, then play the movement.` : `${detail}. Taller peaks represent a louder sound at the same distance.`);
      }
      if (changePitch) ui.slider('Cycles in the time window', 1, 6, cycles, 1, value => { cycles = value; draw(); });
      else ui.slider('Size of vibration', 1, 4, height / 8, 1, value => { height = value * 8; draw(); });
      ui.button('Play slow motion', () => {
        play(2200, t => {
          const wave = Math.sin(t * cycles * 2 * Math.PI);
          dot.setAttribute('cx', 117 + 257 * t);
          dot.setAttribute('cy', 91 - height * wave);
          set('speaker', { transform: `translate(${wave * height / 4} 0)` });
        }, () => say(`One time window completed. The speaker made ${cycles} vibrations. ${changePitch ? 'Try a different rate.' : 'Try a different height and compare the spacing.'}`));
      }, primary);
      // A short, user-triggered note follows the same two variables as the slowed-down trace.
      if (window.AudioContext) {
        const listen = ui.button('Hear the note', async () => {
          let context;
          listen.disabled = true;
          try {
            context = new AudioContext();
            await context.resume();
            const tone = context.createOscillator();
            const gain = context.createGain();
            tone.frequency.value = 110 * cycles;
            const now = context.currentTime;
            gain.gain.setValueAtTime(0, now);
            gain.gain.linearRampToValueAtTime(height / 480, now + .04);
            gain.gain.setValueAtTime(height / 480, now + .65);
            gain.gain.linearRampToValueAtTime(0, now + .72);
            tone.connect(gain).connect(context.destination);
            tone.onended = () => { context.close(); listen.disabled = false; };
            tone.start(now);
            tone.stop(now + .73);
          } catch {
            if (context && context.state !== 'closed') await context.close();
            listen.disabled = false;
            say('Sound playback is unavailable here. Use slow motion to compare the vibrations.');
          }
        });
      }
      draw();
    });
  }
  soundActivity('y4-sound-pitch', true);
  soundActivity('y4-sound-volume', false);

  investigate('y5-parachute-drop', ({ ui, set, move, label, play, cancel, say }) => {
    const designs = { Small: { radius: 19, time: 1 }, Medium: { radius: 28, time: 1.5 }, Wide: { radius: 38, time: 2 } };
    let design = 'Wide';
    function prepare(next) {
      cancel();
      design = next;
      const r = designs[design].radius;
      set('cloth', { d: `M${295 - r} 52q${r} ${-r} ${2 * r} 0Z` });
      set('strings', { d: `M${295 - r} 52l${r} 22 ${r} -22` });
      move('reference', 0, 0);
      move('test', 0, 0);
      label('out', 'Both loads at the same starting height');
      say(`The reference canopy is small. The test canopy is ${design.toLowerCase()}. Predict whether they will land together.`);
    }
    ui.choices(Object.keys(designs), design, prepare);
    ui.button('Release both', () => {
      const time = designs[design].time;
      play(time * 1000, t => {
        move('reference', 0, Math.min(1, t * time) * 70);
        move('test', 0, t * 70);
      }, () => {
        label('out', `Reference 1 s  ·  Test ${time} s`);
        say(`Sample drop times: reference 1 second, test ${time} ${time === 1 ? 'second' : 'seconds'}. ${time === 1 ? 'Equal canopies land together in this model.' : 'The larger canopy takes longer over the same distance.'}`);
      });
    }, primary);
    prepare(design);
  });

  investigate('y5-lever-lift', ({ ui, set, move, label, play, cancel, say }) => {
    let arm = 1;
    function ready(n) {
      arm = n;
      cancel();
      move('effort', (arm - 1) * 36, 0);
      set('beam', { transform: 'rotate(0 200 103)' });
      label('out', `Load: 3 × 1  ·  Effort: 1 × ${arm}`);
      say(`The one-unit effort acts ${arm} ${arm === 1 ? 'mark' : 'marks'} right of the pivot. Predict whether the load will rise, sink or balance.`);
    }
    ui.slider('Effort distance (marks)', 1, 4, arm, 1, ready);
    ui.button('Release beam', () => {
      const angle = Math.sign(arm - 3) * 11;
      play(700, t => set('beam', { transform: `rotate(${angle * t} 200 103)` }));
      say(arm === 3 ? 'Balanced. One unit at three marks matches three units at one mark.' : arm > 3 ? 'The load rises. The effort has the greater turning effect because its arm is long enough.' : 'The load sinks. The load has the greater turning effect. Move the effort further out and test again.');
    }, primary);
    ready(arm);
  });

  investigate('y5-gear-train', ({ ui, set, label, play, cancel, say }) => {
    let driver = '12-tooth driver';
    function draw(small, large) {
      set('small', { transform: `rotate(${small} 155 99)` });
      set('large', { transform: `rotate(${large} 242 99)` });
    }
    function select(value) {
      cancel();
      driver = value;
      draw(0, 0);
      label('out', 'Both marks start at the top');
      say(`The ${driver} will make one clockwise turn. Predict the partner’s direction and number of turns.`);
    }
    ui.choices(['12-tooth driver', '24-tooth driver'], driver, select);
    ui.button('Turn driver once', () => {
      const smallDrives = driver === '12-tooth driver';
      play(2100, t => draw(t * (smallDrives ? 360 : -720), t * (smallDrives ? -180 : 360)), () => {
        label('out', smallDrives ? '12 teeth pass · partner makes ½ turn' : '24 teeth pass · partner makes 2 turns');
        say(smallDrives ? 'The 24-tooth partner moved half a turn anticlockwise. Its mark finishes at the bottom.' : 'The 12-tooth partner made two full turns anticlockwise. Its mark returns to the top.');
      });
    }, primary);
    select(driver);
  });

  investigate('y5-earth-spin', ({ ui, set, label, play, cancel, say }) => {
    const phases = ['noon', 'sunset', 'midnight', 'sunrise'];
    let hours = 0, drawn = 0;
    function position(h) {
      const angle = h * Math.PI / 12;
      set('town', { cx: 240 - 50 * Math.cos(angle), cy: 94 + 50 * Math.sin(angle) });
    }
    function report() {
      const phase = phases[(hours / 6) % 4];
      label('out', `${hours} hours elapsed · ${phase}`);
      say(`After ${hours} hours the town is at ${phase}. ${phase === 'noon' ? 'The town faces the Sun.' : phase === 'midnight' ? 'The town faces away from the Sun.' : phase === 'sunset' ? 'It is crossing from the lit half to the dark half.' : 'It is crossing from the dark half into daylight.'}`);
    }
    ui.button('Advance 6 hours', () => {
      const start = drawn;
      hours += 6;
      play(850, t => { drawn = start + (hours - start) * t; position(drawn); }, report);
    }, primary);
    ui.button('Return to noon', () => { cancel(); hours = drawn = 0; position(0); report(); });
    report();
  });

  investigate('y5-earth-moon-orbits', ({ ui, move, set, label, play, cancel, say }) => {
    let day = 0, drawn = 0;
    function position(d) {
      const earth = d * Math.PI * 2 / 365, moon = d * Math.PI * 2 / 27;
      move('system', 124 * (Math.cos(earth) - 1), -53 * Math.sin(earth));
      set('moon', { cx: 324 + 24 * Math.cos(moon), cy: 100 - 24 * Math.sin(moon) });
      label('out', `Model day ${Math.round(d)}`);
    }
    function advance(days) {
      const start = drawn;
      day += days;
      play(days === 365 ? 4200 : days === 27 ? 1800 : 450, t => { drawn = start + (day - start) * t; position(drawn); }, () => {
        const elapsed = `Model day ${day}. `;
        say(elapsed + (days === 365 ? 'Earth has completed one more orbit of the Sun. The Moon has gone around Earth more than thirteen times.' : days === 27 ? 'The Moon has gone around Earth once more. Earth has moved part of the way around the Sun.' : 'Both Earth and the Moon moved along their own paths.'));
      });
    }
    ui.button('Advance 1 day', () => advance(1));
    ui.button('Follow 27 days', () => advance(27), primary);
    ui.button('Follow 365 days', () => advance(365));
    ui.button('Start again', () => { cancel(); day = drawn = 0; position(0); say('Back at day zero. Follow the blue Earth and its grey Moon.'); });
    say('Start at day zero. Predict where the Moon and Earth will be after 27 days.');
  });

  investigate('y5-magnetic-crane', ({ ui, svg, part, set, move, say, play, cancel }) => {
    svg.append(part('can'));
    let material = 'Steel', on = false, overBin = false, canInBin = false;
    let headX = 0, canX = 0, canY = 0;
    function draw(h, x, y) {
      headX = h; canX = x; canY = y;
      move('head', h, 0);
      move('can', x, y);
    }
    function settle() {
      const from = [headX, canX, canY];
      const headTarget = overBin ? 194 : 0;
      const held = on && material === 'Steel' && canInBin === overBin;
      const canTarget = canInBin ? 194 : 0, height = held ? -36 : 0;
      set('core', { fill: on ? ui.colors.amberSoft : ui.colors.blueSoft });
      power.textContent = on ? 'Switch current off' : 'Switch current on';
      travel.textContent = overBin ? 'Move over belt' : 'Move over bin';
      play(650, t => draw(from[0] + (headTarget - from[0]) * t, from[1] + (canTarget - from[1]) * t, from[2] + (height - from[2]) * t));
      const where = canInBin ? 'in the bin' : 'on the belt';
      say(held ? `Current on. The iron head holds the steel can above the ${overBin ? 'bin. Switch off to release it.' : 'belt. Move it over the bin.'}` :
        `${material} can ${where}. ${on ? material === 'Aluminium' ? 'The coil is on, but aluminium stays in place.' : 'Move the head over the steel to lift it.' : canInBin ? 'Current off. Gravity drops the can into the collection bin.' : 'Switch on above the can to test the lifting head.'}`);
    }
    function reset(value) {
      cancel();
      material = value; on = overBin = canInBin = false;
      draw(0, 0, 0);
      set('body', { fill: material === 'Steel' ? '#E2E8F0' : '#F1F5F9' });
      settle();
    }
    ui.choices(['Steel', 'Aluminium'], material, reset);
    const power = ui.button('', () => { on = !on; settle(); }, primary);
    const travel = ui.button('', () => {
      const carrying = on && material === 'Steel' && canInBin === overBin;
      overBin = !overBin;
      if (carrying) canInBin = overBin;
      settle();
    });
    ui.button('New can', () => reset(material));
    reset(material);
  });

  investigate('y5-mixture-sorter', ({ ui, svg, part, move, label, play, cancel, say }) => {
    const names = ['steel', 'gravel', 'sand'];
    names.forEach(name => svg.append(part(name)));
    let magnetic = false, sieved = false, sandCollected = false;
    let heights = [0, 0, 0];
    function prepare() {
      cancel();
      magnetic = sieved = sandCollected = false;
      heights = [0, 0, 0];
      names.forEach(name => move(name, 0, 0));
      magnet.disabled = sieve.disabled = false;
      collect.disabled = true;
      label('out', 'Steel, gravel and sand are in the tray');
      say('Choose the first tool. Predict which material it will collect.');
    }
    function sort(message) {
      const before = [...heights], after = [magnetic, sieved, sandCollected].map(sorted => sorted ? 71 : 0);
      play(650, t => {
        heights = after.map((target, i) => before[i] + (target - before[i]) * t);
        names.forEach((name, i) => move(name, 0, heights[i]));
      });
      magnet.disabled = magnetic;
      sieve.disabled = sieved;
      collect.disabled = !magnetic || !sieved || sandCollected;
      label('out', sandCollected ? 'All three materials sorted' : magnetic && sieved ? 'Only sand remains in the tray' : magnetic ? 'Gravel and sand remain in the tray' : 'Fine steel and sand remain in the tray');
      say(message);
    }
    const magnet = ui.button('Use magnet', () => { magnetic = true; sort('The magnet collects the fine steel beads. The sand and gravel show no magnetic pull.'); }, primary);
    const sieve = ui.button('Use sieve', () => { sieved = true; sort('The mesh holds the large gravel. Any sand and tiny steel beads still present pass through into the tray.'); });
    const collect = ui.button('Collect remaining sand', () => { sandCollected = true; sort('All three materials are separate. Each tool used a different property. Start again to try the other order.'); });
    ui.button('Mix again', prepare);
    prepare();
  });
})();
