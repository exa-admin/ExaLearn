(() => {
  const { investigate } = window.ExaLearnModels;
  const primary = { primary: true };

  investigate('y3-measuring-jug', ({ ui, set, label, play, say }) => {
    let amount = 300, drawn = amount;
    function pour(change) {
      amount += change;
      const from = drawn;
      play(380, t => {
        drawn = from + (amount - from) * t;
        set('water', { y: 164 - drawn * .24, height: drawn * .24 });
      });
      label('out', `${amount} ml of water`);
      add.disabled = amount === 500;
      remove.disabled = amount === 0;
      say(`The surface reads ${amount} ml. ${500 - amount} ml of space remains in the 500 ml jug.`);
    }
    const add = ui.button('Pour in 50 ml', () => pour(50), primary);
    const remove = ui.button('Pour out 50 ml', () => pour(-50));
    pour(0);
  });

  investigate('y3-parcel-scale', ({ ui, set, label, say }) => {
    let parcel = true, zeroed = false, mass = 250;
    function draw() {
      const reading = (parcel ? mass : 0) + (zeroed ? 0 : 100);
      for (const name of ['parcel', 'tag']) set(name, { visibility: parcel ? 'visible' : 'hidden' });
      label('reading', `${reading} g`);
      label('out', zeroed ? 'Empty tray zeroed' : 'Scale includes the tray');
      swap.textContent = parcel ? 'Remove parcel' : 'Add parcel';
      zero.disabled = parcel && !zeroed;
      zero.textContent = zeroed ? 'Clear zero setting' : 'Zero empty tray';
      say(`The display reads ${reading} g. ${zeroed ? 'The 100 g tray has been subtracted.' : 'This includes the 100 g tray.'} ${parcel ? 'Remove the parcel to weigh the tray alone.' : 'Compare the empty reading before and after zeroing.'}`);
    }
    ui.slider('Parcel mass (g)', 50, 500, mass, 50, value => { mass = value; draw(); });
    const swap = ui.button('', () => { parcel = !parcel; draw(); }, primary);
    const zero = ui.button('', () => { zeroed = !zeroed; draw(); });
    draw();
  });

  function drawTiles(ui, group, cols, rows, size) {
    const x = 200 - cols * size / 2, y = 92 - rows * size / 2;
    const squares = [];
    for (let row = 0; row < rows; row++) {
      for (let col = 0; col < cols; col++) {
        squares.push(ui.s('rect', { x: x + col * size, y: y + row * size, width: size, height: size, fill: ui.colors.tealSoft, stroke: ui.colors.teal, 'stroke-width': 1.5 }));
      }
    }
    group.replaceChildren(...squares);
    return { x, y, width: cols * size, height: rows * size };
  }

  investigate('y4-garden-area', ({ ui, part, label, say }) => {
    let rows = 3, cols = 4;
    function draw() {
      drawTiles(ui, part('tiles'), cols, rows, 24);
      label('out', `${rows} × ${cols} = ${rows * cols} m²`);
      say(`${rows} rows of ${cols} squares cover ${rows * cols} square metres. Each extra row would add ${cols} m².`);
    }
    ui.slider('Rows', 1, 5, rows, 1, n => { rows = n; draw(); });
    ui.slider('Tiles in each row', 1, 8, cols, 1, n => { cols = n; draw(); });
    draw();
  });

  investigate('y4-garden-fence', ({ ui, part, set, label, say }) => {
    function draw(rows) {
      const cols = 6 - rows;
      set('fence', drawTiles(ui, part('tiles'), cols, rows, 28));
      label('out', `${cols} + ${rows} + ${cols} + ${rows} = 12 m`);
      label('area', `${cols * rows} planting squares`);
      say(`The ${cols} m by ${rows} m garden uses all 12 m of fence and encloses ${cols * rows} m². Which arrangement fits the most turf?`);
    }
    const plans = [{ value: '1', label: '5 m × 1 m' }, { value: '2', label: '4 m × 2 m' }, { value: '3', label: '3 m × 3 m' }];
    ui.choices(plans, '2', n => draw(Number(n)));
    draw(2);
  });

  investigate('y5-translate-shape', ({ ui, move, label, say }) => {
    let right = 3, up = 1;
    function draw() {
      move('image', (right - 3) * 24, (1 - up) * 24);
      label('out', `Right-angled corner: (1, 1) → (${1 + right}, ${1 + up})`);
      say(`Every corner moves ${right} right and ${up} up. The right angle lands at (${1 + right}, ${1 + up}); the other corners land at (${3 + right}, ${1 + up}) and (${1 + right}, ${2 + up}).`);
    }
    ui.slider('Squares right', 0, 5, right, 1, n => { right = n; draw(); });
    ui.slider('Squares up', 0, 3, up, 1, n => { up = n; draw(); });
    draw();
  });

  investigate('y5-reflect-shape', ({ ui, move, label, say }) => {
    function draw(x) {
      move('original', (x - 1) * 24, 0);
      move('image', (1 - x) * 24, 0);
      const imageX = 8 - x, gap = 4 - x;
      label('out', `(${x}, 1) → (${imageX}, 1) across x = 4`);
      say(`The right angle at (${x}, 1) reflects to (${imageX}, 1). Both points are ${gap} ${gap === 1 ? 'square' : 'squares'} from the mirror. Their height stays the same.`);
    }
    ui.slider('Horizontal position of right angle', 0, 4, 1, 1, draw);
    draw(1);
  });
})();
