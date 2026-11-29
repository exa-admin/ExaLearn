namespace ExaLearn.Web.Data.Curriculum.Courses;

/// <summary>Year 8 Maths · Constructions, loci and bearings.</summary>
public static class Y08_M9
{
    public static TopicSpec Topic => new(
        SubjectCode: "MATHS",
        YearGroup: 8,
        Code: "Y8-M9",
        Title: "Constructions, Loci & Bearings",
        DisplayOrder: 9,
        Lessons:
        [
            new LessonSpec(
                Code: "9.1",
                Title: "Constructing Triangles Accurately",
                SpecRef: "National Curriculum KS3 · Geometry and measures: constructing triangles",
                ConceptSummary: """
                    To construct a triangle means to draw it accurately with a ruler, a protractor and a pair of compasses, aiming for every length within 1 mm and every angle within 1° of its target. Three sets of facts are enough: three sides (SSS), two sides and the angle between them (SAS), or two angles and the side between them (ASA).

                    For SSS with sides 7 cm, 5 cm and 6 cm, draw the 7 cm side AB first. Set the compasses to 5 cm and draw an arc from A, then set them to 6 cm and draw an arc from B. Every point on the first arc is 5 cm from A and every point on the second is 6 cm from B, so the point where they cross is C. Leave the arcs showing: they prove the triangle was constructed, not guessed.

                    Not every three lengths work. With 3 cm, 4 cm and 9 cm the arcs never meet, because 3 + 4 = 7 is less than 9. SSS, SAS and ASA each fix exactly one triangle, so two triangles built from the same facts are congruent. Three angles alone do not: they fix the shape but not the size.
                    """,
                DiagramSvg: SssConstruction,
                DiagramCaption: "Each amber arc is every point at one distance from a corner: 5 cm from A and 6 cm from B. Where the arcs cross is C, so AC = 5 cm and BC = 6 cm.",
                KeyRuleLabel: "Facts that fix one triangle",
                KeyRuleFormula: "SSS, SAS or ASA  ·  shorter side + shorter side > longest side",
                KeyRuleNote: "In SAS the angle must be between the two given sides; in ASA the side must be between the two angles. Aim for lengths within 1 mm and angles within 1°, and leave the construction arcs visible.",
                ExamplePrompt: "Construct triangle ABC with AB = 7 cm, AC = 5 cm and BC = 6 cm. Leave your construction arcs visible.",
                Steps:
                [
                    new("Step 1 · Check it is possible", "5 + 6 = 11 > 7, so a triangle exists"),
                    new("Step 2 · Draw the base", "Rule AB = 7 cm; label A and B"),
                    new("Step 3 · Arc from A", "Compasses 5 cm, point on A, arc above AB"),
                    new("Step 4 · Arc from B", "Compasses 6 cm, point on B, cross arc 1"),
                    new("Step 5 · Finish", "Label the crossing C; join AC and BC"),
                    new("Step 6 · Check", "Measure AC = 5 cm, BC = 6 cm (±1 mm)")
                ],
                CommonPitfall: "Rubbing out the construction arcs, or measuring the compass gap from the end of the ruler instead of from 0. The arcs are the evidence that the triangle was constructed, so leave them. A gap measured from the ruler's edge makes every side a few millimetres too long: put the compass point on the 0 mark and the pencil on the length you need.",
                Questions:
                [
                    new("When you construct a triangle using SAS, what information are you given?",
                        ["Two sides and the angle between them", "Two sides and any one of the angles", "Two angles and the side between them", "Three sides and one angle"], 0,
                        "SAS means side, angle, side: the angle must be the one between the two given sides, at the corner where they meet. Two angles and the side between them is ASA, a different case."),
                    new("In an SSS construction, why is the third corner found where two compass arcs cross?",
                        ["It is the only point the right distance from both ends of the base", "It is the only point that makes every angle in the triangle 60°", "It is the only point where the right angle of the triangle can go", "It is the only point directly above the middle of the base"], 0,
                        "An arc of radius 5 cm from A holds every point 5 cm from A, and the arc from B does the same for its length, so only the crossing point is correct for both. Arcs set lengths, not angles: only an equilateral triangle has every angle 60°, and C sits above the middle of AB only when AC = BC."),
                    new("Lena must draw a side of 6.5 cm and an angle of 48°, accurate to within 1 mm and 1°. Which of her drawings is acceptable?",
                        ["Side 6.4 cm and angle 47°", "Side 6.3 cm and angle 48°", "Side 6.5 cm and angle 46°", "Side 6.7 cm and angle 49°"], 0,
                        "6.4 cm is 1 mm short and 47° is 1° out, so both are within the allowed error. 6.3 cm and 6.7 cm are 2 mm out and 46° is 2° out, so each of the others fails on one measurement."),
                    new("Which set of side lengths cannot form a triangle?",
                        ["2 cm, 5 cm, 8 cm", "3 cm, 4 cm, 5 cm", "5 cm, 5 cm, 9 cm", "6 cm, 7 cm, 12 cm"], 0,
                        "The two shorter sides must add to more than the longest: 2 + 5 = 7, which is less than 8, so the arcs never meet. The others pass (3 + 4 = 7 > 5, 5 + 5 = 10 > 9, 6 + 7 = 13 > 12), even though the last two make long, thin triangles."),
                    new("To construct triangle PQR with PQ = 6 cm, angle P = 40° and PR = 5 cm, you draw PQ first. What do you do next?",
                        ["Measure 40° at P, then mark R 5 cm from P along that line", "Measure 40° at Q, then mark R 5 cm from Q along that line", "Draw an arc of radius 5 cm from Q to find R", "Measure 40° at P, then mark R where a 5 cm arc from Q meets it"], 0,
                        "This is SAS: the 40° angle sits at P, between PQ and PR, so the 5 cm side PR also starts at P. Putting the angle or the 5 cm length at Q builds a different triangle."),
                    new("You construct triangle ABC with AB = 8 cm, angle A = 50° and angle B = 60°, so C is where the two angle lines cross. To check your drawing, what should angle C measure?",
                        ["70°", "110°", "130°", "90°"], 0,
                        "Angles in a triangle add to 180°, so C = 180° − 50° − 60° = 70°. 110° is 50° + 60°, the two given angles added rather than taken away from 180°."),
                    new("Which set of facts does NOT fix one unique triangle?",
                        ["Angles of 50°, 60° and 70°", "Sides of 4 cm, 6 cm and 8 cm", "Sides of 5 cm and 6 cm with 40° between them", "A 6 cm side with angles of 50° and 60° at its ends"], 0,
                        "Three angles fix the shape but not the size: a triangle with those angles could have a base of 2 cm or 20 cm, so the triangles are similar, not congruent. The other three are SSS, SAS and ASA, which each give exactly one triangle."),
                    new("Two sides of a triangle are 4 cm and 9 cm. The third side is a whole number of centimetres. What is the shortest it could be?",
                        ["6 cm", "5 cm", "13 cm", "4 cm"], 0,
                        "The two shorter sides must add to more than 9 cm, so the third side must be more than 9 − 4 = 5 cm, and the smallest whole number is 6 cm. A 5 cm side fails because 4 + 5 = 9 exactly, which squashes the triangle flat."),
                    new("Tom constructs a triangle by SAS and needs an angle of 70° at A. When he checks his finished drawing, the angle at A measures 110°. What most likely went wrong?",
                        ["He read the wrong scale on his protractor", "His compasses slipped while he drew an arc", "His base line was drawn 1 mm too long", "He drew the angle at B instead of at A"], 0,
                        "70° + 110° = 180°, the classic sign of reading the inner scale instead of the outer one, or the reverse. Before marking an angle, decide whether it should look acute or obtuse: 70° is acute."),
                    new("Alex and Bea are each told: AB = 6 cm, angle A = 40° and BC = 4.5 cm. Both construct the triangle carefully, but they draw different shapes. Why?",
                        ["The 4.5 cm arc from B can cross the 40° line in two places", "One of them made a mistake, because SAS always gives one triangle", "No triangle exists, because 4.5 cm is shorter than 6 cm", "Two angles are needed, so the triangle can be any size"], 0,
                        "Angle A is not between AB and BC, so this is not SAS. The shortest distance from B to the 40° line is about 3.9 cm, and 4.5 cm lies between 3.9 cm and 6 cm, so the arc from B crosses that line in two places and two different triangles fit.")
                ]),
            new LessonSpec(
                Code: "9.2",
                Title: "Perpendicular Bisectors, Angle Bisectors and Perpendiculars from a Point",
                SpecRef: "National Curriculum KS3 · Geometry and measures: standard ruler and compass constructions",
                ConceptSummary: """
                    Three standard constructions need only a ruler (used as a straight edge) and compasses. The perpendicular bisector of a line AB cuts it in half at right angles. Open the compasses to more than half of AB, draw arcs above and below the line from A, then, without changing the width, from B. Join the two crossing points. For an 8 cm line, this line meets AB at 90°, 4 cm from each end.

                    To bisect an angle, draw an arc from the vertex that cuts both arms, then draw equal arcs from those two points so that they cross, and join the vertex to the crossing. For the perpendicular from a point P to a line, draw an arc from P that cuts the line twice, then draw equal arcs from those two points on the far side and join P to where they cross. That line is the shortest distance from P to the line. If P is on the line, draw equal arcs either side of P first, then bisect that gap.

                    Each one works because compass arcs mark points at equal distances. The four equal lengths in the perpendicular bisector make a rhombus, and the other two constructions make a kite. Their diagonals cross at right angles, and the kite's line of symmetry splits the angle exactly in half.
                    """,
                DiagramSvg: PerpendicularBisector,
                DiagramCaption: "Equal 5 cm arcs from A and B cross at P and Q. Joining P and Q cuts AB at 90° at its midpoint, 4 cm from each end, because APBQ is a rhombus.",
                KeyRuleLabel: "Ruler-and-compass constructions",
                KeyRuleFormula: "Equal arcs from A and B → perpendicular bisector  ·  equal arcs from the two arms → angle bisector  ·  arc from P, then bisect the gap → perpendicular from P",
                KeyRuleNote: "Keep the compass width fixed for each pair of arcs. For a perpendicular bisector, open the compasses to more than half the length of the line, or the arcs will not cross.",
                ExamplePrompt: "Using a ruler and compasses only, construct the perpendicular bisector of a line AB that is 8 cm long. Show all your construction arcs.",
                Steps:
                [
                    new("Step 1 · Draw the line", "Rule AB = 8 cm"),
                    new("Step 2 · Set the compasses", "More than half of AB: say 5 cm"),
                    new("Step 3 · Arcs from A", "One arc above AB, one arc below"),
                    new("Step 4 · Arcs from B", "Same 5 cm width; arcs cross at P and Q"),
                    new("Step 5 · Join", "Rule PQ: the perpendicular bisector"),
                    new("Step 6 · Check", "AM = MB = 4 cm and angle AMP = 90°")
                ],
                CommonPitfall: "Changing the compass width between the arcs from A and the arcs from B. The crossing points are then not the same distance from A and B, so the line misses the midpoint even though it still looks neat and still meets AB at 90°. Draw both pairs of arcs at one setting, and open the compasses to more than half the line so that the arcs actually cross.",
                Questions:
                [
                    new("What does the perpendicular bisector of a line segment AB do?",
                        ["Crosses AB at its midpoint, at 90°", "Crosses AB at 90°, at any point along it", "Crosses AB at its midpoint, at 45°", "Splits the angle at A into two equal parts"], 0,
                        "Perpendicular means at 90° and bisector means cutting in half, so the line crosses AB at right angles exactly at its midpoint. A line at 90° somewhere else is perpendicular but not a bisector."),
                    new("Which statement is true for every point on the perpendicular bisector of AB?",
                        ["It is the same distance from A as from B", "It is the same distance from the two arms of the angle at A", "It lies on the line AB itself", "It is exactly half the length of AB away from A"], 0,
                        "The perpendicular bisector is the set of points equidistant from A and B, which is why equal arcs from A and B find it. Being equally far from two arms describes an angle bisector, and only the midpoint is half of AB away from A."),
                    new("Point X lies on the bisector of angle PQR. Which statement must be true?",
                        ["X is the same distance from line QP as from line QR", "X is the same distance from point P as from point R", "X is the same distance from Q as from P", "X lies on a circle centred on Q"], 0,
                        "Every point on an angle bisector is equidistant from the two arms, measured at right angles to them. Being equally far from the points P and R would put X on the perpendicular bisector of PR, which is a different line unless QP = QR."),
                    new("You want to construct the perpendicular bisector of a 10 cm line. Which compass width will work?",
                        ["6 cm", "5 cm", "4 cm", "2.5 cm"], 0,
                        "The width must be more than half the line, 5 cm, so that the arcs from each end overlap and cross twice. At exactly 5 cm the arcs only touch at the midpoint, and 4 cm or 2.5 cm arcs never meet."),
                    new("You bisect an angle of 76° with a ruler and compasses. When you check with a protractor, what should each of the two new angles measure?",
                        ["38°", "152°", "104°", "52°"], 0,
                        "Bisecting means cutting into two equal parts: 76° ÷ 2 = 38°. 152° comes from doubling instead of halving, and 104° is 180° − 76°, the angle on the other side of an arm."),
                    new("To construct the perpendicular from a point P to a line L, what do you draw first with the compasses?",
                        ["An arc centred on P that cuts L at two points", "An arc centred on the midpoint of L", "An arc centred on P that just touches L once", "Arcs of equal width from each end of L"], 0,
                        "The arc from P marks two points on L that are the same distance from P, and you then bisect the gap between them. An arc that just touches L would need you to know the answer already, and the ends of L have nothing to do with where P is."),
                    new("In the perpendicular bisector construction, the compass width stays the same throughout. What shape do A, B and the two crossing points make?",
                        ["A rhombus", "A kite with two different side lengths", "A rectangle with two different side lengths", "An arrowhead"], 0,
                        "All four sides equal the compass width, so the shape is a rhombus. Its diagonals cut each other in half at right angles, which is exactly why the line through the crossings is the perpendicular bisector of AB."),
                    new("Jay constructs the perpendicular bisector of a 9 cm line AB, but he uses 6 cm arcs from A and 7 cm arcs from B. What will he find when he checks his line?",
                        ["It crosses AB at 90°, but not at the midpoint", "It crosses AB at the midpoint, but not at 90°", "It is correct, because both widths are more than 4.5 cm", "There is no line, because the arcs cannot cross"], 0,
                        "The crossing points are 6 cm from A but 7 cm from B, so they are not equidistant from A and B, and the line meets AB about 3.8 cm from A instead of 4.5 cm. It is still at 90° to AB, so check the two halves with a ruler as well as the angle."),
                    new("Mia bisects angle ABC. Her arc from B cuts BA at X and BC at Y, then arcs from X and Y cross at Z. Which lengths must be equal for BZ to bisect the angle?",
                        ["BX = BY and XZ = YZ", "BX = XZ only", "BZ = XY", "BA = BC"], 0,
                        "BX = BY and XZ = YZ make BXZY a kite, and the kite's line of symmetry BZ splits the angle at B exactly in half. BX does not have to equal XZ, and the arms BA and BC can be any length."),
                    new("Using only a ruler and compasses, how could you construct an angle of 45°?",
                        ["Construct a 90° angle with a perpendicular, then bisect it", "Bisect an angle of 90° twice", "Construct an equilateral triangle, then bisect one of its angles", "Bisect a straight line once"], 0,
                        "A perpendicular gives 90°, and bisecting it gives 90° ÷ 2 = 45°. Bisecting 90° twice gives 22.5°, bisecting an equilateral triangle's 60° gives 30°, and bisecting a straight line gives only 90°.")
                ]),
            new LessonSpec(
                Code: "9.3",
                Title: "Loci and Regions",
                SpecRef: "KS3 Maths · Geometry and measures: loci and regions on scale diagrams",
                ConceptSummary: """
                    A locus is the set of all points that obey a rule. Four loci come up again and again. Points a fixed distance from a point make a circle. Points a fixed distance from a line segment make a sausage shape: two parallel lines joined by semicircles at the ends. Points equidistant from two points lie on the perpendicular bisector of the line joining them, and points equidistant from two lines that meet lie on the bisector of the angle between them.

                    A rule with "within", "less than" or "nearer to" describes a region, not a line, so you shade it. A goat tied to a post by a 3 m rope can reach every point within 3 m of the post: the whole circle and its inside. Points nearer to B than to C lie on B's side of the perpendicular bisector of BC.

                    With several rules, draw each locus accurately on the scale diagram, then shade only where every rule is true. For treasure within 4 km of A and nearer to B than to C, on a scale of 1 cm to 1 km, draw a circle of radius 4 cm round A and the perpendicular bisector of BC, then shade the part of the circle on B's side.
                    """,
                DiagramSvg: TreasureRegion,
                DiagramCaption: "The circle holds every point within 4 km of A. The dashed line is equidistant from B and C. Only the shaded part, inside the circle and on B's side of the line, obeys both rules.",
                KeyRuleLabel: "The four standard loci",
                KeyRuleFormula: "Fixed distance from a point → circle  ·  fixed distance from a segment → sausage  ·  equidistant from two points → perpendicular bisector  ·  equidistant from two lines → angle bisector",
                KeyRuleNote: "\"Within\" or \"less than\" means inside, so shade a region; \"more than\" means outside. With several rules, the answer is only where all the regions overlap.",
                ExamplePrompt: "A map has a scale of 1 cm to 1 km. Treasure is buried within 4 km of A and nearer to B than to C. Show the region where the treasure could be.",
                Steps:
                [
                    new("Step 1 · Use the scale", "4 km at 1 cm : 1 km → 4 cm"),
                    new("Step 2 · Within 4 km of A", "Circle, centre A, radius 4 cm"),
                    new("Step 3 · Same distance from B and C", "Construct the perpendicular bisector of BC"),
                    new("Step 4 · Nearer to B", "Keep the side of that line containing B"),
                    new("Step 5 · Shade the overlap", "Inside the circle AND on B's side"),
                    new("Step 6 · Test a point", "Pick a point in the shading; check both rules")
                ],
                CommonPitfall: "Shading the wrong side of the bisector, or shading outside the circle when the rule says within. For nearer to B, the region is the side of the bisector that contains B. Always test one point in your shaded region against every rule; if it fails any of them, you have shaded the wrong part.",
                Questions:
                [
                    new("What is the locus of points exactly 5 cm from a point P?",
                        ["A circle with centre P and radius 5 cm", "A circle with centre P and diameter 5 cm", "A square of side 5 cm centred on P", "A straight line 5 cm from P"], 0,
                        "Every point exactly 5 cm from P lies on a circle centred at P with radius 5 cm. A 5 cm diameter would put the points only 2.5 cm from P, and the corners of a square are further away than its edges."),
                    new("What is the locus of points that are the same distance from point X as from point Y?",
                        ["The perpendicular bisector of XY", "The bisector of the angle at X", "The straight line through X and Y", "A circle with diameter XY"], 0,
                        "Points equidistant from two points lie on the perpendicular bisector of the segment joining them. Apart from the midpoint, every point on the line through X and Y is nearer to one end than the other."),
                    new("A line segment AB is 6 cm long. What shape is the locus of points exactly 2 cm from AB?",
                        ["Two parallel 6 cm lines joined by semicircles at the ends", "A rectangle 6 cm by 4 cm", "A rectangle 10 cm by 4 cm", "A circle of radius 2 cm centred on the midpoint of AB"], 0,
                        "Alongside AB the points form two parallel lines 2 cm away, and around each end they form a semicircle of radius 2 cm: a sausage shape. A 6 cm by 4 cm rectangle leaves out the round ends, and the square corners of a 10 cm by 4 cm rectangle are about 2.8 cm from A or B, not 2 cm."),
                    new("A garden sprinkler must be the same distance from two straight hedges that meet at a corner. On which locus must it lie?",
                        ["The bisector of the angle between the hedges", "The perpendicular bisector of the line joining the ends of the hedges", "A circle centred on the corner", "A line parallel to one of the hedges"], 0,
                        "Points equidistant from two lines that meet lie on the bisector of the angle between them. The perpendicular bisector is for being equally far from two points, not two lines."),
                    new("A goat is tied to a post by a 3 m rope. On a scale drawing of 1 : 50, what radius should the circle showing its grazing area have?",
                        ["6 cm", "3 cm", "0.06 cm", "150 cm"], 0,
                        "3 m = 300 cm and 300 ÷ 50 = 6 cm. The rope is the radius, so do not halve it to 3 cm, and 0.06 cm comes from dividing 3 by 50 without first changing metres into centimetres."),
                    new("A goat is tied by a 3 m rope to a post in one corner of a large square field, where two fences meet at 90°. It cannot get through the fences. What shape is the region it can reach?",
                        ["A quarter circle of radius 3 m", "A semicircle of radius 3 m", "A full circle of radius 3 m", "A square of side 3 m"], 0,
                        "The rope lets the goat reach anywhere within 3 m of the post, but the two fences at 90° cut off three quarters of that circle. A square of side 3 m is wrong because its far corner is about 4.2 m from the post."),
                    new("Which region contains all the points that are nearer to B than to C?",
                        ["B's side of the perpendicular bisector of BC", "C's side of the perpendicular bisector of BC", "The inside of a circle centred on B passing through C", "The line segment joining B and C"], 0,
                        "The perpendicular bisector of BC holds the points equally far from both, so every point on B's side of it is nearer to B. A circle centred on B through C wrongly includes points right next to C."),
                    new("Treasure is buried within 6 km of an oak tree O and nearer to a well W than to a cave C. A spot X is 5 km from O, 7 km from W and 3 km from C. Could the treasure be at X?",
                        ["No: X is within 6 km of O but is nearer to C than to W", "Yes: X is within 6 km of O", "No: X is more than 6 km from O", "Yes: X is nearer to W than to C"], 0,
                        "A point must pass every rule. X passes the first, because 5 km is within 6 km, but it is 3 km from C and 7 km from W, so it is nearer the cave. Checking only one rule is the usual slip."),
                    new("A rectangular garden is 8 m by 6 m. A tree must be planted more than 2 m from every edge. What is the shape of the region where it can go?",
                        ["A rectangle 4 m by 2 m", "A rectangle 6 m by 4 m", "A rectangle 4 m by 2 m with rounded corners", "A circle of radius 2 m in the centre"], 0,
                        "Take 2 m off both ends of each side: 8 − 2 − 2 = 4 m and 6 − 2 − 2 = 2 m. Inside a corner, the lines 2 m from each edge meet at a sharp corner; rounded corners only appear around the outside of a shape. 6 m by 4 m takes the 2 m off only once in each direction."),
                    new("Two phone masts, P and Q, are 10 km apart. A phone gets a signal within 7 km of P and within 6 km of Q. Which statement about points on the straight line PQ is true?",
                        ["Only points between 4 km and 7 km from P get both signals", "Every point on PQ gets both signals, because 7 + 6 is more than 10", "Only the midpoint, 5 km from P, gets both signals", "No point gets both signals, because 7 km and 6 km are each less than 10 km"], 0,
                        "Within 7 km of P means at most 7 km from P. Within 6 km of Q means at least 10 − 6 = 4 km from P. So the overlap runs from 4 km to 7 km from P; 7 + 6 > 10 only shows that the two circles overlap, not that they cover the whole line.")
                ]),
            new LessonSpec(
                Code: "9.4",
                Title: "Bearings and Scale Drawings",
                SpecRef: "KS3 Maths · Geometry and measures: scale drawings, maps and three-figure bearings",
                ConceptSummary: """
                    A bearing gives a direction as an angle measured clockwise from north, always written with three figures: 065°, 180°, 300°. To find the bearing of B from A, draw a north line at A (the word "from" tells you where), put the centre of the protractor on A and measure clockwise from north round to the line AB. For an angle over 180°, measure the anticlockwise angle and subtract it from 360°.

                    Scale drawings turn real distances into lengths you can draw. On a scale of 1 cm : 2 km, 12 km becomes 12 ÷ 2 = 6 cm. A ratio scale such as 1 : 50 000 means 1 cm on the map is 50 000 cm in real life, which is 500 m or 0.5 km, so 4 cm on the map is 2 km.

                    North lines at different points are parallel, so the bearing back is always half a turn away. If B is on a bearing of 065° from A, then A is on 065° + 180° = 245° from B. Add 180° when the bearing is less than 180°; otherwise subtract 180°. For a journey with two legs, draw each leg from the end of the last one, with a new north line at the turn.
                    """,
                DiagramSvg: BearingAndBackBearing,
                DiagramCaption: "The north lines at A and B are parallel, so the bearing back from B is 065° + 180° = 245°. At 1 cm : 2 km, the 12 km journey is drawn 6 cm long.",
                KeyRuleLabel: "Three-figure bearings and map scales",
                KeyRuleFormula: "Bearing: clockwise from north, 3 figures  ·  back bearing = bearing ± 180°  ·  1 : 50 000 → 1 cm = 0.5 km",
                KeyRuleNote: "Draw the north line at the point the bearing is measured from. Add 180° to a bearing below 180°; otherwise subtract 180°.",
                ExamplePrompt: "B is 12 km from A on a bearing of 065°. Make a scale drawing using a scale of 1 cm : 2 km, then find the bearing of A from B.",
                Steps:
                [
                    new("Step 1 · Scale the distance", "12 km ÷ 2 = 6 cm on the drawing"),
                    new("Step 2 · North line at A", "Draw N at A; protractor centre on A"),
                    new("Step 3 · Draw the bearing", "65° clockwise from N; rule AB = 6 cm"),
                    new("Step 4 · North line at B", "Draw N at B, parallel to N at A"),
                    new("Step 5 · Back bearing", "065° + 180° = 245°"),
                    new("Step 6 · Check", "Measure clockwise at B: 245° ✓")
                ],
                CommonPitfall: "Measuring at the wrong point or the wrong way round. For the bearing of B from A, the north line and the centre of the protractor go at A, and you turn clockwise. Writing 65° instead of 065°, or measuring anticlockwise and getting 295°, loses the mark. For a bearing over 180°, measure the anticlockwise angle and subtract it from 360°.",
                Questions:
                [
                    new("Which is the correct way to write a bearing of 47° clockwise from north?",
                        ["047°", "47°", "470°", "313°"], 0,
                        "Bearings always have three figures, so 47° is written 047°. 313° is 360° − 47°, which you get by measuring anticlockwise, and 470° is more than a full turn."),
                    new("What is the bearing of south-west?",
                        ["225°", "135°", "045°", "315°"], 0,
                        "Clockwise from north, east is 090°, south is 180° and west is 270°, so south-west, halfway between south and west, is 225°. 135° is south-east, 045° is north-east and 315° is north-west."),
                    new("On a map with a scale of 1 : 50 000, what real distance does 1 cm represent?",
                        ["500 m", "50 m", "5 km", "50 km"], 0,
                        "1 cm represents 50 000 cm. Divide by 100 to get 500 m, which is 0.5 km. 5 km and 50 km come from dividing by the wrong power of 10."),
                    new("A map has a scale of 1 cm : 5 km. Two villages are 4.6 cm apart on the map. How far apart are they in real life?",
                        ["23 km", "0.92 km", "9.6 km", "2.3 km"], 0,
                        "Each centimetre stands for 5 km, so 4.6 × 5 = 23 km. 0.92 km comes from dividing instead of multiplying, 9.6 km from adding the 5, and 2.3 km from misplacing the decimal point."),
                    new("Two towns are 3.5 km apart. How far apart are they on a map with a scale of 1 : 50 000?",
                        ["7 cm", "70 cm", "0.7 cm", "17.5 cm"], 0,
                        "3.5 km = 350 000 cm, and 350 000 ÷ 50 000 = 7 cm (or 3.5 ÷ 0.5 = 7, since 1 cm stands for 0.5 km). 17.5 cm comes from multiplying 3.5 by 5 instead of dividing."),
                    new("B is on a bearing of 130° from A. What is the bearing of A from B?",
                        ["310°", "050°", "230°", "130°"], 0,
                        "The bearing back is half a turn away, and 130° is less than 180°, so add: 130° + 180° = 310°. 230° comes from 360° − 130°, and 050° from 180° − 130°; neither points back along the line."),
                    new("P is on a bearing of 290° from Q. What is the bearing of Q from P?",
                        ["110°", "470°", "070°", "290°"], 0,
                        "290° is more than 180°, so subtract: 290° − 180° = 110°. Adding 180° gives 470°, which is more than a full turn, and 070° is 360° − 290°."),
                    new("Oli is asked for the bearing of D from C. He draws a north line at D, measures clockwise to the line DC and gets 240°. Which statement is correct?",
                        ["He measured at the wrong point; the bearing of D from C is 060°", "He is right; the bearing of D from C is 240°", "He should have measured anticlockwise, so it is 120°", "He should have measured from east, so it is 150°"], 0,
                        "From C means the north line and the protractor go at C. Oli has found the bearing of C from D, so the answer he needs is the back bearing: 240° − 180° = 060°."),
                    new("From a port P, a ship S is on a bearing of 040° and a lighthouse L is on a bearing of 110°. What is the angle SPL?",
                        ["70°", "150°", "110°", "290°"], 0,
                        "Both bearings are measured clockwise from the same north line at P, so the angle between the two directions is 110° − 40° = 70°. 150° comes from adding the bearings instead of finding the difference."),
                    new("A boat sails 9 km on a bearing of 090°, then 12 km on a bearing of 180°. On a scale drawing of 1 cm : 3 km these legs are 3 cm and 4 cm. How far is the boat from its start, and on what bearing must it sail to go straight back?",
                        ["15 km on a bearing of 323°", "21 km on a bearing of 323°", "15 km on a bearing of 143°", "15 km on a bearing of 037°"], 0,
                        "The line back to the start measures 5 cm, so 5 × 3 = 15 km (check: 9² + 12² = 225 = 15²). The start is to the north-west, on a bearing of about 323°; 143° is the bearing of the boat from the start, and 21 km just adds the two legs.")
                ]),
        ]);

