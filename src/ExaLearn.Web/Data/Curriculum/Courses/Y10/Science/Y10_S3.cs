namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y10_S3
{
    public static TopicSpec Topic => new(
        SubjectCode: "SCIENCE", YearGroup: 10, Code: "Y10-S3",
        Title: "Quantitative electricity", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Interpret resistance measurements",
                SpecRef: "ExaLearn · Year 10 Science · Resistance",
                ConceptSummary: "The potential difference across a component and current through it can be used to calculate its resistance at a particular operating point. For an ohmic conductor at constant temperature the ratio stays constant. Its value need not stay fixed for every component. Use volts and amperes to obtain resistance in ohms. Divide potential difference 12 V by current 3 A. The resistance is 4 ohms.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 184" class="diagram-svg" role="img" aria-label="Divide potential difference 12 V by current 3 A. The resistance is 4 ohms.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">resistance = potential difference ÷</text>
                    <text x="178" y="98" fill="#182845" font-size="13">current</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Divide potential difference 12 V by</text>
                    <text x="178" y="149" fill="#182845" font-size="13">current 3 A. The resistance is 4 ohms.</text>
                    <rect x="4" y="164" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="183" fill="#182845" font-size="13">4</text>
                    </svg>
                    """,
                DiagramCaption: "Divide potential difference 12 V by current 3 A. The resistance is 4 ohms.",
                KeyRuleLabel: "Resistance",
                KeyRuleFormula: "resistance = potential difference ÷ current",
                KeyRuleNote: "Use volts and amperes to obtain resistance in ohms.",
                ExamplePrompt: "A component has 12 V across it and current 3 A. What is its resistance in ohms?",
                Steps:
                [
                    new("Identify the quantities", "A component has 12 V across it and current 3 A. What is its resistance in ohms?"),
                    new("Choose a rule", "resistance = potential difference ÷ current. Use volts and amperes to obtain resistance in ohms."),
                    new("Calculate and interpret", "Divide potential difference 12 V by current 3 A. The resistance is 4 ohms.")
                ],
                CommonPitfall: "A value in milliamperes must be converted to amperes before substituting into V = IR.",
                Questions:
                [
                    new("How is a voltmeter connected for this reading?",
                        ["Outside the circuit with no leads", "In parallel across the component", "In series instead of the wire", "Across the ammeter only"], 1,
                        "A voltmeter measures the difference between the two component terminals."),
                    new("A component has 8 V across it and current 2 A. What is its resistance in ohms?",
                        ["4", "16", "8", "2"], 0,
                        "Divide potential difference 8 V by current 2 A. The resistance is 4 ohms."),
                    new("A component has 15 V across it and current 5 A. What is its resistance in ohms?",
                        ["10", "20", "75", "3"], 3,
                        "Divide potential difference 15 V by current 5 A. The resistance is 3 ohms."),
                    new("What is 500 mA in amperes?",
                        ["50 A", "500 A", "0.5 A", "5 A"], 2,
                        "One ampere is one thousand milliamperes, so divide by one thousand."),
                    new("A resistor has resistance 6 ohms and current 2 A. What is its potential difference in volts?",
                        ["6", "12", "4", "8"], 1,
                        "Multiply 6 ohms by 2 amperes to obtain 12 volts."),
                    new("A component has 18 V across it and current 3 A. What is its resistance in ohms?",
                        ["6", "21", "54", "18"], 0,
                        "Divide potential difference 18 V by current 3 A. The resistance is 6 ohms."),
                    new("What qualification matters for a metal wire obeying Ohm’s law?",
                        ["Constant colour only", "Changing material continuously", "Zero voltage always", "Constant temperature"], 3,
                        "Heating can change the resistance of a metal conductor."),
                    new("A resistor has resistance 4 ohms and current 3 A. What is its potential difference in volts?",
                        ["3", "13", "12", "4"], 2,
                        "Multiply 4 ohms by 3 amperes to obtain 12 volts."),
                    new("A component has 10 V across it and current 1 A. What is its resistance in ohms?",
                        ["12", "10", "1", "11"], 1,
                        "Divide potential difference 10 V by current 1 A. The resistance is 10 ohms."),
                    new("A resistor has resistance 8 ohms and current 1 A. What is its potential difference in volts?",
                        ["8", "9", "1", "10"], 0,
                        "Multiply 8 ohms by 1 amperes to obtain 8 volts.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Read current–potential difference characteristics",
                SpecRef: "ExaLearn · Year 10 Science · Evidence and reasoning",
                ConceptSummary: "An I–V characteristic relates current to potential difference for a component. Identify which quantity is on each axis and whether temperature is held constant. A single pair of readings allows one resistance calculation but cannot establish the whole shape of the characteristic. Compare observations for a fixed resistor, a filament lamp and a diode. Then identify a measurement limit in a student’s conclusion about the components.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 252" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Compare changes in current with changes in potential difference across a range of readings.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Ohmic resistor</text>
                    <text x="178" y="81" fill="#182845" font-size="13">At constant temperature doubling voltage</text>
                    <text x="178" y="98" fill="#182845" font-size="13">doubles current.</text>
                    <rect x="4" y="113" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="132" fill="#182845" font-size="13">Filament lamp</text>
                    <text x="178" y="132" fill="#182845" font-size="13">Current rises less rapidly as the</text>
                    <text x="178" y="149" fill="#182845" font-size="13">filament heats.</text>
                    <rect x="4" y="164" width="492" height="49" rx="4" fill="#eef0fc"/>
                    <text x="14" y="183" fill="#182845" font-size="13">Diode</text>
                    <text x="178" y="183" fill="#182845" font-size="13">Current is small in reverse and rises</text>
                    <text x="178" y="200" fill="#182845" font-size="13">sharply in forward bias.</text>
                    <rect x="4" y="215" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="234" fill="#182845" font-size="13">Insufficient</text>
                    <text x="14" y="251" fill="#182845" font-size="13">evidence</text>
                    <text x="178" y="234" fill="#182845" font-size="13">Only one nonzero pair of readings was</text>
                    <text x="178" y="251" fill="#182845" font-size="13">taken.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Compare changes in current with changes in potential difference across a range of readings.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Compare changes in current with changes in potential difference across a range of readings.",
                KeyRuleNote: "Compare observations for a fixed resistor, a filament lamp and a diode. Then identify a measurement limit in a student’s conclusion about the components.",
                ExamplePrompt: "Compare observations for a fixed resistor, a filament lamp and a diode. Then identify a measurement limit in a student’s conclusion about the components.",
                Steps:
                [
                    new("Ohmic resistor", "At constant temperature doubling voltage doubles current. Direct proportionality between current and voltage is consistent with constant resistance."),
                    new("Filament lamp", "Current rises less rapidly as the filament heats. A hotter filament has greater resistance so current increases less rapidly."),
                    new("Diode", "Current is small in reverse and rises sharply in forward bias. A diode conducts much more readily in its forward direction."),
                    new("Insufficient evidence", "Only one nonzero pair of readings was taken. Several readings across a range are needed to establish a trend.")
                ],
                CommonPitfall: "A curved I–V characteristic means the ratio of potential difference to current can vary.",
                Questions:
                [
                    new("A component’s I–V graph is a straight line through the origin. Which interpretation fits?",
                        ["Ohmic resistor", "Filament lamp", "Diode", "Insufficient evidence"], 0,
                        "Direct proportionality between current and voltage is consistent with constant resistance."),
                    new("The slope of current against positive voltage decreases as a wire glows. Which interpretation fits?",
                        ["Filament lamp", "Diode", "Insufficient evidence", "Ohmic resistor"], 0,
                        "A hotter filament has greater resistance so current increases less rapidly."),
                    new("A component strongly favours one direction of current. Which interpretation fits?",
                        ["Diode", "Insufficient evidence", "Ohmic resistor", "Filament lamp"], 0,
                        "A diode conducts much more readily in its forward direction."),
                    new("A pupil infers a straight line from one measurement. Which interpretation fits?",
                        ["Insufficient evidence", "Ohmic resistor", "Filament lamp", "Diode"], 0,
                        "Several readings across a range are needed to establish a trend."),
                    new("A component has 3 V across it and carries 0.20 A. What is its resistance at this point?",
                        ["15 Ω", "0.60 Ω", "6.7 Ω", "3.2 Ω"], 0,
                        "Resistance at the operating point is 3 divided by 0.20, giving 15 ohms."),
                    new("Which case note supports constant resistance over the measured range?",
                        ["Current rises less rapidly as the filament heats.", "Current is small in reverse and rises sharply in forward bias.", "Only one nonzero pair of readings was taken.", "At constant temperature doubling voltage doubles current."], 3,
                        "Direct proportionality between current and voltage is consistent with constant resistance. At constant temperature doubling voltage doubles current."),
                    new("Which case note links rising filament temperature to increased resistance?",
                        ["Current is small in reverse and rises sharply in forward bias.", "Only one nonzero pair of readings was taken.", "At constant temperature doubling voltage doubles current.", "Current rises less rapidly as the filament heats."], 3,
                        "A hotter filament has greater resistance so current increases less rapidly. Current rises less rapidly as the filament heats."),
                    new("Which case note depends strongly on connection polarity?",
                        ["Only one nonzero pair of readings was taken.", "At constant temperature doubling voltage doubles current.", "Current rises less rapidly as the filament heats.", "Current is small in reverse and rises sharply in forward bias."], 3,
                        "A diode conducts much more readily in its forward direction. Current is small in reverse and rises sharply in forward bias."),
                    new("Which case note cannot establish the shape of a characteristic?",
                        ["At constant temperature doubling voltage doubles current.", "Current rises less rapidly as the filament heats.", "Current is small in reverse and rises sharply in forward bias.", "Only one nonzero pair of readings was taken."], 3,
                        "Several readings across a range are needed to establish a trend. Only one nonzero pair of readings was taken."),
                    new("Which arrangement measures component potential difference?",
                        ["Voltmeter in series only", "Ammeter across the supply", "Thermometer in the circuit", "Voltmeter in parallel with it"], 3,
                        "A voltmeter compares the potentials at the two ends of the component.")
                ])
        ]);
}
