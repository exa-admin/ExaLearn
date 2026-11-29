namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · 3D shapes: plans, volume and surface area of prisms.</summary>
public static class Y08_M8
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M8",
        Title: "3D Shapes: Plans, Volume and Surface Area of Prisms",
        DisplayOrder: 8,
        Lessons:
        [
            new LessonSpec(
                Code: "8.1",
                Title: "Nets, Plans and Elevations of 3D Shapes",
                SpecRef: "National Curriculum KS3 · Geometry: properties of 3D shapes, nets, plans and elevations",
                ConceptSummary: """
                    A prism has the same cross-section all along its length: cuboids, triangular prisms and L-shaped prisms are all prisms. A pyramid rises from its base to a single point, the apex. A cylinder has a circular cross-section but a curved surface. Solids are described by their faces (flat surfaces), edges (where two faces meet) and vertices (corners). A triangular prism has 5 faces, 9 edges and 6 vertices, and for any solid with flat faces Euler's formula F + V − E = 2 holds: 5 + 6 − 9 = 2.

                    A net is a flat shape that folds up to make the solid. A cube has 11 different nets, but not every six squares will do: a 2 by 2 block of squares, or two flaps that fold onto the same face, will not close up. The net of a triangular prism is 2 triangles and 3 rectangles.

                    A plan is the view from directly above, a front elevation is the view from the front and a side elevation is the view from the side. Each is a flat drawing with no perspective, with a line wherever there is an edge, such as a step up or down. The L-shaped prism in the diagram has an L-shaped front elevation, a 3 by 2 rectangle as its plan and a 2 by 2 square as its side elevation.
                    """,
                DiagramSvg: PlansAndElevations,
                DiagramCaption: "The L-shaped prism is built from 8 cubes. Its plan (from above) is a 3 by 2 rectangle, its front elevation is the L-shaped cross-section, and its side elevation from the right is a 2 by 2 square with a line where the height steps down.",
                KeyRuleLabel: "Euler's formula and the three views",
                KeyRuleFormula: "F + V − E = 2   ·   Plan = from above, front elevation = from the front, side elevation = from the side",
                KeyRuleNote: "Euler's formula works for solids whose faces are all flat (polyhedra), not for cylinders, cones or spheres. Draw each view as a flat 2D shape, not in 3D.",
                ExamplePrompt: "An L-shaped prism is made from 8 centimetre cubes. Its front face is an L: 3 cubes along the bottom with 1 more cube on top of the left-hand cube, and the prism is 2 cubes deep. Draw its plan, front elevation and side elevation (from the right), then check Euler's formula.",
                Steps:
                [
                    new("Step 1 · Front elevation", "L shape: 3 squares wide, 2 high on the left, 1 high elsewhere"),
                    new("Step 2 · Plan", "3 × 2 rectangle, with a line 1 square from the left where the height drops"),
                    new("Step 3 · Side elevation (right)", "2 × 2 square, with a line halfway up where the low part meets the tall part"),
                    new("Step 4 · Count", "L cross-section has 6 sides: F = 6 + 2 = 8, V = 12, E = 18"),
                    new("Step 5 · Check Euler", "F + V − E = 8 + 12 − 18 = 2 ✓")
                ],
                CommonPitfall: "Mixing up the views or drawing them in 3D. A plan is only what you see from directly above, so it has no sloping lines or depth. On a solid made of cubes, the front elevation shows the tallest stack in each column, however far back it is. Label each view and check that the plan and front elevation are the same width.",
                Questions:
                [
                    new("What does the plan of a 3D solid show?",
                        ["The view from directly above", "The view from the front", "The view from the side", "The net of the solid laid flat"], 0,
                        "A plan is the bird's-eye view from directly above. The view from the front is the front elevation and the view from the side is the side elevation; a net is the flat shape that folds into the solid, not a view."),
                    new("Which statement about prisms is true?",
                        ["A prism has the same cross-section all along its length", "Every face of a prism is a rectangle", "A prism rises from its base to a single point", "A prism must have a square cross-section"], 0,
                        "Slice a prism anywhere parallel to its end and you get the same shape. A triangular prism has two triangular faces, so not every face is a rectangle, and rising to a point describes a pyramid."),
                    new("Which set of shapes makes the net of a triangular prism?",
                        ["2 triangles and 3 rectangles", "3 triangles and 2 rectangles", "2 triangles and 2 rectangles", "1 square and 4 triangles"], 0,
                        "The two triangular ends are joined by one rectangle for each side of the triangle, so the net is 2 triangles and 3 rectangles. A square and 4 triangles is the net of a square-based pyramid."),
                    new("How many faces, edges and vertices does a square-based pyramid have?",
                        ["5 faces, 8 edges, 5 vertices", "5 faces, 8 edges, 4 vertices", "4 faces, 8 edges, 5 vertices", "5 faces, 5 edges, 8 vertices"], 0,
                        "A square base plus 4 triangles makes 5 faces; 4 base edges plus 4 sloping edges makes 8 edges; 4 base corners plus the apex makes 5 vertices. Forgetting the apex gives 4 vertices. Check: 5 + 5 − 8 = 2."),
                    new("A solid stands on a table. Its plan is a circle and its front elevation is a rectangle. What is the solid?",
                        ["A cylinder", "A cone", "A sphere", "A cuboid"], 0,
                        "An upright cylinder looks like a circle from above and a rectangle from the front. A cone also has a circular plan, but its front elevation is a triangle, and a sphere looks like a circle from every direction."),
                    new("Which arrangement of six squares folds up into a cube?",
                        ["A row of 4 squares, with 1 square above the first and 1 square below the fourth", "A row of 4 squares, with 1 square above the first and 1 square above the fourth", "A row of 5 squares, with 1 square above the middle one", "Two rows of 3 squares, making a 2 by 3 rectangle"], 0,
                        "The row of 4 wraps round to make the four sides, so one flap must fold up to make the top and the other down to make the bottom. Two flaps on the same side both land on the top, a row of 5 overlaps itself, and a 2 by 3 rectangle contains a 2 by 2 block, which never folds into a cube."),
                    new("A solid with flat faces has 7 faces and 10 vertices. Use Euler's formula F + V − E = 2 to find how many edges it has.",
                        ["15", "19", "17", "5"], 0,
                        "7 + 10 − E = 2, so 17 − E = 2 and E = 15 (it is a pentagonal prism). 19 comes from adding the 2 instead of taking it away, and 17 forgets the 2 altogether."),
                    new("A solid is made of 4 cubes: 3 cubes in a row from left to right, with 1 more cube on top of the middle one. What does its front elevation look like?",
                        ["A row of 3 squares with 1 square on top of the middle one", "A row of 3 squares", "A column of 2 squares", "A row of 4 squares"], 0,
                        "From the front you see all three bottom cubes and the extra cube above the middle one. A row of 3 squares is the plan (the view from above), and a column of 2 squares is the side elevation."),
                    new("A prism has a cross-section with 7 sides. How many edges does the prism have?",
                        ["21", "14", "9", "7"], 0,
                        "There are 7 edges round each end and 7 more running along the length, so 7 + 7 + 7 = 21. Answering 14 forgets the edges along the length, and 9 is the number of faces (7 + 2)."),
                    new("Sam says: 'A cylinder has 3 faces, 2 edges and 0 vertices, so it fits Euler's formula F + V − E = 2.' Which reply is correct?",
                        ["Sam is wrong: 3 + 0 − 2 = 1, because Euler's formula only works for solids with flat faces", "Sam is right: 3 + 0 − 2 = 2, so the formula works for cylinders", "Sam is wrong: a cylinder has 2 vertices, one at the centre of each end", "Sam is wrong: a cylinder has only 1 face, because flat ends do not count"], 0,
                        "Sam's counts are right, but 3 + 0 − 2 = 1, not 2. Euler's formula is for polyhedra, whose faces are all flat polygons; a cylinder has a curved surface and curved edges, so it does not apply. The centre of an end is not a vertex.")
                ]),

            new LessonSpec(
                Code: "8.2",
                Title: "Volume of Prisms and Cylinders",
                SpecRef: "National Curriculum KS3 · Geometry: volume of cuboids, prisms and cylinders",
                ConceptSummary: """
                    A prism has the same cross-section all along its length, so it is like a stack of identical slices. A slice 1 cm thick holds as many cubic centimetres as its cross-section has square centimetres, so the volume of any prism is the area of its cross-section multiplied by its length. A cuboid is the simplest case: length × width × height.

                    A triangular prism whose cross-section has base 6 cm and height 4 cm has a cross-section of ½ × 6 × 4 = 12 cm², so if it is 10 cm long its volume is 12 × 10 = 120 cm³. A cylinder is a prism with a circular cross-section of area πr², so V = πr²h. With r = 3 cm and h = 10 cm, V = 9π × 10 = 90π ≈ 282.7 cm³. The formula needs the radius: if you are given the diameter, halve it first.

                    Volume is measured in cubic units. For liquids, 1 litre = 1000 cm³ (a cube with 10 cm edges), so divide by 1000 to change cm³ to litres. The cylinder above holds about 0.28 litres, and a fish tank 50 cm by 30 cm by 40 cm holds 60,000 cm³, which is 60 litres.
                    """,
                DiagramSvg: VolumeOfPrisms,
                DiagramCaption: "Both solids have the same cross-section all the way along. Find the area of the end face, then multiply by the length: 12 × 10 = 120 cm³ for the triangular prism and 9π × 10 = 90π cm³ for the cylinder.",
                KeyRuleLabel: "Volume of a prism",
                KeyRuleFormula: "V = area of cross-section × length   ·   Cylinder: V = πr²h",
                KeyRuleNote: "Works for any solid with the same cross-section all along its length. Use the radius, not the diameter. Volume is in cubic units, and 1 litre = 1000 cm³.",
                ExamplePrompt: "A cylindrical tin has radius 3 cm and height 10 cm. Find its volume, giving your answer in terms of π and correct to 1 decimal place. How many litres does it hold, to 2 decimal places?",
                Steps:
                [
                    new("Step 1 · Cross-section", "Circle: A = πr² = π × 3² = 9π cm²"),
                    new("Step 2 · Multiply by the length", "V = 9π × 10 = 90π cm³"),
                    new("Step 3 · Evaluate", "90π = 282.743… ≈ 282.7 cm³"),
                    new("Step 4 · Change to litres", "282.7 ÷ 1000 = 0.2827… ≈ 0.28 litres")
                ],
                CommonPitfall: "Using the diameter as the radius. If a tin is 6 cm across, r = 3 cm, so the cross-section is π × 3² = 9π cm², not π × 6² = 36π cm², which makes the answer four times too big. Square the radius before multiplying by π and the height, and remember the half when the cross-section is a triangle.",
                Questions:
                [
                    new("Which rule gives the volume of any prism?",
                        ["Area of the cross-section × length", "Perimeter of the cross-section × length", "Area of the cross-section + length", "Area of the cross-section × length ÷ 3"], 0,
                        "Each 1 cm slice holds the area of the cross-section in cubic centimetres, so multiply by the number of slices, the length. Perimeter × length gives the area of the side faces, not the volume; dividing by 3 is the rule for pyramids and cones."),
                    new("A prism has a cross-sectional area of 12 cm² and a length of 8 cm. What is its volume?",
                        ["96 cm³", "96 cm²", "20 cm³", "48 cm³"], 0,
                        "V = 12 × 8 = 96 cm³. Volume is in cubic units, so 96 cm² has the wrong unit; 20 comes from adding instead of multiplying, and 48 halves an area that has already been found."),
                    new("A jug holds 4500 cm³ of water. How many litres is this?",
                        ["4.5 litres", "45 litres", "450 litres", "0.45 litres"], 0,
                        "1 litre = 1000 cm³, so 4500 ÷ 1000 = 4.5 litres. 45 litres comes from dividing by 100, as if converting centimetres to metres."),
                    new("A triangular prism has a cross-section with base 5 cm and perpendicular height 8 cm. The prism is 12 cm long. What is its volume?",
                        ["240 cm³", "480 cm³", "25 cm³", "240 cm²"], 0,
                        "Cross-section = ½ × 5 × 8 = 20 cm², then V = 20 × 12 = 240 cm³. Forgetting the half in the triangle's area gives 480 cm³, and 25 is just 5 + 8 + 12."),
                    new("A cylinder has radius 5 cm and height 4 cm. What is its volume, to 1 decimal place?",
                        ["314.2 cm³", "62.8 cm³", "125.7 cm³", "1256.6 cm³"], 0,
                        "V = π × 5² × 4 = 100π ≈ 314.2 cm³. 62.8 forgets to square the radius (π × 5 × 4), 125.7 is 2πrh (the curved surface area), and 1256.6 uses the diameter, 10 cm, as the radius."),
                    new("A cylinder has diameter 8 cm and height 5 cm. What is its volume in terms of π?",
                        ["80π cm³", "320π cm³", "40π cm³", "20π cm³"], 0,
                        "The radius is half the diameter, 4 cm, so V = π × 4² × 5 = 16π × 5 = 80π cm³. Using 8 as the radius gives 64π × 5 = 320π cm³, four times too big, and 20π forgets to square the 4."),
                    new("A fish tank is a cuboid 60 cm long, 30 cm wide and 40 cm high. How many litres of water does it hold when full?",
                        ["72 litres", "720 litres", "7.2 litres", "7200 litres"], 0,
                        "V = 60 × 30 × 40 = 72,000 cm³, and 72,000 ÷ 1000 = 72 litres. 720 litres comes from dividing by 100 instead of 1000."),
                    new("A cylinder has a volume of 480π cm³ and a radius of 4 cm. How tall is it?",
                        ["30 cm", "120 cm", "60 cm", "7.5 cm"], 0,
                        "480π = π × 4² × h = 16πh, so h = 480 ÷ 16 = 30 cm. 120 cm divides by the radius instead of the radius squared, and 7.5 cm uses 8 as the radius (480 ÷ 64)."),
                    new("A drinks can is a cylinder with diameter 6.6 cm and height 11.5 cm. What is its volume, to the nearest cm³?",
                        ["393 cm³", "1574 cm³", "119 cm³", "238 cm³"], 0,
                        "r = 6.6 ÷ 2 = 3.3 cm, so V = π × 3.3² × 11.5 = π × 10.89 × 11.5 ≈ 393 cm³. Using 6.6 as the radius gives 1574 cm³, and forgetting to square the radius gives 119 cm³."),
                    new("A water trough is a prism 200 cm long. Its cross-section is a triangle with base 50 cm and perpendicular height 30 cm. How many litres does it hold when full?",
                        ["150 litres", "300 litres", "1500 litres", "15 litres"], 0,
                        "Cross-section = ½ × 50 × 30 = 750 cm², so V = 750 × 200 = 150,000 cm³ = 150 litres. Forgetting the half gives 300 litres, and 1500 litres comes from dividing by 100 instead of 1000.")
                ]),

            new LessonSpec(
                Code: "8.3",
                Title: "Surface Area of Prisms and Cylinders",
                SpecRef: "National Curriculum KS3 · Geometry: surface area of cuboids, prisms and cylinders",
                ConceptSummary: """
                    Surface area is the total area of all the faces of a solid: the card, paint or wrapping needed to cover the outside. It is measured in square units such as cm² or m², whereas volume, in cm³, measures the space inside. Sketching the net organises the working, because every face appears exactly once.

                    A cuboid has three pairs of identical faces. A 5 × 3 × 2 cm cuboid has faces of 15, 10 and 6 cm², so its surface area is 2(15 + 10 + 6) = 62 cm². Any prism has two identical ends plus one rectangle for each side of the cross-section. A prism 10 cm long with a 3-4-5 right-angled triangle as its cross-section has ends 2 × ½ × 3 × 4 = 12 cm² and rectangles (3 + 4 + 5) × 10 = 120 cm², a total of 132 cm². Given only the two shorter sides, use Pythagoras' theorem to find the third.

                    A cylinder's net is two circles and a rectangle. The curved surface unrolls, like a tin label, into a rectangle of height h and width equal to the circumference, 2πr. For r = 3 cm and h = 10 cm the total is 18π + 60π = 78π ≈ 245.0 cm².
                    """,
                DiagramSvg: CylinderNet,
                DiagramCaption: "Unrolled, the curved surface of the tin is a rectangle 10 cm tall and 2πr = 6π cm wide, the circumference of the end. Add the two circles, 18π, to the rectangle, 60π, to get 78π ≈ 245.0 cm².",
                KeyRuleLabel: "Surface area of prisms and cylinders",
                KeyRuleFormula: "Prism: SA = 2 × cross-section + perimeter of cross-section × length   ·   Cylinder: SA = 2πr² + 2πrh",
                KeyRuleNote: "Surface area is in square units (cm², m²); volume is in cubic units (cm³, m³). For an open box or a tank with no lid, leave out the missing face.",
                ExamplePrompt: "A tin of soup is a closed cylinder with radius 3 cm and height 10 cm. Find its total surface area, giving your answer in terms of π and correct to 1 decimal place.",
                Steps:
                [
                    new("Step 1 · Draw the net", "2 circles + 1 rectangle (the curved surface)"),
                    new("Step 2 · The two circles", "2 × πr² = 2 × π × 3² = 18π cm²"),
                    new("Step 3 · Width of the rectangle", "2πr = 2 × π × 3 = 6π cm"),
                    new("Step 4 · Area of the rectangle", "6π × 10 = 60π cm²"),
                    new("Step 5 · Add the faces", "18π + 60π = 78π ≈ 245.0 cm²")
                ],
                CommonPitfall: "Missing faces, or using the wrong width for the curved surface. Sketch the net and tick off each face as you find it: a cuboid has three pairs. The rectangle that wraps round a cylinder is as wide as the circumference, 2πr, not the radius or diameter. Do not mix up the formulas: πr²h is the volume in cm³, while surface area is in cm².",
                Questions:
                [
                    new("What does the surface area of a solid measure?",
                        ["The total area of all its faces", "The amount of space inside it", "The total length of all its edges", "The area of its base only"], 0,
                        "Surface area adds up the areas of every face, like the card needed to make the solid from its net. The space inside is the volume, which is measured in cubic units."),
                    new("Kai is making a closed box measured in centimetres. He works out how much card he needs and how much the box will hold. Which units should he use?",
                        ["Card in cm², space inside in cm³", "Card in cm³, space inside in cm²", "Card and space inside both in cm²", "Card and space inside both in cm³"], 0,
                        "Card covers a surface, so it is an area in square centimetres. What the box holds is a volume in cubic centimetres. Swapping them is a common slip: area multiplies 2 lengths, volume multiplies 3."),
                    new("The curved surface of a cylinder is unrolled into a rectangle whose height is the height of the cylinder. What is the width of the rectangle?",
                        ["The circumference of the end, 2πr", "The radius of the end, r", "The diameter of the end, 2r", "The area of the end, πr²"], 0,
                        "The rectangle wraps exactly once round the circular end, so its width equals the circumference, 2πr. The radius or diameter would make it far too narrow, and πr² is an area, not a length."),
                    new("A cube has edges of 4 cm. What is its total surface area?",
                        ["96 cm²", "64 cm²", "16 cm²", "48 cm²"], 0,
                        "Each face is 4 × 4 = 16 cm² and a cube has 6 faces, so 6 × 16 = 96 cm². 64 is the volume (4 × 4 × 4), 16 is only one face, and 48 counts only 3 faces."),
                    new("Find the surface area of a cuboid measuring 6 cm by 4 cm by 2 cm.",
                        ["88 cm²", "44 cm²", "48 cm²", "64 cm²"], 0,
                        "The three different faces are 6 × 4 = 24, 6 × 2 = 12 and 4 × 2 = 8 cm², and each appears twice: 2(24 + 12 + 8) = 88 cm². 44 forgets the opposite faces, 48 is the volume, and 64 leaves out the two 6 × 2 faces."),
                    new("A tin has radius 4 cm and height 7 cm. A paper label covers the curved surface exactly, with no overlap. What is the area of the label, to 1 decimal place?",
                        ["175.9 cm²", "88.0 cm²", "351.9 cm²", "50.3 cm²"], 0,
                        "The label is a rectangle 2πr = 8π cm wide and 7 cm tall, so its area is 8π × 7 = 56π ≈ 175.9 cm². 88.0 uses πr instead of 2πr for the width, 351.9 is π × 4² × 7 (the volume), and 50.3 is the area of one end."),
                    new("A closed cylinder has radius 5 cm and height 8 cm. What is its total surface area in terms of π?",
                        ["130π cm²", "105π cm²", "100π cm²", "200π cm²"], 0,
                        "Two circles: 2 × π × 5² = 50π. Curved surface: 2π × 5 × 8 = 80π. Total 50π + 80π = 130π cm². 105π counts only one circle, 100π uses the circumference 2πr = 10π instead of the area πr² for each circle, and 200π is the volume."),
                    new("A shed is a cuboid 3 m long, 2 m wide and 2.5 m high. Raj paints the four outside walls and the flat roof, but not the floor. Ignoring the door, what area does he paint?",
                        ["31 m²", "37 m²", "15 m²", "25 m²"], 0,
                        "Walls: 2 × (3 × 2.5) + 2 × (2 × 2.5) = 15 + 10 = 25 m². Roof: 3 × 2 = 6 m². Total 25 + 6 = 31 m². 37 m² wrongly includes the floor, 25 m² forgets the roof, and 15 is the shed's volume in m³."),
                    new("A prism is 15 cm long. Its cross-section is a right-angled triangle whose two shorter sides are 6 cm and 8 cm. Find its total surface area.",
                        ["408 cm²", "258 cm²", "456 cm²", "360 cm²"], 0,
                        "By Pythagoras the third side is √(36 + 64) = 10 cm. Ends: 2 × ½ × 6 × 8 = 48 cm². Rectangles: (6 + 8 + 10) × 15 = 360 cm². Total 408 cm². 258 misses the 10 cm face, 456 forgets to halve the triangles, and 360 leaves out the ends."),
                    new("A cube has a volume of 125 cm³. What is its surface area?",
                        ["150 cm²", "750 cm²", "25 cm²", "100 cm²"], 0,
                        "5 × 5 × 5 = 125, so each edge is 5 cm and each face is 25 cm². The surface area is 6 × 25 = 150 cm². 750 multiplies the volume by 6, 25 is only one face, and 100 counts only 4 faces.")
                ]),
        ]);

    private const string PlansAndElevations = """
        <svg viewBox="0 0 400 250" class="diagram-svg" role="img" aria-label="An L-shaped prism made of 8 cubes, 3 cubes wide, 2 cubes high on the left and 2 cubes deep, drawn in 3D, with its plan (a 3 by 2 rectangle with a line one square from the left), its front elevation (an L shape) and its side elevation from the right (a 2 by 2 square with a line halfway up)">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">L-shaped prism: plan, front and side elevations</text>
          <polygon points="30,200 114,200 114,172 58,172 58,144 30,144" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <polygon points="30,144 58,144 86,116 58,116" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <polygon points="58,172 114,172 142,144 86,144" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <polygon points="58,172 58,144 86,116 86,144" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
          <polygon points="114,200 142,172 142,144 114,172" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
          <g stroke-width="1">
            <line x1="58" y1="200" x2="58" y2="172" stroke="#2563EB"/>
            <line x1="86" y1="200" x2="86" y2="172" stroke="#2563EB"/>
            <line x1="30" y1="172" x2="58" y2="172" stroke="#2563EB"/>
            <line x1="86" y1="172" x2="114" y2="144" stroke="#0D9488"/>
            <line x1="72" y1="158" x2="128" y2="158" stroke="#0D9488"/>
            <line x1="44" y1="130" x2="72" y2="130" stroke="#0D9488"/>
            <line x1="128" y1="186" x2="128" y2="158" stroke="#D97706"/>
            <line x1="72" y1="158" x2="72" y2="130" stroke="#D97706"/>
          </g>
          <text x="72" y="216" text-anchor="middle" fill="#64748B" font-size="10.5">3 cm</text>
          <text x="26" y="176" text-anchor="end" fill="#64748B" font-size="10.5">2 cm</text>
          <text x="136" y="200" fill="#64748B" font-size="10.5">2 cm</text>
          <text x="86" y="240" text-anchor="middle" fill="#64748B" font-size="10.5">Made from 8 centimetre cubes</text>
          <rect x="170" y="34" width="222" height="206" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="223" y="52" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">Plan (from above)</text>
          <rect x="190" y="60" width="66" height="44" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <line x1="212" y1="60" x2="212" y2="104" stroke="#0D9488" stroke-width="1.5"/>
          <line x1="190" y1="106" x2="190" y2="148" stroke="#CBD5E1" stroke-dasharray="4 3"/>
          <line x1="256" y1="106" x2="256" y2="148" stroke="#CBD5E1" stroke-dasharray="4 3"/>
          <polygon points="190,194 256,194 256,172 212,172 212,150 190,150" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="223" y="210" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">Front elevation</text>
          <rect x="308" y="150" width="44" height="44" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
          <line x1="308" y1="172" x2="352" y2="172" stroke="#D97706" stroke-width="1.5"/>
          <text x="330" y="210" text-anchor="middle" fill="#0F172A" font-size="10.5" font-weight="700">Side elevation (right)</text>
          <text x="281" y="230" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">4 squares × 2 deep = 8 cubes ✓</text>
        </svg>
        """;

    private const string VolumeOfPrisms = """
        <svg viewBox="0 0 400 268" class="diagram-svg" role="img" aria-label="Left: a triangular prism with a right-angled triangle cross-section of base 6 cm and height 4 cm and length 10 cm; area one half times 6 times 4 equals 12 square centimetres, volume 12 times 10 equals 120 cubic centimetres. Right: a cylinder with radius 3 cm and height 10 cm; volume pi times 3 squared times 10 equals 90 pi, about 282.7 cubic centimetres or 0.28 litres">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Volume = area of cross-section × length</text>
          <line x1="200" y1="32" x2="200" y2="256" stroke="#CBD5E1"/>
          <text x="100" y="42" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">Triangular prism</text>
          <text x="300" y="42" text-anchor="middle" fill="#0F766E" font-size="11" font-weight="700">Cylinder</text>
          <polygon points="114,180 174,140 90,84 30,124" fill="#EDE9FE" stroke="#7C3AED" stroke-width="2"/>
          <g stroke="#64748B" stroke-width="1.2" stroke-dasharray="4 3">
            <line x1="30" y1="180" x2="90" y2="140"/>
            <line x1="90" y1="140" x2="174" y2="140"/>
            <line x1="90" y1="140" x2="90" y2="84"/>
          </g>
          <polygon points="30,180 114,180 30,124" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <path d="M 30 170 H 40 V 180" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <text x="72" y="196" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">6 cm</text>
          <text x="24" y="156" text-anchor="end" fill="#1D4ED8" font-size="11" font-weight="700">4 cm</text>
          <text x="150" y="172" fill="#6D28D9" font-size="11" font-weight="700">10 cm</text>
          <text x="100" y="222" text-anchor="middle" fill="#0F172A" font-size="11">Area = ½ × 6 × 4 = 12 cm²</text>
          <text x="100" y="242" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">V = 12 × 10 = 120 cm³</text>
          <path d="M 260 72 V 172 A 30 10 0 0 0 320 172 V 72 Z" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <path d="M 260 172 A 30 10 0 0 1 320 172" fill="none" stroke="#64748B" stroke-width="1.2" stroke-dasharray="4 3"/>
          <ellipse cx="290" cy="72" rx="30" ry="10" fill="#FFFFFF" stroke="#0D9488" stroke-width="2"/>
          <line x1="290" y1="72" x2="320" y2="72" stroke="#B45309" stroke-width="1.5"/>
          <circle cx="290" cy="72" r="2" fill="#0F172A"/>
          <text x="290" y="56" text-anchor="middle" fill="#B45309" font-size="10.5" font-weight="700">r = 3 cm</text>
          <line x1="332" y1="72" x2="332" y2="172" stroke="#64748B" stroke-width="1.2"/>
          <line x1="328" y1="72" x2="336" y2="72" stroke="#64748B" stroke-width="1.2"/>
          <line x1="328" y1="172" x2="336" y2="172" stroke="#64748B" stroke-width="1.2"/>
          <text x="340" y="126" fill="#0F766E" font-size="10.5" font-weight="700">h = 10 cm</text>
          <text x="300" y="222" text-anchor="middle" fill="#0F172A" font-size="11">V = π × 3² × 10</text>
          <text x="300" y="242" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">= 90π ≈ 282.7 cm³</text>
          <text x="300" y="260" text-anchor="middle" fill="#64748B" font-size="10.5">÷ 1000 ≈ 0.28 litres</text>
        </svg>
        """;

    private const string CylinderNet = """
        <svg viewBox="0 0 400 240" class="diagram-svg" role="img" aria-label="The net of a closed cylinder with radius 3 cm and height 10 cm: two circles of area 9 pi each, touching a rectangle 10 cm tall and 2 pi r, which is 6 pi or about 18.8 cm, wide. The working shows 2 circles 18 pi plus rectangle 60 pi gives 78 pi, about 245.0 square centimetres">
          <text x="200" y="18" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Net of the tin: 2 circles and a rectangle</text>
          <circle cx="125" cy="52" r="27" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <line x1="125" y1="52" x2="152" y2="52" stroke="#B45309" stroke-width="1.5"/>
          <circle cx="125" cy="52" r="2" fill="#0F172A"/>
          <text x="158" y="50" fill="#B45309" font-size="10.5" font-weight="700">r = 3 cm</text>
          <rect x="40" y="79" width="170" height="90" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <text x="125" y="104" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">curved surface (the label)</text>
          <line x1="46" y1="128" x2="204" y2="128" stroke="#1D4ED8" stroke-width="1.5"/>
          <polygon points="46,128 54,124 54,132" fill="#1D4ED8"/>
          <polygon points="204,128 196,124 196,132" fill="#1D4ED8"/>
          <text x="125" y="150" text-anchor="middle" fill="#0F172A" font-size="11">width 2πr = 6π ≈ 18.8 cm</text>
          <text x="34" y="128" text-anchor="end" fill="#1D4ED8" font-size="11" font-weight="700">10 cm</text>
          <circle cx="125" cy="196" r="27" fill="#CCFBF1" stroke="#0D9488" stroke-width="2"/>
          <text x="125" y="200" text-anchor="middle" fill="#0F766E" font-size="10.5" font-weight="700">9π cm²</text>
          <rect x="232" y="60" width="160" height="140" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <text x="312" y="84" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Add the areas</text>
          <text x="312" y="108" text-anchor="middle" fill="#0F766E" font-size="11">2 circles: 2 × 9π = 18π</text>
          <text x="312" y="130" text-anchor="middle" fill="#1D4ED8" font-size="11">Rectangle: 6π × 10 = 60π</text>
          <text x="312" y="154" text-anchor="middle" fill="#0F172A" font-size="11.5" font-weight="700">Total = 78π cm²</text>
          <text x="312" y="182" text-anchor="middle" fill="#047857" font-size="12" font-weight="700">≈ 245.0 cm²</text>
        </svg>
        """;
}