    private const string SssConstruction = """
        <svg viewBox="0 0 400 230" class="diagram-svg" role="img" aria-label="Triangle ABC constructed from three sides: base AB of 7 cm, an arc of radius 5 cm drawn from A and an arc of radius 6 cm drawn from B, crossing at C, with the four construction steps listed beside it">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Constructing a triangle from three sides (SSS)</text>
          <polygon points="40,200 250,200 121.4,74" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <path d="M 142.3 90.3 A 150 150 0 0 0 98.6 61.9" fill="none" stroke="#D97706" stroke-width="1.5"/>
          <path d="M 146.8 52.5 A 180 180 0 0 0 100.8 99.3" fill="none" stroke="#D97706" stroke-width="1.5"/>
          <circle cx="121.4" cy="74" r="2.5" fill="#0F172A"/>
          <text x="36" y="214" text-anchor="end" fill="#0F172A" font-size="13" font-weight="700">A</text>
          <text x="254" y="214" fill="#0F172A" font-size="13" font-weight="700">B</text>
          <text x="123" y="58" fill="#0F172A" font-size="13" font-weight="700">C</text>
          <text x="145" y="218" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="700">7 cm</text>
          <text x="72" y="132" text-anchor="end" fill="#B45309" font-size="12" font-weight="700">5 cm</text>
          <text x="192" y="132" fill="#B45309" font-size="12" font-weight="700">6 cm</text>
          <rect x="266" y="50" width="128" height="150" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g fill="#0F172A" font-size="10.5">
            <text x="274" y="70" font-size="11" font-weight="700">Steps</text>
            <text x="274" y="92">1. Draw AB = 7 cm</text>
            <text x="274" y="112">2. Arc 5 cm from A</text>
            <text x="274" y="132">3. Arc 6 cm from B</text>
            <text x="274" y="152">4. Join AC and BC</text>
          </g>
          <text x="274" y="182" fill="#B45309" font-size="10.5" font-weight="700">Leave the arcs</text>
        </svg>
        """;

