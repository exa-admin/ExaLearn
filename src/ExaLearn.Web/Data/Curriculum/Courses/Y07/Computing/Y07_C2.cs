namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y07_C2
{
    public static TopicSpec Topic => new(
        SubjectCode: "COMP", YearGroup: 7, Code: "Y7-C2",
        Title: "Inside a digital camera", DisplayOrder: 2,
        Lessons:
        [
            new LessonSpec(
                Code: "2.1",
                Title: "Estimate an uncompressed bitmap",
                SpecRef: "ExaLearn · Year 7 Computing · Bitmap storage",
                ConceptSummary: "A bitmap represents an image as a grid of pixels. A fixed number of bits is allocated to each pixel in this model. Image dimensions set the pixel count, while colour depth sets the number of bits for each pixel. Real image files can also contain metadata or compression. First multiply width by height if the question gives dimensions. Each of 12 pixels needs 2 bits. The uncompressed pixel data use 24 bits.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Each of 12 pixels needs 2 bits. The uncompressed pixel data use 24 bits.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">pixel-data bits = pixel count × bits per</text>
                    <text x="178" y="98" fill="#182845" font-size="13">pixel</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Each of 12 pixels needs 2 bits. The</text>
                    <text x="178" y="149" fill="#182845" font-size="13">uncompressed pixel data use 24 bits.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">24</text>
                    </svg>
                    """,
                DiagramCaption: "Each of 12 pixels needs 2 bits. The uncompressed pixel data use 24 bits.",
                KeyRuleLabel: "Bitmap storage",
                KeyRuleFormula: "pixel-data bits = pixel count × bits per pixel",
                KeyRuleNote: "First multiply width by height if the question gives dimensions.",
                ExamplePrompt: "A bitmap has 12 pixels at 2 bits per pixel. Ignoring metadata, how many bits are used?",
                Steps:
                [
                    new("Identify the quantities", "A bitmap has 12 pixels at 2 bits per pixel. Ignoring metadata, how many bits are used?"),
                    new("Choose a rule", "pixel-data bits = pixel count × bits per pixel. First multiply width by height if the question gives dimensions."),
                    new("Calculate and interpret", "Each of 12 pixels needs 2 bits. The uncompressed pixel data use 24 bits.")
                ],
                CommonPitfall: "Bits and bytes differ by a factor of eight. Read the unit requested before answering.",
                Questions:
                [
                    new("How many pixels in a 4 by 6 image?",
                        ["24", "10", "12", "46"], 0,
                        "Four columns and six rows contain twenty-four individual positions."),
                    new("A bitmap has 24 pixels at 1 bits per pixel. Ignoring metadata, how many bits are used?",
                        ["25", "1", "26", "24"], 3,
                        "Each of 24 pixels needs 1 bits. The uncompressed pixel data use 24 bits."),
                    new("A bitmap has 32 pixels at 4 bits per pixel. Ignoring metadata, how many bits are used?",
                        ["36", "32", "128", "28"], 2,
                        "Each of 32 pixels needs 4 bits. The uncompressed pixel data use 128 bits."),
                    new("With two bits per pixel, how many distinct bit patterns exist?",
                        ["16", "4", "2", "8"], 1,
                        "The patterns are 00, 01, 10 and 11."),
                    new("The pixel data occupy 96 bits. At 4 bits per pixel, how many pixels are represented?",
                        ["24", "92", "100", "384"], 0,
                        "Divide all 96 pixel bits by 4 bits per pixel to count 24 pixels."),
                    new("A bitmap has 15 pixels at 8 bits per pixel. Ignoring metadata, how many bits are used?",
                        ["15", "8", "121", "120"], 3,
                        "Each of 15 pixels needs 8 bits. The uncompressed pixel data use 120 bits."),
                    new("What can more pixels represent at the same physical display size?",
                        ["A guaranteed smaller file", "A faster processor", "Finer spatial detail", "A louder sound"], 2,
                        "More positions can describe smaller features of the picture."),
                    new("The pixel data occupy 48 bits. At 2 bits per pixel, how many pixels are represented?",
                        ["2", "24", "96", "48"], 1,
                        "Divide all 48 pixel bits by 2 bits per pixel to count 24 pixels."),
                    new("A bitmap has 64 pixels at 2 bits per pixel. Ignoring metadata, how many bits are used?",
                        ["128", "64", "2", "129"], 0,
                        "Each of 64 pixels needs 2 bits. The uncompressed pixel data use 128 bits."),
                    new("The pixel data occupy 64 bits. At 8 bits per pixel, how many pixels are represented?",
                        ["56", "72", "512", "8"], 3,
                        "Divide all 64 pixel bits by 8 bits per pixel to count 8 pixels.")
                ]),
            new LessonSpec(
                Code: "2.2",
                Title: "Trace an image through a computer system",
                SpecRef: "ExaLearn · Year 7 Computing · Computational thinking",
                ConceptSummary: "A camera system receives light at a sensor, processes numerical data, stores images and presents a result to its user. A single device can contain all four roles. Describe a component by the operation it performs during the particular task. Follow a photograph from the scene to the preview screen and later retrieval. For each change, identify which system role explains it most directly.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Computational thinking. Describe the role performed at each stage of the data journey.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Input</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The sensor supplies measurements of</text>
                    <text x="178" y="98" fill="#182845" font-size="13">incoming light.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Processing</text>
                    <text x="178" y="132" fill="#182845" font-size="13">The processor applies a colour</text>
                    <text x="178" y="149" fill="#182845" font-size="13">adjustment to the pixel values.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Storage</text>
                    <text x="178" y="183" fill="#182845" font-size="13">The image is saved on a memory card for</text>
                    <text x="178" y="200" fill="#182845" font-size="13">later use.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Output</text>
                    <text x="178" y="234" fill="#182845" font-size="13">The screen displays a preview for the</text>
                    <text x="178" y="251" fill="#182845" font-size="13">photographer.</text>
                    </svg>
                    """,
                DiagramCaption: "Computational thinking. Describe the role performed at each stage of the data journey.",
                KeyRuleLabel: "Computational thinking",
                KeyRuleFormula: "Describe the role performed at each stage of the data journey.",
                KeyRuleNote: "Follow a photograph from the scene to the preview screen and later retrieval. For each change, identify which system role explains it most directly.",
                ExamplePrompt: "Follow a photograph from the scene to the preview screen and later retrieval. For each change, identify which system role explains it most directly.",
                Steps:
                [
                    new("Input", "The sensor supplies measurements of incoming light. Sensor readings bring information about the outside world into the device."),
                    new("Processing", "The processor applies a colour adjustment to the pixel values. A calculation transforms input data according to programmed instructions."),
                    new("Storage", "The image is saved on a memory card for later use. Non-volatile storage can hold data when the device is switched off."),
                    new("Output", "The screen displays a preview for the photographer. The display converts image data into visible output.")
                ],
                CommonPitfall: "The same physical device can contain components with different roles.",
                Questions:
                [
                    new("Which role obtains a measurement from the scene?",
                        ["Processing", "Storage", "Output", "Input"], 3,
                        "Sensor readings bring information about the outside world into the device."),
                    new("Which role changes existing values according to instructions?",
                        ["Storage", "Output", "Input", "Processing"], 3,
                        "A calculation transforms input data according to programmed instructions."),
                    new("Which role preserves the photograph after power is removed?",
                        ["Output", "Input", "Processing", "Storage"], 3,
                        "Non-volatile storage can hold data when the device is switched off."),
                    new("Which role presents the result to a person?",
                        ["Input", "Processing", "Storage", "Output"], 3,
                        "The display converts image data into visible output."),
                    new("What happens to unsaved working data held only in ordinary RAM when power is lost?",
                        ["It becomes a photograph", "It moves automatically to paper", "It doubles", "It is generally lost"], 3,
                        "Ordinary RAM is volatile and requires power to retain its contents."),
                    new("Which action introduces new data into the system?",
                        ["The image is saved on a memory card for later use.", "The screen displays a preview for the photographer.", "The sensor supplies measurements of incoming light.", "The processor applies a colour adjustment to the pixel values."], 2,
                        "Sensor readings bring information about the outside world into the device. The sensor supplies measurements of incoming light."),
                    new("Which action calculates a new version of the image?",
                        ["The screen displays a preview for the photographer.", "The sensor supplies measurements of incoming light.", "The processor applies a colour adjustment to the pixel values.", "The image is saved on a memory card for later use."], 2,
                        "A calculation transforms input data according to programmed instructions. The processor applies a colour adjustment to the pixel values."),
                    new("Which action would let the image be retrieved next week?",
                        ["The sensor supplies measurements of incoming light.", "The processor applies a colour adjustment to the pixel values.", "The image is saved on a memory card for later use.", "The screen displays a preview for the photographer."], 2,
                        "Non-volatile storage can hold data when the device is switched off. The image is saved on a memory card for later use."),
                    new("Which action makes stored pixel values visible to the user?",
                        ["The processor applies a colour adjustment to the pixel values.", "The image is saved on a memory card for later use.", "The screen displays a preview for the photographer.", "The sensor supplies measurements of incoming light."], 2,
                        "The display converts image data into visible output. The screen displays a preview for the photographer."),
                    new("Why can a touchscreen have two roles?",
                        ["It always stores every image", "It replaces every processor", "It displays information and senses a touch", "It has two colours"], 2,
                        "The display provides output while the touch sensor provides input.")
                ]),
            new LessonSpec(
                Code: "2.3",
                Title: "Encode a badge as a black-and-white bitmap",
                SpecRef: "ExaLearn · Year 7 Computing · Project brief",
                ConceptSummary: "A simple bitmap format needs a shared agreement about dimensions, reading order and which colour each bit represents. A decoder can then reconstruct the picture without seeing the original drawing. Preserve leading zeros because they occupy real pixel positions. Draw a 4-column, 3-row badge. Use 1 for black and 0 for white. Encode the top row as 0110, the middle as 1001 and the bottom as 1111. Give the bit stream and decoding rules to a partner and compare the reconstructed image.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 218" class="diagram-svg" role="img" aria-label="Specify width, height, row order and colour mapping alongside the pixel data.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Project decision</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked version</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Specify dimensions</text>
                    <text x="178" y="81" fill="#182845" font-size="13">The decoder starts a new row after four</text>
                    <text x="178" y="98" fill="#182845" font-size="13">bits.</text>
                    <rect x="4" y="113" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Map the colours</text>
                    <text x="178" y="132" fill="#182845" font-size="13">A 1 means black and a 0 means white.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Serialise the rows</text>
                    <text x="178" y="166" fill="#182845" font-size="13">The complete stream is 011010011111.</text>
                    <rect x="4" y="181" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Check the</text>
                    <text x="14" y="217" fill="#182845" font-size="13">reconstruction</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The second row decodes to black, white,</text>
                    <text x="178" y="217" fill="#182845" font-size="13">white, black.</text>
                    </svg>
                    """,
                DiagramCaption: "Specify width, height, row order and colour mapping alongside the pixel data.",
                KeyRuleLabel: "Project brief",
                KeyRuleFormula: "Specify width, height, row order and colour mapping alongside the pixel data.",
                KeyRuleNote: "Specify width, height, row order and colour mapping alongside the pixel data.",
                ExamplePrompt: "Draw a 4-column, 3-row badge. Use 1 for black and 0 for white. Encode the top row as 0110, the middle as 1001 and the bottom as 1111. Give the bit stream and decoding rules to a partner and compare the reconstructed image.",
                Steps:
                [
                    new("Specify dimensions", "The decoder starts a new row after four bits. Width determines the number of pixel positions before the next row."),
                    new("Map the colours", "A 1 means black and a 0 means white. Both sides must agree on which bit represents which colour."),
                    new("Serialise the rows", "The complete stream is 011010011111. Row-major encoding reads across each row in the agreed order."),
                    new("Check the reconstruction", "The second row decodes to black, white, white, black. A round trip reveals disagreements about order or colour mapping.")
                ],
                CommonPitfall: "Removing zeros at the start of a row changes the positions of later pixels.",
                Questions:
                [
                    new("A partner draws a long line of twelve squares instead of a badge. Which decision fits?",
                        ["Serialise the rows", "Check the reconstruction", "Specify dimensions", "Map the colours"], 2,
                        "Width determines the number of pixel positions before the next row."),
                    new("The reconstructed badge has its colours reversed. Which decision fits?",
                        ["Check the reconstruction", "Specify dimensions", "Map the colours", "Serialise the rows"], 2,
                        "Both sides must agree on which bit represents which colour."),
                    new("You join the three rows from top to bottom with no gaps. Which decision fits?",
                        ["Specify dimensions", "Map the colours", "Serialise the rows", "Check the reconstruction"], 2,
                        "Row-major encoding reads across each row in the agreed order."),
                    new("You compare the partner’s middle row with the original. Which decision fits?",
                        ["Map the colours", "Serialise the rows", "Check the reconstruction", "Specify dimensions"], 2,
                        "A round trip reveals disagreements about order or colour mapping."),
                    new("How many pixel-data bits does this particular badge use?",
                        ["4", "24", "12", "3"], 2,
                        "Four columns times three rows gives twelve single-bit pixels, excluding metadata."),
                    new("Which case note controls where row breaks occur?",
                        ["The second row decodes to black, white, white, black.", "The decoder starts a new row after four bits.", "A 1 means black and a 0 means white.", "The complete stream is 011010011111."], 1,
                        "Width determines the number of pixel positions before the next row. The decoder starts a new row after four bits."),
                    new("Which case note defines how a single bit appears?",
                        ["The decoder starts a new row after four bits.", "A 1 means black and a 0 means white.", "The complete stream is 011010011111.", "The second row decodes to black, white, white, black."], 1,
                        "Both sides must agree on which bit represents which colour. A 1 means black and a 0 means white."),
                    new("Which case note places every pixel in transmission order?",
                        ["A 1 means black and a 0 means white.", "The complete stream is 011010011111.", "The second row decodes to black, white, white, black.", "The decoder starts a new row after four bits."], 1,
                        "Row-major encoding reads across each row in the agreed order. The complete stream is 011010011111."),
                    new("Which case note checks actual decoded pixels?",
                        ["The complete stream is 011010011111.", "The second row decodes to black, white, white, black.", "The decoder starts a new row after four bits.", "A 1 means black and a 0 means white."], 1,
                        "A round trip reveals disagreements about order or colour mapping. The second row decodes to black, white, white, black."),
                    new("What happens if only the first bit flips from 0 to 1?",
                        ["The width becomes five", "The top-left pixel becomes black", "Every pixel changes", "The image gains a row"], 1,
                        "With fixed dimensions and order, one changed pixel bit affects its own position.")
                ])
        ]);
}
