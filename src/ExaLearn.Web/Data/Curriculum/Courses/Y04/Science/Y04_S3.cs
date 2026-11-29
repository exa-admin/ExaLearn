namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y04_S3
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 4, Code: "Y4-S3",
        Title: "Sound and vibrations", DisplayOrder: 3,
        Lessons:
    [
        new LessonSpec(
            Code: "3.1",
            Title: "See the difference between high and low pitch",
            SpecRef: "National Curriculum KS2 · Year 4 · Sound",
            ConceptSummary: """
                Pluck a ruler that sticks out over a desk edge. Its free end moves back and forth. This repeated movement is a vibration. It makes the air beside it vibrate too. Vibrations travel through the air to your ear, and you hear a sound.

                Pitch describes how high or low a note sounds. More vibrations in the same time give a higher pitch. In the model, each complete up-and-down pattern stands for one vibration. Compare equal stretches of time. The drawing slows the motion down so you can count it.
                """,
            DiagramSvg: PitchTrace,
            DiagramCaption: "Change the vibration rate. Play the slowed-down movement and count the cycles across the same time window.",
            KeyRuleLabel: "Pitch",
            KeyRuleFormula: "Faster vibrations → higher pitch",
            KeyRuleNote: "Count complete vibrations over the same length of time.",
            ExamplePrompt: "One string vibrates four times while another vibrates eight times in the same time. Which note is higher?",
            Steps:
            [
                new("Step 1 · Use equal times", "Compare both strings over the same interval."),
                new("Step 2 · Count the vibrations", "Eight complete vibrations is more than four."),
                new("Step 3 · Predict the pitch", "The faster string makes the higher note.")
            ],
            CommonPitfall: "High pitch and high volume describe different things. A tiny whistle can make a quiet, high note.",
            Questions:
            [
                new("What makes a ruler produce sound when plucked?", ["Its vibration", "Its colour", "The numbers printed on it", "Its shadow"], 0,
                    "The ruler moves back and forth and sets the air vibrating."),
                new("What does pitch describe?", ["How loud a note sounds", "How high or low a note sounds", "How long a note lasts", "The distance to the ear"], 1,
                    "Pitch describes the highness or lowness of a sound."),
                new("What usually happens to pitch if an object vibrates faster?", ["It falls", "It always vanishes", "It rises", "It becomes a distance"], 2,
                    "More vibrations each second give a higher pitch."),
                new("What carries sound between a vibrating bell and a nearby ear?", ["A stream of light", "Pieces of bell metal", "A magnetic pull", "Vibrations in air"], 3,
                    "Air carries the disturbance from the vibrating bell to the ear."),
                new("Two strings vibrate for the same time. Which makes the lower note?", ["The one with fewer vibrations", "The one with more vibrations", "The one nearer the listener always", "The one drawn in red"], 0,
                    "Fewer cycles in the same time mean a slower vibration and lower pitch."),
                new("Why compare traces over equal time intervals?", ["To give them matching colours", "To compare vibration rates fairly", "To make both notes equally loud", "To remove all vibration"], 1,
                    "Cycle counts only show relative rates when the time intervals match."),
                new("A flute plays a high note very softly. Which description fits?", ["Slow vibrations with large movement", "No vibrations", "Fast vibrations with small movement", "Movement without any pitch"], 2,
                    "Vibration rate sets pitch while the size of the vibration affects loudness."),
                new("A trace repeats twice in one second. Another repeats six times in one second. Which has higher pitch?", ["The two-repeat trace", "Both have the same pitch", "The longer printed label", "The six-repeat trace"], 3,
                    "Six repeats in the same second is a faster vibration."),
                new("A trace shows four cycles in two seconds. Another shows four in one second. Which is faster?", ["Four in one second", "Four in two seconds", "Both because four equals four", "Neither trace has a rate"], 0,
                    "Four cycles in less time means more vibrations each second."),
                new("Why does stopping the movement of a ringing triangle stop its sound?", ["The metal loses its mass", "The source stops sending vibrations into the air", "The air stops existing", "Your ear stops working"], 1,
                    "Damping the vibrating metal removes the source of the sound.")
            ],
            ModelKey: "y4-sound-pitch"),
        new LessonSpec(
            Code: "3.2",
            Title: "See what changes when a sound gets louder",
            SpecRef: "National Curriculum KS2 · Year 4 · Sound",
            ConceptSummary: """
                Tap a drum gently, then tap the same spot a little harder. The skin moves further from its resting position on the harder tap. This larger vibration usually makes a louder sound. The size of the movement is called its amplitude.

                In the model you can change how far a speaker moves while keeping its rate the same. Compare the height of the traces. A taller trace shows a bigger vibration. The number of cycles stays the same, so the note keeps the same pitch. Watch the slowed-down movement or listen to the note.
                """,
            DiagramSvg: VolumeTrace,
            DiagramCaption: "Keep the note fixed and change the size of its vibration. Compare peak height and spacing during playback.",
            KeyRuleLabel: "Loudness",
            KeyRuleFormula: "Larger vibration at the same source → louder sound nearby",
            KeyRuleNote: "Compare sounds from the same distance.",
            ExamplePrompt: "A pupil plucks the same string more firmly and hears a louder version of the same note. Which part of its movement changed?",
            Steps:
            [
                new("Step 1 · Hold the note fixed", "Use the same string length and tension."),
                new("Step 2 · Watch the middle", "It moves further out and back."),
                new("Step 3 · Explain the sound", "The vibration has a larger amplitude.")
            ],
            CommonPitfall: "Counting more peaks per second tells you about pitch. Measure how far a peak is from the middle line to compare vibration size.",
            Questions:
            [
                new("What does volume describe?", ["How high or low a note is", "How loud or quiet a sound is", "The time of day", "The colour of a speaker"], 1,
                    "Volume describes loudness and can change without changing the note."),
                new("A drum gives a louder sound after a firmer tap. What is usually larger?", ["The length of the drumstick", "The number of drum skins", "The vibration of the skin", "The distance to the player"], 2,
                    "A firmer tap generally makes the skin move further."),
                new("What is the resting position in a vibration drawing?", ["Only the highest peak", "Only the lowest point", "The end of the time axis", "The middle position the object moves around"], 3,
                    "Amplitude is measured from this middle position."),
                new("Which trace shows a larger vibration at the same rate?", ["Taller peaks with the same spacing", "More peaks of the same height in one second", "Fewer peaks of the same height", "A flat line at the centre"], 0,
                    "Taller peaks show greater movement away from the resting position."),
                new("What should be kept fixed when comparing two taps by ear?", ["Loudness of each tap", "Distance from the drum", "Size of each vibration", "The result you expect"], 1,
                    "Changing distance also changes the loudness heard by the listener."),
                new("Walking away from a ringing bell usually makes it sound what?", ["Higher in pitch", "Lower in pitch", "Quieter", "Louder"], 2,
                    "Sound from the bell spreads out as it travels away."),
                new("Which action damps a vibrating drum skin?", ["Looking at its shadow", "Painting a sign nearby", "Turning the drumstick round in the air", "Resting a hand lightly on it"], 3,
                    "A hand restricts the skin’s movement so its vibration dies away."),
                new("Two traces have equal spacing but different heights. What changes in this model?", ["Loudness", "Pitch only", "Both rates of vibration", "The length of the time interval"], 0,
                    "The cycle spacing matches while the vibration size differs."),
                new("One pupil stands nearer the speaker and says it got louder. What else might explain that?", ["The note must be higher", "Their distance changed", "Its battery must be new", "Sound now travels only backwards"], 1,
                    "A listener nearer the same source usually hears a louder sound."),
                new("A drum sound fades while its note stays similar. What happens to the trace?", ["More peaks appear each second", "The middle line turns into a peak", "The peaks shrink with similar spacing", "All peaks grow taller"], 2,
                    "A fading vibration loses amplitude while its rate can stay similar.")
            ],
            ModelKey: "y4-sound-volume")
    ]);

    private const string PitchTrace = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="A speaker and a movement trace show three complete vibrations in a fixed time window. More cycles in that window mean higher pitch.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Count complete vibrations</text>
          <rect x="26" y="57" width="35" height="64" rx="3" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <path d="M61 80l29-19v56L61 98Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M92 62q8 26 0 54" fill="none" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" data-part="speaker"/>
          <text x="68" y="146" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Speaker</text>
          <path d="M116 91H379" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M117.0 91.0 L119.1 94.4 L121.3 97.8 L123.4 101.0 L125.6 103.9 L127.7 106.6 L129.8 108.8 L132.0 110.6 L134.1 111.9 L136.3 112.7 L138.4 113.0 L140.5 112.7 L142.7 111.9 L144.8 110.6 L147.0 108.8 L149.1 106.6 L151.2 103.9 L153.4 101.0 L155.5 97.8 L157.7 94.4 L159.8 91.0 L161.9 87.6 L164.1 84.2 L166.2 81.0 L168.4 78.1 L170.5 75.4 L172.6 73.2 L174.8 71.4 L176.9 70.1 L179.1 69.3 L181.2 69.0 L183.3 69.3 L185.5 70.1 L187.6 71.4 L189.8 73.2 L191.9 75.4 L194.0 78.1 L196.2 81.0 L198.3 84.2 L200.5 87.6 L202.6 91.0 L204.7 94.4 L206.9 97.8 L209.0 101.0 L211.2 103.9 L213.3 106.6 L215.4 108.8 L217.6 110.6 L219.7 111.9 L221.9 112.7 L224.0 113.0 L226.1 112.7 L228.3 111.9 L230.4 110.6 L232.6 108.8 L234.7 106.6 L236.8 103.9 L239.0 101.0 L241.1 97.8 L243.3 94.4 L245.4 91.0 L247.5 87.6 L249.7 84.2 L251.8 81.0 L254.0 78.1 L256.1 75.4 L258.2 73.2 L260.4 71.4 L262.5 70.1 L264.7 69.3 L266.8 69.0 L268.9 69.3 L271.1 70.1 L273.2 71.4 L275.4 73.2 L277.5 75.4 L279.6 78.1 L281.8 81.0 L283.9 84.2 L286.1 87.6 L288.2 91.0 L290.3 94.4 L292.5 97.8 L294.6 101.0 L296.8 103.9 L298.9 106.6 L301.0 108.8 L303.2 110.6 L305.3 111.9 L307.5 112.7 L309.6 113.0 L311.7 112.7 L313.9 111.9 L316.0 110.6 L318.2 108.8 L320.3 106.6 L322.4 103.9 L324.6 101.0 L326.7 97.8 L328.9 94.4 L331.0 91.0 L333.1 87.6 L335.3 84.2 L337.4 81.0 L339.6 78.1 L341.7 75.4 L343.8 73.2 L346.0 71.4 L348.1 70.1 L350.3 69.3 L352.4 69.0 L354.5 69.3 L356.7 70.1 L358.8 71.4 L361.0 73.2 L363.1 75.4 L365.2 78.1 L367.4 81.0 L369.5 84.2 L371.7 87.6 L373.8 91.0" fill="none" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" data-part="trace"/>
          <text x="245" y="146" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Movement over the same time</text>
          <text x="200" y="182" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">3 vibrations in this time window</text>
        </svg>
        """;

    private const string VolumeTrace = """
        <svg viewBox="0 0 400 200" class="diagram-svg" role="img" aria-label="The trace has three evenly spaced cycles with small peaks. Bigger vibrations make taller peaks at the same spacing.">
          <text x="200" y="22" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Compare the height of each peak</text>
          <rect x="26" y="57" width="35" height="64" rx="3" fill="#DBEAFE" stroke="#2563EB" stroke-width="2"/>
          <path d="M61 80l29-19v56L61 98Z" fill="#DBEAFE" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M92 62q8 26 0 54" fill="none" stroke="#2563EB" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" data-part="speaker"/>
          <text x="68" y="146" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Speaker</text>
          <path d="M116 91H379" fill="none" stroke="#CBD5E1" stroke-width="1" stroke-linecap="round" stroke-linejoin="round"/>
          <path d="M117.0 91.0 L119.1 92.3 L121.3 93.5 L123.4 94.6 L125.6 95.7 L127.7 96.7 L129.8 97.5 L132.0 98.1 L134.1 98.6 L136.3 98.9 L138.4 99.0 L140.5 98.9 L142.7 98.6 L144.8 98.1 L147.0 97.5 L149.1 96.7 L151.2 95.7 L153.4 94.6 L155.5 93.5 L157.7 92.3 L159.8 91.0 L161.9 89.7 L164.1 88.5 L166.2 87.4 L168.4 86.3 L170.5 85.3 L172.6 84.5 L174.8 83.9 L176.9 83.4 L179.1 83.1 L181.2 83.0 L183.3 83.1 L185.5 83.4 L187.6 83.9 L189.8 84.5 L191.9 85.3 L194.0 86.3 L196.2 87.4 L198.3 88.5 L200.5 89.7 L202.6 91.0 L204.7 92.3 L206.9 93.5 L209.0 94.6 L211.2 95.7 L213.3 96.7 L215.4 97.5 L217.6 98.1 L219.7 98.6 L221.9 98.9 L224.0 99.0 L226.1 98.9 L228.3 98.6 L230.4 98.1 L232.6 97.5 L234.7 96.7 L236.8 95.7 L239.0 94.6 L241.1 93.5 L243.3 92.3 L245.4 91.0 L247.5 89.7 L249.7 88.5 L251.8 87.4 L254.0 86.3 L256.1 85.3 L258.2 84.5 L260.4 83.9 L262.5 83.4 L264.7 83.1 L266.8 83.0 L268.9 83.1 L271.1 83.4 L273.2 83.9 L275.4 84.5 L277.5 85.3 L279.6 86.3 L281.8 87.4 L283.9 88.5 L286.1 89.7 L288.2 91.0 L290.3 92.3 L292.5 93.5 L294.6 94.6 L296.8 95.7 L298.9 96.7 L301.0 97.5 L303.2 98.1 L305.3 98.6 L307.5 98.9 L309.6 99.0 L311.7 98.9 L313.9 98.6 L316.0 98.1 L318.2 97.5 L320.3 96.7 L322.4 95.7 L324.6 94.6 L326.7 93.5 L328.9 92.3 L331.0 91.0 L333.1 89.7 L335.3 88.5 L337.4 87.4 L339.6 86.3 L341.7 85.3 L343.8 84.5 L346.0 83.9 L348.1 83.4 L350.3 83.1 L352.4 83.0 L354.5 83.1 L356.7 83.4 L358.8 83.9 L361.0 84.5 L363.1 85.3 L365.2 86.3 L367.4 87.4 L369.5 88.5 L371.7 89.7 L373.8 91.0" fill="none" stroke="#0F766E" stroke-width="3" stroke-linecap="round" stroke-linejoin="round" data-part="trace"/>
          <text x="245" y="146" text-anchor="middle" font-size="13" font-weight="600" fill="#0F172A">Movement over the same time</text>
          <text x="200" y="182" text-anchor="middle" font-size="13" font-weight="600" fill="#0F766E" data-part="out">Small movement · quiet sound</text>
        </svg>
        """;
}