    private const string PerpendicularBisector = """
        <svg viewBox="0 0 400 290" class="diagram-svg" role="img" aria-label="Line AB of 8 cm with equal 5 cm compass arcs from A and B crossing at P above and Q below; the line PQ crosses AB at right angles at its midpoint, 4 cm from each end, and APBQ forms a rhombus">
          <text x="200" y="22" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Perpendicular bisector of AB = 8 cm</text>
          <polygon points="60,145 180,55 300,145 180,235" fill="#EDE9FE" stroke="#7C3AED" stroke-width="1" stroke-dasharray="4 3"/>
          <line x1="60" y1="145" x2="300" y2="145" stroke="#2563EB" stroke-width="2.5"/>
          <path d="M 192.4 74.6 A 150 150 0 0 0 164.2 37.1" fill="none" stroke="#D97706" stroke-width="1.5"/>
          <path d="M 164.2 252.9 A 150 150 0 0 0 192.4 215.4" fill="none" stroke="#D97706" stroke-width="1.5"/>
          <path d="M 195.8 37.1 A 150 150 0 0 0 167.6 74.6" fill="none" stroke="#D97706" stroke-width="1.5"/>
          <path d="M 167.6 215.4 A 150 150 0 0 0 195.8 252.9" fill="none" stroke="#D97706" stroke-width="1.5"/>
          <line x1="180" y1="32" x2="180" y2="262" stroke="#0D9488" stroke-width="2"/>
          <path d="M 180 133 H 192 V 145" fill="none" stroke="#0F172A" stroke-width="1.5"/>
          <circle cx="60" cy="145" r="2.5" fill="#0F172A"/>
          <circle cx="300" cy="145" r="2.5" fill="#0F172A"/>
          <text x="50" y="150" text-anchor="end" fill="#0F172A" font-size="13" font-weight="700">A</text>
          <text x="310" y="150" fill="#0F172A" font-size="13" font-weight="700">B</text>
          <text x="204" y="62" fill="#0F172A" font-size="13" font-weight="700">P</text>
          <text x="204" y="236" fill="#0F172A" font-size="13" font-weight="700">Q</text>
          <text x="166" y="162" text-anchor="end" fill="#0F172A" font-size="11" font-weight="700">M</text>
          <text x="120" y="162" text-anchor="middle" fill="#1D4ED8" font-size="11.5" font-weight="700">4 cm</text>
          <text x="240" y="162" text-anchor="middle" fill="#1D4ED8" font-size="11.5" font-weight="700">4 cm</text>
          <text x="112" y="94" text-anchor="end" fill="#6D28D9" font-size="11" font-weight="700">5 cm</text>
          <text x="200" y="276" text-anchor="middle" fill="#0F172A" font-size="11">AP = PB = BQ = QA = 5 cm, so APBQ is a rhombus</text>
        </svg>
        """;

