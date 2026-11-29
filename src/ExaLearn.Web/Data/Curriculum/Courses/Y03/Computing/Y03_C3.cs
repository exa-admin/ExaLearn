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
                SpecRef: "ExaLearn · Year 3 Computing · Frame timing",
                ConceptSummary: "A digital animation displays still frames in order. On a simple storyboard you can say how long each frame stays on screen. Holding the same picture longer increases the running time even though the number of pictures stays fixed. This rule assumes every frame in the sequence is shown for the same length of time. There are 4 pictures and each stays for 2 seconds. Their combined time is 8 seconds.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="There are 4 pictures and each stays for 2 seconds. Their combined time is 8 seconds.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">play time = frame count × seconds per</text>
                    <text x="178" y="98" fill="#182845" font-size="13">frame</text>
                    <rect x="4" y="113" width="492" height="66" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">There are 4 pictures and each stays for</text>
                    <text x="178" y="149" fill="#182845" font-size="13">2 seconds. Their combined time is 8</text>
                    <text x="178" y="166" fill="#182845" font-size="13">seconds.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="200" fill="#182845" font-size="13">8</text>
                    </svg>
                    """,
                DiagramCaption: "There are 4 pictures and each stays for 2 seconds. Their combined time is 8 seconds.",
                KeyRuleLabel: "Frame timing",
                KeyRuleFormula: "play time = frame count × seconds per frame",
                KeyRuleNote: "This rule assumes every frame in the sequence is shown for the same length of time.",
                ExamplePrompt: "A story holds each of 4 pictures for 2 seconds. How long does it play in seconds?",
                Steps:
                [
                    new("Identify the quantities", "A story holds each of 4 pictures for 2 seconds. How long does it play in seconds?"),
                    new("Choose a rule", "play time = frame count × seconds per frame. This rule assumes every frame in the sequence is shown for the same length of time."),
                    new("Calculate and interpret", "There are 4 pictures and each stays for 2 seconds. Their combined time is 8 seconds.")
                ],
                CommonPitfall: "Frame number tells you the order rather than how many seconds it lasts.",
                Questions:
                [
                    new("What makes a moving character look smooth?",
                        ["Small changes between successive frames", "Every frame in a random order", "Hiding every other picture", "Changing the file name"], 0,
                        "Small changes let the eye follow the character from position to position."),
                    new("A story holds each of 3 pictures for 5 seconds. How long does it play in seconds?",
                        ["2", "8", "3", "15"], 3,
                        "There are 3 pictures and each stays for 5 seconds. Their combined time is 15 seconds."),
                    new("A story holds each of 6 pictures for 2 seconds. How long does it play in seconds?",
                        ["8", "6", "12", "4"], 2,
                        "There are 6 pictures and each stays for 2 seconds. Their combined time is 12 seconds."),
                    new("Which tool plans the story before making it?",
                        ["Bin", "Storyboard", "Password box", "Volume button"], 1,
                        "A storyboard records the planned pictures and their order."),
                    new("The story lasts 12 seconds. Each picture stays for 3 seconds. How many pictures does it show?",
                        ["4", "12", "3", "5"], 0,
                        "Count how many 3-second slots fit into 12 seconds. The story shows 4 pictures."),
                    new("A story holds each of 8 pictures for 1 seconds. How long does it play in seconds?",
                        ["9", "1", "10", "8"], 3,
                        "There are 8 pictures and each stays for 1 seconds. Their combined time is 8 seconds."),
                    new("What should you change to pause on the last picture?",
                        ["The screen width", "The author name", "Its display time", "All previous file names"], 2,
                        "A longer display time holds that particular frame on screen."),
                    new("The story lasts 18 seconds. Each picture stays for 2 seconds. How many pictures does it show?",
                        ["36", "9", "16", "20"], 1,
                        "Count how many 2-second slots fit into 18 seconds. The story shows 9 pictures."),
                    new("A story holds each of 5 pictures for 4 seconds. How long does it play in seconds?",
                        ["20", "9", "5", "4"], 0,
                        "There are 5 pictures and each stays for 4 seconds. Their combined time is 20 seconds."),
                    new("The story lasts 20 seconds. Each picture stays for 5 seconds. How many pictures does it show?",
                        ["25", "100", "20", "4"], 3,
                        "Count how many 5-second slots fit into 20 seconds. The story shows 4 pictures.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Organise the files for a picture story",
                SpecRef: "ExaLearn · Year 3 Computing · Computational thinking",
                ConceptSummary: "Saving a picture and finding it again are different tasks. A group can agree on names and folders before collecting drawings and sound clips. Keeping an original lets a class try changes without losing its earlier work. Imagine your group is preparing three scenes about a lost kite. Choose actions that will help the next person locate the right picture, keep an original and decide what may be shared.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Computational thinking. Save with a clear name, organise by purpose and check sharing permission.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Name clearly</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Save the picture as scene-02-kite.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Group files</text>
                    <text x="178" y="115" fill="#182845" font-size="13">Place the recordings in a folder called</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Sounds.</text>
                    <rect x="4" y="147" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Keep an original</text>
                    <text x="178" y="166" fill="#182845" font-size="13">Make a copy before changing the sky</text>
                    <text x="178" y="183" fill="#182845" font-size="13">colour.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Check permission</text>
                    <text x="178" y="217" fill="#182845" font-size="13">Ask before sharing a classmate’s</text>
                    <text x="178" y="234" fill="#182845" font-size="13">recorded voice.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Save with a clear name, organise by purpose and check sharing permission.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Save with a clear name, organise by purpose and check sharing permission.",
                KeyRuleNote: "Imagine your group is preparing three scenes about a lost kite. Choose actions that will help the next person locate the right picture, keep an original and decide what may be shared.",
                ExamplePrompt: "Imagine your group is preparing three scenes about a lost kite. Choose actions that will help the next person locate the right picture, keep an original and decide what may be shared.",
                Steps:
                [
                    new("Name clearly", "Save the picture as scene-02-kite. The name records both the scene order and the content."),
                    new("Group files", "Place the recordings in a folder called Sounds. A named folder groups files with the same role in a familiar place."),
                    new("Keep an original", "Make a copy before changing the sky colour. Editing the copy leaves the original available for comparison."),
                    new("Check permission", "Ask before sharing a classmate’s recorded voice. Someone else’s voice is personal and permission to record may differ from permission to publish.")
                ],
                CommonPitfall: "Copying a file and moving a file do different things to the original location.",
                Questions:
                [
                    new("Which action helps someone identify a particular scene from its name?",
                        ["Group files", "Keep an original", "Check permission", "Name clearly"], 3,
                        "The name records both the scene order and the content."),
                    new("Which action keeps the project’s audio files together?",
                        ["Keep an original", "Check permission", "Name clearly", "Group files"], 3,
                        "A named folder groups files with the same role in a familiar place."),
                    new("Which action lets you compare a new version with the old one?",
                        ["Check permission", "Name clearly", "Group files", "Keep an original"], 3,
                        "Editing the copy leaves the original available for comparison."),
                    new("Which action respects the person whose voice is in the story?",
                        ["Name clearly", "Group files", "Keep an original", "Check permission"], 3,
                        "Someone else’s voice is personal and permission to record may differ from permission to publish."),
                    new("Which name helps order frames?",
                        ["new-new", "thing", "latestmaybe", "scene-03-bridge"], 3,
                        "A scene number and description help a group put the pictures in order."),
                    new("Which instruction distinguishes a kite picture from several files called image?",
                        ["Make a copy before changing the sky colour.", "Ask before sharing a classmate’s recorded voice.", "Save the picture as scene-02-kite.", "Place the recordings in a folder called Sounds."], 2,
                        "The name records both the scene order and the content. Save the picture as scene-02-kite."),
                    new("Which step would reduce searching among unrelated drawings?",
                        ["Ask before sharing a classmate’s recorded voice.", "Save the picture as scene-02-kite.", "Place the recordings in a folder called Sounds.", "Make a copy before changing the sky colour."], 2,
                        "A named folder groups files with the same role in a familiar place. Place the recordings in a folder called Sounds."),
                    new("Which step protects the starting drawing during an experiment?",
                        ["Save the picture as scene-02-kite.", "Place the recordings in a folder called Sounds.", "Make a copy before changing the sky colour.", "Ask before sharing a classmate’s recorded voice."], 2,
                        "Editing the copy leaves the original available for comparison. Make a copy before changing the sky colour."),
                    new("Which step should come before publishing a recognisable recording?",
                        ["Place the recordings in a folder called Sounds.", "Make a copy before changing the sky colour.", "Ask before sharing a classmate’s recorded voice.", "Save the picture as scene-02-kite."], 2,
                        "Someone else’s voice is personal and permission to record may differ from permission to publish. Ask before sharing a classmate’s recorded voice."),
                    new("How can you check the final export?",
                        ["Rename the computer", "Trust the file size alone", "Play it from start to finish", "Count the folders only"], 2,
                        "Playback checks that pictures and sound actually appear in the intended order.")
                ]),
            new LessonSpec(
                Code: "3.3",
                Title: "Make and test a three-frame picture story",
                SpecRef: "ExaLearn · Year 3 Computing · Project brief",
                ConceptSummary: "An animation needs a clear change from one frame to the next. You can plan it with three boxes on paper or with three drawings in a slide tool. A useful test is whether somebody else can put the drawings in order and describe what moved. Make three pictures of a ball rolling towards a door. Keep the door still, move the ball to a new position each time and label the pictures 1, 2 and 3. Give the pictures to a partner to put in order.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 235" class="diagram-svg" role="img" aria-label="Change the moving object a little in each frame and keep the background steady.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Set the scene</text>
                    <text x="178" y="81" fill="#182845" font-size="13">Frame 1 shows the ball far from a closed</text>
                    <text x="178" y="98" fill="#182845" font-size="13">door.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Show the change</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Frame 2 shows the ball halfway to the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">same door.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Finish the action</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Frame 3 shows the ball beside the door.</text>
                    <rect x="4" y="198" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="217" fill="#182845" font-size="13">Test the sequence</text>
                    <text x="178" y="217" fill="#182845" font-size="13">A partner sorts the pictures and</text>
                    <text x="178" y="234" fill="#182845" font-size="13">describes the movement.</text>
                    </svg>
                    """,
                DiagramCaption: "Change the moving object a little in each frame and keep the background steady.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "Change the moving object a little in each frame and keep the background steady.",
                KeyRuleNote: "Change the moving object a little in each frame and keep the background steady.",
                ExamplePrompt: "Make three pictures of a ball rolling towards a door. Keep the door still, move the ball to a new position each time and label the pictures 1, 2 and 3. Give the pictures to a partner to put in order.",
                Steps:
                [
                    new("Set the scene", "Frame 1 shows the ball far from a closed door. The first frame introduces the objects and their relationship."),
                    new("Show the change", "Frame 2 shows the ball halfway to the same door. An intermediate position helps the viewer follow the movement."),
                    new("Finish the action", "Frame 3 shows the ball beside the door. A final frame at the destination completes the action."),
                    new("Test the sequence", "A partner sorts the pictures and describes the movement. An independent viewer can reveal an unclear order.")
                ],
                CommonPitfall: "Moving the door as well as the ball makes the intended motion harder to recognise.",
                Questions:
                [
                    new("Your partner needs to know where the ball starts. Which project decision fits?",
                        ["Finish the action", "Test the sequence", "Set the scene", "Show the change"], 2,
                        "The first frame introduces the objects and their relationship."),
                    new("Your middle frame needs to connect start and finish. Which project decision fits?",
                        ["Test the sequence", "Set the scene", "Show the change", "Finish the action"], 2,
                        "An intermediate position helps the viewer follow the movement."),
                    new("Your story needs a visible end point. Which project decision fits?",
                        ["Set the scene", "Show the change", "Finish the action", "Test the sequence"], 2,
                        "A final frame at the destination completes the action."),
                    new("You want to know whether the order makes sense to another person. Which project decision fits?",
                        ["Show the change", "Finish the action", "Test the sequence", "Set the scene"], 2,
                        "An independent viewer can reveal an unclear order."),
                    new("Which edit would best clarify movement that looks like a sudden jump?",
                        ["Delete the first picture", "Rename the door", "Add a frame with the ball between its positions", "Change every background colour"], 2,
                        "An intermediate position makes the movement easier to follow."),
                    new("Which case note establishes the starting position?",
                        ["A partner sorts the pictures and describes the movement.", "Frame 1 shows the ball far from a closed door.", "Frame 2 shows the ball halfway to the same door.", "Frame 3 shows the ball beside the door."], 1,
                        "The first frame introduces the objects and their relationship. Frame 1 shows the ball far from a closed door."),
                    new("Which case note places the ball along its route?",
                        ["Frame 1 shows the ball far from a closed door.", "Frame 2 shows the ball halfway to the same door.", "Frame 3 shows the ball beside the door.", "A partner sorts the pictures and describes the movement."], 1,
                        "An intermediate position helps the viewer follow the movement. Frame 2 shows the ball halfway to the same door."),
                    new("Which case note shows the promised destination?",
                        ["Frame 2 shows the ball halfway to the same door.", "Frame 3 shows the ball beside the door.", "A partner sorts the pictures and describes the movement.", "Frame 1 shows the ball far from a closed door."], 1,
                        "A final frame at the destination completes the action. Frame 3 shows the ball beside the door."),
                    new("Which case note collects feedback from an audience?",
                        ["Frame 3 shows the ball beside the door.", "A partner sorts the pictures and describes the movement.", "Frame 1 shows the ball far from a closed door.", "Frame 2 shows the ball halfway to the same door."], 1,
                        "An independent viewer can reveal an unclear order. A partner sorts the pictures and describes the movement."),
                    new("What result would show the story was understood?",
                        ["The artist likes the colours", "A viewer orders the frames and explains the movement", "The file has the longest name", "Every picture is identical"], 1,
                        "The viewer’s ordering and explanation test the purpose of the sequence.")
                ])
        ]);
}
