namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 3, Code: "Y3-C2",
        Title: "Program a delivery robot", DisplayOrder: 2,
        Lessons:
    [
        new LessonSpec(
            Code: "2.1",
            Title: "Give the robot a route",
            SpecRef: "National Curriculum KS2 · Year 3 · Programming · sequence",
            ConceptSummary: """
                A floor robot follows commands in the order you give them. Forward moves it one square in the direction its arrow faces. Turn left or turn right rotates the arrow by a quarter turn while the robot stays in the same square. A sequence is a set of instructions in order.

                Your delivery point is the star. Trace the route with your finger first. Add a command for each move or turn. Then step through the list and compare the robot’s position with your prediction. A computer follows the commands exactly, even if you meant a different route.
                """,
            DiagramSvg: DeliveryRoute,
            DiagramCaption: "Build up to eight commands. Step through the route to deliver the parcel. Rewind to try the same program again.",
            KeyRuleLabel: "Sequence",
            KeyRuleFormula: "Run the commands in order, starting at the first.",
            KeyRuleNote: "Turning changes the direction of the next forward move.",
            ExamplePrompt: "The robot faces right. How can it reach a star two squares right and one square up?",
            Steps:
            [
                new("Step 1 · Reach the column", "Forward, forward."),
                new("Step 2 · Face the star", "Turn left. The arrow faces up."),
                new("Step 3 · Deliver", "Forward moves into the star square.")
            ],
            CommonPitfall: "A turn uses one instruction but covers no distance. Add a forward instruction after turning if the robot needs to move.",
            Questions:
            [
                new("What is a sequence of commands?", ["Instructions in order", "A pile of random choices", "A drawing without rules", "Only the final result"], 0,
                    "A sequence specifies which command happens first, next and last."),
                new("The robot faces up. What does Forward do?", ["Turns left", "Moves one square up", "Moves one square right", "Returns to the start"], 1,
                    "Forward uses the direction in which the robot currently faces."),
                new("What does Turn right change?", ["The grid size", "The delivery address", "The robot’s direction", "The robot’s square"], 2,
                    "A turn changes the heading while the robot stays in its square."),
                new("The arrow points up. After a right turn, where does it point?", ["Left", "Down", "Up", "Right"], 3,
                    "A right turn rotates the arrow clockwise by a quarter turn."),
                new("The robot faces right. Which commands move it two squares right?", ["Forward, forward", "Right, right", "Forward, right", "Right, forward"], 0,
                    "Two forward commands make two moves in the starting direction."),
                new("The robot faces up and the star is one square left. What should it do?", ["Forward, left", "Left, forward", "Right, forward", "Left, left"], 1,
                    "The left turn points towards the star and forward enters its square."),
                new("The robot faces right. What does Forward, left, forward do?", ["Moves up then right", "Moves twice right", "Moves right then up", "Moves right then down"], 2,
                    "The first move is right and the left turn points the second move upwards."),
                new("Why can swapping two commands change the destination?", ["All commands then get faster", "The grid becomes bigger", "The star changes squares by itself", "The heading during a move can change"], 3,
                    "Turning before a move can send the robot in a different direction."),
                new("A star is three squares straight ahead. What is the shortest program?", ["Three forward commands", "One forward and two turns", "Three right turns", "One left and one forward"], 0,
                    "Each forward covers exactly one square and no turn is needed."),
                new("How can you test a plan when you are unsure about the third command?", ["Skip the first two commands", "Step through and inspect the arrow after each command", "Hide the arrow", "Move the star to the finish"], 1,
                    "Stepping lets you compare the position and heading with your prediction.")
            ],
            ModelKey: "y3-robot-route"),
        new LessonSpec(
            Code: "2.2",
            Title: "Find the first wrong turn",
            SpecRef: "National Curriculum KS2 · Year 3 · Programming · debugging",
            ConceptSummary: """
                A delivery robot should reach a star one square right and one square up. Its program says Forward, right, forward. The first forward works, but the turn points the arrow down. On the next command it meets the edge. The step where a problem becomes obvious can be later than the instruction that caused it.

                Debugging means finding and fixing an error. Step from the same starting square each time. Watch for the first difference between your plan and the arrow. Replace the middle command and run the whole program again to check your repair.
                """,
            DiagramSvg: DebugRoute,
            DiagramCaption: "Step through the faulty route. Try a different middle command and test the whole route from the same start.",
            KeyRuleLabel: "Debugging",
            KeyRuleFormula: "Predict → step through → change one command → retest",
            KeyRuleNote: "Compare the direction of the arrow as well as its position.",
            ExamplePrompt: "A program is meant to go one square right and then up. It goes right and then tries to go down. Where would you look?",
            Steps:
            [
                new("Step 1 · Check the first move", "The robot goes right as planned."),
                new("Step 2 · Inspect the heading", "The middle instruction turns the arrow down."),
                new("Step 3 · Repair the turn", "Replace right with left and retest from the start.")
            ],
            CommonPitfall: "The final forward command can be correct even if it takes the robot the wrong way. Check which earlier turn set its direction.",
            Questions:
            [
                new("What is a bug in a program?", ["A new battery", "An error in the instructions", "A faster motor", "The robot’s name"], 1,
                    "A bug makes the program behave differently from the intended plan."),
                new("What is debugging?", ["Drawing a larger grid", "Changing the task every run", "Finding and fixing errors", "Hiding the result"], 2,
                    "Debugging uses evidence from a run to locate and correct mistakes."),
                new("Why start from the same square when comparing repairs?", ["To stop the robot turning", "To make the grid smaller", "To remove the commands", "To keep the test conditions the same"], 3,
                    "Matching starting conditions make the effect of an edit easier to see."),
                new("The position matches your plan but the arrow points left instead of up. What should you inspect?", ["The last turn command", "The colour of the goal", "The number on the battery", "The size of the square"], 0,
                    "A turn can cause an error before the robot enters a wrong square."),
                new("Facing up, a robot should move right but moves left. Which turn likely needs changing?", ["Right to left", "Left to right", "Forward to forward", "Right to right"], 1,
                    "From facing up, a clockwise right turn points towards the right."),
                new("A program goes one square too far straight ahead. Which small repair might work?", ["Change every turn", "Add two forward commands", "Remove one forward command", "Move the starting square as well"], 2,
                    "One extra forward command adds precisely one square of travel."),
                new("Why change one command before testing?", ["To guarantee success immediately", "To make the code longer", "To avoid ever checking other commands", "To see the effect of that edit"], 3,
                    "Testing one edit at a time helps identify which change improved the route."),
                new("A robot hits an edge on step four. Must step four be the first wrong instruction?", ["No, an earlier turn may have sent it the wrong way", "Yes, earlier commands always work", "Yes, the edge changes all commands", "No, steps can never be wrong"], 0,
                    "The visible failure can happen after the heading first goes wrong."),
                new("The robot reaches the right square but faces down instead of up. What extra check was needed?", ["Only distance travelled", "Final heading", "Only the number of squares", "Only the start time"], 1,
                    "A direction can be part of the goal as well as the destination."),
                new("Which observation gives the most precise bug report?", ["The robot is bad", "The board looks odd", "After step two it faces down but should face up", "The code is long"], 2,
                    "A specific step and expected result make the error easier to reproduce and fix.")
            ],
            ModelKey: "y3-robot-debug")
    ]);

    private const string DeliveryRoute = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A four-column grid has a robot in the bottom-left square facing right and a delivery star two squares right and one square up.">
          <text x="200" y="19" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Deliver the parcel to the star</text>
          <path d="M116 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M156 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M196 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M236 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M276 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 33H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 73H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 113H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 153H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <circle cx="216" cy="93" r="12" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          <text x="216" y="97" text-anchor="middle" font-size="14" font-weight="600" fill="#B45309">★</text>
          <g data-part="robot">
            <rect x="124" y="121" width="24" height="24" rx="5" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <path d="M129 133h13m-5-5 5 5-5 5" fill="none" stroke="#2563EB" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <text x="200" y="182" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Start in the bottom-left square, facing right.</text>
        </svg>
        """;

    private const string DebugRoute = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A robot starts in the bottom-left square. The star is diagonally up and right. The middle turn of its three-command program needs checking.">
          <text x="200" y="19" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Debug the three-command delivery</text>
          <path d="M116 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M156 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M196 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M236 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M276 33v120" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 33H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 73H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 113H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M116 153H276" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <circle cx="176" cy="93" r="12" fill="#FEF3C7" stroke="#B45309" stroke-width="2"/>
          <text x="176" y="97" text-anchor="middle" font-size="14" font-weight="600" fill="#B45309">★</text>
          <g data-part="robot">
            <rect x="124" y="121" width="24" height="24" rx="5" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
            <path d="M129 133h13m-5-5 5 5-5 5" fill="none" stroke="#2563EB" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"/>
          </g>
          <text x="200" y="182" text-anchor="middle" font-size="12" font-weight="600" fill="#0F766E" data-part="out">Start in the bottom-left square, facing right.</text>
        </svg>
        """;
}