    private const string TreasureRegion = """
        <svg viewBox="0 0 400 280" class="diagram-svg" role="img" aria-label="Scale map with a circle of radius 4 km around A and the dashed perpendicular bisector of BC; the part of the circle on B's side of the bisector is shaded as the region where the treasure could be">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Within 4 km of A and nearer to B than to C</text>
          <path d="M 180 52.54 A 80 80 0 1 0 180 207.46 Z" fill="#FEF3C7" stroke="#D97706" stroke-width="1.5"/>
          <circle cx="160" cy="130" r="80" fill="none" stroke="#2563EB" stroke-width="2"/>
          <line x1="160" y1="130" x2="80" y2="130" stroke="#2563EB" stroke-width="1.5" stroke-dasharray="4 3"/>
          <line x1="180" y1="34" x2="180" y2="262" stroke="#0D9488" stroke-width="2" stroke-dasharray="6 4"/>
          <line x1="110" y1="250" x2="250" y2="250" stroke="#64748B" stroke-width="1.5"/>
          <path d="M 180 238 H 192 V 250" fill="none" stroke="#0F172A" stroke-width="1.2"/>
          <circle cx="160" cy="130" r="3" fill="#0F172A"/>
          <circle cx="110" cy="250" r="3" fill="#0F172A"/>
          <circle cx="250" cy="250" r="3" fill="#0F172A"/>
          <text x="166" y="126" fill="#0F172A" font-size="13" font-weight="700">A</text>
          <text x="104" y="254" text-anchor="end" fill="#0F172A" font-size="13" font-weight="700">B</text>
          <text x="256" y="254" fill="#0F172A" font-size="13" font-weight="700">C</text>
          <text x="120" y="124" text-anchor="middle" fill="#1D4ED8" font-size="11" font-weight="700">4 km</text>
          <text x="130" y="178" text-anchor="middle" fill="#B45309" font-size="11.5" font-weight="700">Treasure</text>
          <rect x="272" y="48" width="120" height="172" rx="8" fill="#F8FAFC" stroke="#CBD5E1"/>
          <g font-size="10.5">
            <text x="280" y="68" fill="#0F172A" font-size="11" font-weight="700">Key</text>
            <text x="280" y="90" fill="#1D4ED8" font-weight="700">Circle: within</text>
            <text x="280" y="104" fill="#1D4ED8">4 km of A</text>
            <text x="280" y="126" fill="#0F766E" font-weight="700">Dashed line: same</text>
            <text x="280" y="140" fill="#0F766E">distance from B, C</text>
            <text x="280" y="162" fill="#B45309" font-weight="700">Shaded: both</text>
            <text x="280" y="176" fill="#B45309">rules are true</text>
            <text x="280" y="204" fill="#64748B">Scale 1 cm : 1 km</text>
          </g>
        </svg>
        """;

