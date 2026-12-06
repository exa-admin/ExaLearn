namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_C3
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 3, Code: "Y3-C3",
        Title: "Make a digital picture story", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Plan the timing of an animation",
                SpecRef: "ExaLearn · Year 3 Computing · Storyboards & frame timing",
                ConceptSummary: "A digital picture story or animation works by showing still pictures — called frames — one after another in order. Before drawing on a computer, animators plan their frames on a storyboard and decide how many seconds each frame stays on screen. When every frame is shown for the same number of seconds, multiply the number of frames by the seconds per frame to find the total play time!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Four-frame filmstrip storyboard where each frame stays on screen for 2 seconds giving a total play time of 8 seconds">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Storyboard Filmstrip: 4 frames × 2 seconds each = 8 seconds</text>
                    <rect x="20" y="44" width="500" height="122" rx="10" fill="#1E293B"/>
                    <g fill="#F8FAFC">
                      <rect x="34" y="50" width="14" height="7" rx="2"/><rect x="74" y="50" width="14" height="7" rx="2"/><rect x="114" y="50" width="14" height="7" rx="2"/><rect x="154" y="50" width="14" height="7" rx="2"/>
                      <rect x="194" y="50" width="14" height="7" rx="2"/><rect x="234" y="50" width="14" height="7" rx="2"/><rect x="274" y="50" width="14" height="7" rx="2"/><rect x="314" y="50" width="14" height="7" rx="2"/>
                      <rect x="354" y="50" width="14" height="7" rx="2"/><rect x="394" y="50" width="14" height="7" rx="2"/><rect x="434" y="50" width="14" height="7" rx="2"/><rect x="474" y="50" width="14" height="7" rx="2"/>
                      <rect x="34" y="153" width="14" height="7" rx="2"/><rect x="74" y="153" width="14" height="7" rx="2"/><rect x="114" y="153" width="14" height="7" rx="2"/><rect x="154" y="153" width="14" height="7" rx="2"/>
                      <rect x="194" y="153" width="14" height="7" rx="2"/><rect x="234" y="153" width="14" height="7" rx="2"/><rect x="274" y="153" width="14" height="7" rx="2"/><rect x="314" y="153" width="14" height="7" rx="2"/>
                      <rect x="354" y="153" width="14" height="7" rx="2"/><rect x="394" y="153" width="14" height="7" rx="2"/><rect x="434" y="153" width="14" height="7" rx="2"/><rect x="474" y="153" width="14" height="7" rx="2"/>
                    </g>
                    <g transform="translate(32,63)">
                      <rect width="108" height="84" rx="6" fill="#E0F2FE"/>
                      <circle cx="24" cy="52" r="10" fill="#F59E0B"/>
                      <text x="54" y="18" text-anchor="middle" fill="#0369A1" font-size="11" font-weight="800">Frame 1</text>
                      <rect x="24" y="64" width="60" height="16" rx="8" fill="#0284C7"/>
                      <text x="54" y="75" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">2 secs</text>
                    </g>
                    <g transform="translate(154,63)">
                      <rect width="108" height="84" rx="6" fill="#E0F2FE"/>
                      <circle cx="44" cy="40" r="10" fill="#F59E0B"/>
                      <text x="54" y="18" text-anchor="middle" fill="#0369A1" font-size="11" font-weight="800">Frame 2</text>
                      <rect x="24" y="64" width="60" height="16" rx="8" fill="#0284C7"/>
                      <text x="54" y="75" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">2 secs</text>
                    </g>
                    <g transform="translate(276,63)">
                      <rect width="108" height="84" rx="6" fill="#E0F2FE"/>
                      <circle cx="64" cy="34" r="10" fill="#F59E0B"/>
                      <text x="54" y="18" text-anchor="middle" fill="#0369A1" font-size="11" font-weight="800">Frame 3</text>
                      <rect x="24" y="64" width="60" height="16" rx="8" fill="#0284C7"/>
                      <text x="54" y="75" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">2 secs</text>
                    </g>
                    <g transform="translate(398,63)">
                      <rect width="108" height="84" rx="6" fill="#E0F2FE"/>
                      <circle cx="84" cy="48" r="10" fill="#F59E0B"/>
                      <text x="54" y="18" text-anchor="middle" fill="#0369A1" font-size="11" font-weight="800">Frame 4</text>
                      <rect x="24" y="64" width="60" height="16" rx="8" fill="#0284C7"/>
                      <text x="54" y="75" text-anchor="middle" fill="#FFFFFF" font-size="10" font-weight="700">2 secs</text>
                    </g>
                    <rect x="130" y="176" width="280" height="30" rx="8" fill="#ECFDF5" stroke="#34D399" stroke-width="1.5"/>
                    <text x="270" y="196" text-anchor="middle" fill="#065F46" font-size="12.5" font-weight="800">Total play time: 2 + 2 + 2 + 2 = 8 seconds</text>
                    </svg>
                    """,
                DiagramCaption: "Each still frame stays on screen for 2 seconds, so 4 equal frames play for 4 × 2 = 8 seconds altogether.",
                KeyRuleLabel: "Animation timing rule",
                KeyRuleFormula: "total play time = number of frames × seconds per frame",
                KeyRuleNote: "This multiplication shortcut works whenever every frame stays on screen for the same number of seconds.",
                ExamplePrompt: "A picture story has 4 frames and holds each picture on screen for 2 seconds. How long does the animation play altogether?",
                Steps:
                [
                    new("Spot the two numbers", "Count the frames (4 pictures) and the display time for each picture (2 seconds)."),
                    new("Multiply frames × seconds per frame", "4 × 2 = 8 seconds (or count in twos: 2, 4, 6, 8)."),
                    new("Check how changes affect time", "Holding each picture longer increases the play time even when you still have 4 pictures.")
                ],
                CommonPitfall: "Confusing a frame's NUMBER (like Frame 3) with how many SECONDS it stays on screen!",
                Questions:
                [
                    new("What makes a character appear to move smoothly across the screen in an animation?",
                        ["Making small, steady changes between one frame and the next", "Putting all the frames in a random mixed-up order", "Deleting every second picture", "Renaming the computer file"], 0,
                        "Small step-by-step movements between consecutive frames help the eye see smooth motion."),
                    new("A picture story shows 3 frames, and each frame stays on screen for 5 seconds. How long does the story play?",
                        ["8 seconds", "15 seconds", "12 seconds", "20 seconds"], 1,
                        "Multiply 3 frames by 5 seconds per frame: 3 × 5 = 15 seconds."),
                    new("An animation has 6 frames and holds every picture for 2 seconds. What is the total play time?",
                        ["8 seconds", "10 seconds", "12 seconds", "14 seconds"], 2,
                        "Six frames at 2 seconds each give 6 × 2 = 12 seconds."),
                    new("Which planning sheet lets you sketch your scenes in order before making the animation on screen?",
                        ["Recycle bin", "Volume slider", "Password box", "Storyboard"], 3,
                        "A storyboard lays out each planned frame, its action, and its timing in order before you build it."),
                    new("A story plays for 12 seconds altogether, and each frame stays on screen for 3 seconds. How many frames does it have?",
                        ["4 frames", "9 frames", "15 frames", "36 frames"], 0,
                        "Divide total time by seconds per frame: 12 ÷ 3 = 4 frames (check: 4 × 3 = 12 seconds)."),
                    new("A flipbook animation shows 8 frames and holds each frame for 1 second. How long does it play?",
                        ["9 seconds", "8 seconds", "7 seconds", "10 seconds"], 1,
                        "Eight frames staying on screen for 1 second each play for 8 × 1 = 8 seconds."),
                    new("You want viewers to pause and read 'The End' on the final picture for longer. What should you change?",
                        ["The brightness of the monitor", "The author's spelling", "Only the display time of that final frame", "The names of all earlier folders"], 2,
                        "Increasing the display time of just the final frame holds it on screen longer without changing the rest."),
                    new("A story lasts 18 seconds and every picture stays on screen for 2 seconds. How many pictures are in the story?",
                        ["20 pictures", "16 pictures", "36 pictures", "9 pictures"], 3,
                        "Split 18 seconds into 2-second slots: 18 ÷ 2 = 9 pictures."),
                    new("A class animation has 5 frames and each stays on screen for 4 seconds. How long does it play?",
                        ["20 seconds", "9 seconds", "16 seconds", "25 seconds"], 0,
                        "Multiply 5 frames by 4 seconds per frame: 5 × 4 = 20 seconds."),
                    new("An animation plays for 20 seconds with each frame held for 5 seconds. How many frames does it contain?",
                        ["15 frames", "4 frames", "25 frames", "5 frames"], 1,
                        "Divide 20 seconds by 5 seconds per frame: 20 ÷ 5 = 4 frames.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Organise the files for a picture story",
                SpecRef: "ExaLearn · Year 3 Computing · Digital files & online safety",
                ConceptSummary: "Creating drawings and voice clips is only half the job — you also need to find them again! Naming files clearly with numbers and keywords (like scene-02-kite), grouping similar files into folders (like Scenes and Sounds), making a copy before experimenting, and ALWAYS asking a classmate's permission before sharing their recorded voice keeps your team project organised, safe, and respectful.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Tidy computer folder tree for Lost-Kite-Story with a Scenes folder holding numbered drawings and a copy, and a Sounds folder with a permission reminder">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">How to Organise a Team Picture Story Project</text>
                    <g transform="translate(22,44)">
                      <rect width="290" height="164" rx="10" fill="#FFFFFF" stroke="#94A3B8" stroke-width="1.5"/>
                      <rect x="14" y="12" width="26" height="18" rx="3" fill="#F59E0B"/>
                      <text x="48" y="25" fill="#0F172A" font-size="12.5" font-weight="800">Lost-Kite-Story/</text>
                      <line x1="26" y1="32" x2="26" y2="146" stroke="#CBD5E1" stroke-width="2"/>
                      <line x1="26" y1="52" x2="46" y2="52" stroke="#CBD5E1" stroke-width="2"/>
                      <rect x="48" y="42" width="22" height="16" rx="3" fill="#3B82F6"/>
                      <text x="76" y="54" fill="#1E3A8A" font-size="12" font-weight="700">Scenes/</text>
                      <text x="82" y="74" fill="#334155" font-size="11" font-family="monospace">scene-01-park.png</text>
                      <text x="82" y="92" fill="#047857" font-size="11" font-weight="700" font-family="monospace">scene-02-kite.png</text>
                      <text x="82" y="110" fill="#6D28D9" font-size="11" font-family="monospace">scene-02-kite-sunset-copy.png</text>
                      <line x1="26" y1="138" x2="46" y2="138" stroke="#CBD5E1" stroke-width="2"/>
                      <rect x="48" y="128" width="22" height="16" rx="3" fill="#10B981"/>
                      <text x="76" y="140" fill="#065F46" font-size="12" font-weight="700">Sounds/</text>
                      <text x="82" y="156" fill="#334155" font-size="11" font-family="monospace">narration-scene-02.mp3</text>
                    </g>
                    <g transform="translate(328,44)">
                      <rect width="190" height="36" rx="8" fill="#EFF6FF" stroke="#93C5FD"/>
                      <text x="12" y="16" fill="#1D4ED8" font-size="11" font-weight="800">1. Name clearly</text>
                      <text x="12" y="30" fill="#334155" font-size="10">Order + topic: scene-02-kite</text>
                      <rect y="43" width="190" height="36" rx="8" fill="#ECFDF5" stroke="#6EE7B7"/>
                      <text x="12" y="59" fill="#047857" font-size="11" font-weight="800">2. Group in folders</text>
                      <text x="12" y="73" fill="#334155" font-size="10">Audio clips go in Sounds/</text>
                      <rect y="86" width="190" height="36" rx="8" fill="#F5F3FF" stroke="#C4B5FD"/>
                      <text x="12" y="102" fill="#6D28D9" font-size="11" font-weight="800">3. Keep an original</text>
                      <text x="12" y="116" fill="#334155" font-size="10">Copy before editing the sky!</text>
                      <rect y="129" width="190" height="36" rx="8" fill="#FEF2F2" stroke="#FCA5A5"/>
                      <text x="12" y="145" fill="#991B1B" font-size="11" font-weight="800">4. Ask permission</text>
                      <text x="12" y="159" fill="#334155" font-size="10">Check before sharing voices</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Clear file names, tidy folders, backup copies, and asking permission keep digital group work smooth and safe.",
                KeyRuleLabel: "Four golden digital habits",
                KeyRuleFormula: "Name clearly · Group in folders · Copy before editing · Ask before sharing",
                KeyRuleNote: "Always play your finished story from start to finish to test that pictures and sounds line up properly.",
                ExamplePrompt: "Your team is making a three-scene picture story about a lost kite with drawings and voice narration. How should you organise and protect your files?",
                Steps:
                [
                    new("Give every file a helpful name", "Save the second picture as scene-02-kite rather than untitled1 so teammates know both its order and subject."),
                    new("Sort files into matching folders", "Put pictures in a Scenes folder and voice recordings in a Sounds folder so nobody hunts through a giant muddle."),
                    new("Protect originals and respect privacy", "Duplicate a picture before trying a new sky colour, and always ask permission before sharing a classmate's voice recording.")
                ],
                CommonPitfall: "Editing straight over your only original file — or moving a file when you meant to make a backup copy — can accidentally lose earlier work.",
                Questions:
                [
                    new("Which filename makes it easiest for teammates to find the third scene showing a bridge?",
                        ["scene-03-bridge", "new-new-final", "thing", "picture999"], 0,
                        "Including the scene number (03) and a clear keyword (bridge) shows both order and content immediately."),
                    new("Where should your team save all the voice clips and sound effects for the lost-kite story?",
                        ["Scattered on the desktop with random names", "Inside a clearly named folder called Sounds", "Inside the computer's Recycle Bin", "Mixed into a folder named Maths Homework"], 1,
                        "Grouping audio files into a dedicated Sounds folder makes every clip easy to locate quickly."),
                    new("You want to experiment with painting a sunset sky on scene-02-kite, but you might prefer your original blue sky. What should you do first?",
                        ["Delete the original blue sky file", "Rename the computer", "Make a copy of the file and edit the copy", "Turn off the monitor"], 2,
                        "Editing a copy keeps your original drawing completely safe so you can compare both versions."),
                    new("Before posting a picture story that includes a classmate's recorded voice on the school website, what must you do?",
                        ["Make the voice louder", "Delete the folders", "Change the font size", "Ask your classmate and teacher for permission to share their voice"], 3,
                        "A person's voice is personal — agreeing to record in class is not the same as agreeing to publish it publicly."),
                    new("What is the difference between COPYING a file into a new folder and MOVING it?",
                        ["Copying leaves the original file where it was and creates a duplicate; moving takes it away from the old location", "Moving makes two copies while copying deletes the file", "There is no difference at all", "Copying only works on sound files"], 0,
                        "Copy creates a second version while keeping the original intact; Move relocates the single file."),
                    new("Why is 'scene-02-kite' a much better name than 'image2'?",
                        ["Because computers refuse to open files called image2", "Because it tells everyone both the scene order (02) and what is inside the picture (kite)", "Because it makes the image brighter", "Because it takes up zero memory"], 1,
                        "Descriptive names with numbers help teams sort scenes in order without opening every file."),
                    new("Which action keeps audio recordings from getting muddled up with dozens of drawings?",
                        ["Give every file the exact same name", "Delete all the drawings", "Put drawings in a Scenes folder and audio clips in a Sounds folder", "Save everything without names"], 2,
                        "Sorting files by their job into separate folders cuts down searching time dramatically."),
                    new("After saving your finished animation export, what is the best way to check it actually works?",
                        ["Only check how big the file size is", "Count how many folders are on screen", "Guess that it looks fine", "Play the exported story from start to finish and watch and listen carefully"], 3,
                        "Playing the whole export confirms that every frame and sound appears in the right order at the right time."),
                    new("Sam says: 'Maya let me record her voice for our class slides, so I can upload it anywhere online.' Is Sam right?",
                        ["No — permission to record for class does not automatically mean permission to share publicly online", "Yes — recording once means you can share it anywhere forever", "Yes — voices are never personal", "Only if Sam renames the file first"], 0,
                        "Always ask clear permission before sharing someone else's voice or photo with a wider audience."),
                    new("Which folder structure is the cleanest for a team story project?",
                        ["One folder called Stuff with 40 unnamed files", "A main project folder containing tidy Scenes and Sounds subfolders", "Ten empty folders with no files inside", "Saving every scene on a different computer"], 1,
                        "A main project folder with purposeful subfolders keeps all team assets organised in one predictable place.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Make and test a three-frame picture story",
                SpecRef: "ExaLearn · Year 3 Computing · Animating & testing movement",
                ConceptSummary: "Even a tiny three-frame animation can tell a clear story if you follow one golden rule: keep the background STEADY and move ONLY the moving object a little bit in each frame! When a red ball rolls towards a closed wooden door, the door stays in the exact same place in Frames 1, 2, and 3 while the ball travels from left to middle to right. Testing your frames with a partner shows whether the story is clear!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Three animation frames showing a steady brown door on the right while a red ball rolls from far away in Frame 1, halfway in Frame 2, to right beside the door in Frame 3">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">3-Frame Animation: Keep the Door Still, Move ONLY the Ball!</text>
                    <g transform="translate(22,44)">
                      <rect width="154" height="132" rx="9" fill="#EFF6FF" stroke="#3B82F6" stroke-width="2"/>
                      <text x="77" y="19" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="800">Frame 1 · Start</text>
                      <line x1="10" y1="108" x2="144" y2="108" stroke="#64748B" stroke-width="2.5"/>
                      <rect x="114" y="42" width="26" height="66" rx="2" fill="#B45309" stroke="#78350F" stroke-width="1.8"/>
                      <circle cx="120" cy="76" r="2.5" fill="#FDE68A"/>
                      <circle cx="30" cy="94" r="13" fill="#EF4444" stroke="#991B1B" stroke-width="1.8"/>
                      <text x="77" y="124" text-anchor="middle" fill="#334155" font-size="10">Ball far from door</text>
                    </g>
                    <g transform="translate(193,44)">
                      <rect width="154" height="132" rx="9" fill="#EFF6FF" stroke="#3B82F6" stroke-width="2"/>
                      <text x="77" y="19" text-anchor="middle" fill="#1D4ED8" font-size="12" font-weight="800">Frame 2 · Middle</text>
                      <line x1="10" y1="108" x2="144" y2="108" stroke="#64748B" stroke-width="2.5"/>
                      <rect x="114" y="42" width="26" height="66" rx="2" fill="#B45309" stroke="#78350F" stroke-width="1.8"/>
                      <circle cx="120" cy="76" r="2.5" fill="#FDE68A"/>
                      <line x1="34" y1="94" x2="54" y2="94" stroke="#F87171" stroke-width="2" stroke-dasharray="4 3"/>
                      <circle cx="68" cy="94" r="13" fill="#EF4444" stroke="#991B1B" stroke-width="1.8"/>
                      <text x="77" y="124" text-anchor="middle" fill="#334155" font-size="10">Ball halfway there</text>
                    </g>
                    <g transform="translate(364,44)">
                      <rect width="154" height="132" rx="9" fill="#ECFDF5" stroke="#10B981" stroke-width="2"/>
                      <text x="77" y="19" text-anchor="middle" fill="#047857" font-size="12" font-weight="800">Frame 3 · Finish</text>
                      <line x1="10" y1="108" x2="144" y2="108" stroke="#64748B" stroke-width="2.5"/>
                      <rect x="114" y="42" width="26" height="66" rx="2" fill="#B45309" stroke="#78350F" stroke-width="1.8"/>
                      <circle cx="120" cy="76" r="2.5" fill="#FDE68A"/>
                      <line x1="68" y1="94" x2="86" y2="94" stroke="#F87171" stroke-width="2" stroke-dasharray="4 3"/>
                      <circle cx="100" cy="94" r="13" fill="#EF4444" stroke="#991B1B" stroke-width="1.8"/>
                      <text x="77" y="124" text-anchor="middle" fill="#065F46" font-size="10" font-weight="700">Ball reaches door!</text>
                    </g>
                    <text x="270" y="200" text-anchor="middle" fill="#475569" font-size="11.5" font-weight="600">Test with a partner: shuffle the 3 frames — can they put them in order and explain the motion?</text>
                    </svg>
                    """,
                DiagramCaption: "The brown door stays locked in the exact same spot across all three frames so the eye follows the red ball rolling towards it.",
                KeyRuleLabel: "Steady background rule",
                KeyRuleFormula: "Keep background objects in the SAME place · Move ONLY the moving object step by step",
                KeyRuleNote: "Testing your shuffled frames with a fresh viewer quickly shows whether your motion is easy to follow.",
                ExamplePrompt: "You want to animate a red ball rolling across a hallway towards a closed door in three frames, then test it with a partner. How should each frame look?",
                Steps:
                [
                    new("Frame 1 — Set the scene", "Draw the closed door on the right and place the red ball far away on the left so the viewer sees where the journey begins."),
                    new("Frame 2 — Show the middle step", "Keep the door in the exact same spot and draw the ball halfway across the floor."),
                    new("Frame 3 — Finish & test with a partner", "Draw the ball arriving right beside the door, then ask a partner to sort the shuffled pictures and describe what happened.")
                ],
                CommonPitfall: "Shifting the door or changing background colours in every frame makes the whole room jump around and hides the ball's movement!",
                Questions:
                [
                    new("In a rolling-ball animation, what should stay in the EXACT same position in Frames 1, 2, and 3?",
                        ["The background floor and closed door", "The rolling ball", "The frame numbers only", "Nothing — move everything each frame"], 0,
                        "A steady background anchors the viewer's eyes so the ball's movement stands out clearly."),
                    new("What is the job of Frame 2 (the middle frame) in our three-frame story?",
                        ["To erase the door", "To show the ball partway along its journey, connecting start and finish smoothly", "To introduce a brand-new unrelated character", "To stay completely blank"], 1,
                        "An intermediate position bridges the start and destination so the motion looks like rolling rather than teleporting."),
                    new("Why is asking a partner to sort your shuffled frames a great test?",
                        ["Because partners always guess correctly", "Because it makes the drawings dry faster", "Because a fresh viewer reveals whether your movement and order truly make sense", "Because you do not have to draw Frame 3"], 2,
                        "Someone seeing the frames for the first time spots jumps or confusing changes that the artist might overlook."),
                    new("When you play your animation, the ball looks like it suddenly teleports across the room instead of rolling. What is the best fix?",
                        ["Delete Frame 1 completely", "Change the door into a tree", "Rename the computer", "Add an extra frame showing the ball partway between those two positions"], 3,
                        "Inserting an in-between frame fills the gap so the ball moves smoothly across the screen."),
                    new("In Frame 1 of the ball-rolling story, where should the ball be drawn?",
                        ["Far from the closed door so the viewer sees its starting position", "Already touching the door handle", "Hidden behind the frame border", "On top of the ceiling"], 0,
                        "Frame 1 sets up the starting distance between the ball and its destination."),
                    new("What happens if you accidentally move the door to a different place in Frame 2?",
                        ["The animation looks even smoother", "The background jumps around, making it much harder to tell what is actually moving", "The ball rolls twice as fast", "The file becomes smaller"], 1,
                        "Moving background objects distracts the eye and breaks the illusion of smooth motion."),
                    new("What result from your partner test proves your three-frame picture story worked well?",
                        ["Your partner likes the shade of red", "Every frame looks completely identical", "Your partner puts the frames in order 1–2–3 and clearly describes the ball rolling to the door", "Your partner invents a different ending"], 2,
                        "Correct ordering and an accurate description confirm that your visual story communicated the movement clearly."),
                    new("Where should the ball appear in Frame 3 to complete the action?",
                        ["Back at the far left", "Still in the exact same spot as Frame 1", "Halfway across", "Right beside the closed door at the end of its roll"], 3,
                        "Showing the ball reaching the door gives the three-frame story a clear, satisfying ending."),
                    new("Why is numbering your frames 1, 2, and 3 helpful when preparing an animation?",
                        ["It keeps the frames in their intended sequence when you load them into a slideshow or animation tool", "It makes the ball rounder", "It automatically adds music", "It stops the door from opening"], 0,
                        "Numbered labels make sure frames play in the exact order you planned."),
                    new("If you want to animate a paper boat sailing across a pond, what should stay steady while the boat moves?",
                        ["The boat's position", "The pond shoreline, grass, and sky in the background", "Only the boat's colour", "Nothing at all"], 1,
                        "Keeping the pond, grass, and sky steady lets the viewer clearly see the paper boat gliding across the water.")
                ])
        ]);
}