    private const string BearingAndBackBearing = """
        <svg viewBox="0 0 400 245" class="diagram-svg" role="img" aria-label="North lines at A and B; B is 12 km from A, drawn 6 cm long, on a bearing of 065 degrees measured clockwise from north at A, and the back bearing of A from B is 245 degrees measured clockwise from north at B">
          <text x="200" y="20" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">Bearing of B from A, and the bearing back</text>
          <line x1="90" y1="210" x2="90" y2="72" stroke="#0F172A" stroke-width="1.5"/>
          <polygon points="90,64 85,76 95,76" fill="#0F172A"/>
          <text x="90" y="58" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">N</text>
          <line x1="262.2" y1="129.7" x2="262.2" y2="54" stroke="#0F172A" stroke-width="1.5"/>
          <polygon points="262.2,46 257.2,58 267.2,58" fill="#0F172A"/>
          <text x="262.2" y="40" text-anchor="middle" fill="#0F172A" font-size="12" font-weight="700">N</text>
          <line x1="90" y1="210" x2="262.2" y2="129.7" stroke="#2563EB" stroke-width="2.5"/>
          <path d="M 90 170 A 40 40 0 0 1 126.3 193.1" fill="none" stroke="#D97706" stroke-width="2"/>
          <path d="M 262.2 99.7 A 30 30 0 1 1 235 142.4" fill="none" stroke="#0D9488" stroke-width="2"/>
          <circle cx="90" cy="210" r="3" fill="#0F172A"/>
          <circle cx="262.2" cy="129.7" r="3" fill="#0F172A"/>
          <text x="82" y="224" text-anchor="end" fill="#0F172A" font-size="13" font-weight="700">A</text>
          <text x="268" y="124" fill="#0F172A" font-size="13" font-weight="700">B</text>
          <text x="118" y="162" text-anchor="middle" fill="#B45309" font-size="12" font-weight="700">065°</text>
          <text x="288" y="178" fill="#0F766E" font-size="12" font-weight="700">245°</text>
          <text x="172" y="161" text-anchor="middle" transform="rotate(-25 172 161)" fill="#1D4ED8" font-size="11" font-weight="700">12 km (6 cm)</text>
          <text x="200" y="236" text-anchor="middle" fill="#0F172A" font-size="11.5">Back bearing: 065° + 180° = 245°</text>
        </svg>
        """;
}
