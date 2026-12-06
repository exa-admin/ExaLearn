namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y03_G6
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 3, Code: "Y3-G6",
        Title: "Weather diaries", DisplayOrder: 6,
        Lessons:
        [
            new LessonSpec(
                Code: "6.1",
                Title: "Read a local rainfall diary",
                SpecRef: "ExaLearn · Year 3 Geography · Rainfall totals",
                ConceptSummary: "A rain gauge stands outdoors in an open space and collects rainwater in a marked tube. Each day at the same time, you read the depth of rain in millimetres (mm), write it in your weather diary, and empty the tube ready for tomorrow. To find the total rainfall over two or more days at the same place, add the daily readings together — and remember that a dry day counts as 0 mm, not a blank space!",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 225" class="diagram-svg" role="img" aria-label="Rain gauge collecting rain alongside a rainfall bar chart showing Monday 2 mm and Tuesday 5 mm making a 7 mm two-day total">
                    <rect x="8" y="8" width="524" height="209" rx="12" fill="#F0F9FF" stroke="#7DD3FC" stroke-width="1.5"/>
                    <text x="270" y="30" text-anchor="middle" fill="#0C4A6E" font-size="14" font-weight="700">School Rain Gauge Diary: Monday 2 mm + Tuesday 5 mm = 7 mm</text>
                    <g transform="translate(36,48)">
                      <path d="M 38 14 Q 44 2 58 6 Q 70 -2 82 8 Q 92 12 88 22 L 36 22 Z" fill="#94A3B8"/>
                      <line x1="50" y1="28" x2="47" y2="38" stroke="#0284C7" stroke-width="2" stroke-linecap="round"/>
                      <line x1="64" y1="28" x2="61" y2="38" stroke="#0284C7" stroke-width="2" stroke-linecap="round"/>
                      <line x1="78" y1="28" x2="75" y2="38" stroke="#0284C7" stroke-width="2" stroke-linecap="round"/>
                      <polygon points="36,44 90,44 74,64 52,64" fill="#E0F2FE" stroke="#0369A1" stroke-width="2"/>
                      <rect x="48" y="64" width="30" height="86" rx="4" fill="#FFFFFF" stroke="#0369A1" stroke-width="2"/>
                      <rect x="50" y="102" width="26" height="46" fill="#38BDF8" fill-opacity="0.75"/>
                      <line x1="48" y1="134" x2="58" y2="134" stroke="#0369A1" stroke-width="1.4"/><text x="84" y="138" fill="#334155" font-size="9.5">2 mm</text>
                      <line x1="48" y1="118" x2="58" y2="118" stroke="#0369A1" stroke-width="1.4"/><text x="84" y="122" fill="#334155" font-size="9.5">4 mm</text>
                      <line x1="48" y1="102" x2="62" y2="102" stroke="#0284C7" stroke-width="2"/><text x="84" y="106" fill="#0369A1" font-size="10" font-weight="700">5 mm</text>
                      <text x="63" y="166" text-anchor="middle" fill="#0C4A6E" font-size="11" font-weight="700">Rain gauge</text>
                    </g>
                    <g transform="translate(195,48)">
                      <rect x="0" y="0" width="318" height="162" rx="10" fill="#FFFFFF" stroke="#BAE6FD" stroke-width="1.5"/>
                      <line x1="42" y1="126" x2="296" y2="126" stroke="#475569" stroke-width="1.8"/>
                      <line x1="42" y1="24" x2="42" y2="126" stroke="#475569" stroke-width="1.8"/>
                      <text x="34" y="129" text-anchor="end" fill="#64748B" font-size="10">0</text>
                      <text x="34" y="84" text-anchor="end" fill="#64748B" font-size="10">4</text>
                      <text x="34" y="38" text-anchor="end" fill="#64748B" font-size="10">8 mm</text>
                      <rect x="64" y="103" width="52" height="23" rx="4" fill="#60A5FA"/>
                      <text x="90" y="97" text-anchor="middle" fill="#1D4ED8" font-size="11.5" font-weight="700">2 mm</text>
                      <text x="90" y="143" text-anchor="middle" fill="#334155" font-size="11">Mon</text>
                      <rect x="142" y="68" width="52" height="58" rx="4" fill="#0284C7"/>
                      <text x="168" y="62" text-anchor="middle" fill="#0369A1" font-size="11.5" font-weight="700">5 mm</text>
                      <text x="168" y="143" text-anchor="middle" fill="#334155" font-size="11">Tue</text>
                      <rect x="220" y="45" width="56" height="81" rx="4" fill="#059669"/>
                      <text x="248" y="39" text-anchor="middle" fill="#047857" font-size="12" font-weight="800">7 mm</text>
                      <text x="248" y="143" text-anchor="middle" fill="#047857" font-size="11" font-weight="700">Total</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Reading the rain gauge at the same time each day lets you add consecutive readings at one site: 2 mm + 5 mm = 7 mm.",
                KeyRuleLabel: "Combining rainfall readings",
                KeyRuleFormula: "two-day total = day 1 rainfall + day 2 rainfall (in mm)",
                KeyRuleNote: "Only combine readings from the same rain gauge, and always record 0 mm on a completely dry day.",
                ExamplePrompt: "The school playground rain gauge collects 2 mm of rain on Monday and 5 mm on Tuesday. What is the two-day total?",
                Steps:
                [
                    new("Check place and units", "Both readings come from the same school rain gauge and are measured in millimetres (mm)."),
                    new("Add the two daily amounts", "2 mm + 5 mm = 7 mm."),
                    new("Write the answer with units", "A total of 7 mm of rain fell at the school over Monday and Tuesday.")
                ],
                CommonPitfall: "Adding Monday's rain from Leeds to Tuesday's rain from Bristol does not give the rainfall for either town — stay at one site!",
                Questions:
                [
                    new("Which weather instrument measures the depth of rain in millimetres?",
                        ["Rain gauge", "Compass", "Wind vane", "Stopwatch"], 0,
                        "A rain gauge catches falling rain in a marked cylinder so you can read its depth in millimetres."),
                    new("It is completely dry on Monday (0 mm), then 8 mm falls on Tuesday. What is the two-day total?",
                        ["0 mm", "8 mm", "10 mm", "16 mm"], 1,
                        "Add the two daily readings: 0 mm + 8 mm = 8 mm."),
                    new("School recorded 3 mm of rain on Monday and 4 mm on Tuesday. How much rain fell over the two days?",
                        ["1 mm", "12 mm", "7 mm", "8 mm"], 2,
                        "Combine both days at the same site: 3 mm + 4 mm = 7 mm."),
                    new("Why should you read and empty the rain gauge at the exact same time every morning?",
                        ["So every daily reading covers an equal 24-hour period", "To make the rain stop falling", "To measure the temperature of the air", "To find which way north is"], 0,
                        "Checking at the same time each day ensures every reading measures a fair, equal 24-hour stretch."),
                    new("Over two days a school collected 12 mm of rain in total. Monday had 4 mm. How much fell on Tuesday?",
                        ["16 mm", "6 mm", "4 mm", "8 mm"], 3,
                        "Take Monday's 4 mm away from the 12 mm two-day total: 12 − 4 = 8 mm on Tuesday."),
                    new("Monday and Tuesday each brought 6 mm of rain. What was the combined rainfall?",
                        ["12 mm", "6 mm", "0 mm", "36 mm"], 0,
                        "Add the two equal readings: 6 mm + 6 mm = 12 mm."),
                    new("Your school rain gauge reads 0 mm today. What does this single reading show?",
                        ["The whole country is having a drought", "Your town has a desert climate", "No measurable rain fell at your school during that 24-hour period", "It cannot rain tomorrow"], 2,
                        "One day's reading tells you only the local weather at your gauge during that short period."),
                    new("Two days together brought 9 mm of rain, and all 9 mm fell on Day 1. How many mm fell on Day 2?",
                        ["9 mm", "0 mm", "1 mm", "18 mm"], 1,
                        "Subtract Day 1 from the total: 9 mm − 9 mm = 0 mm on Day 2."),
                    new("Where is the best spot in a playground to place a rain gauge?",
                        ["Directly under a leafy oak tree", "Right beside a tall brick wall", "In an open grassy spot away from trees and roofs", "Indoors on a classroom shelf"], 2,
                        "An open spot stops overhanging branches or roofs from blocking rain or dripping extra water into the funnel."),
                    new("Over Monday and Tuesday, 8 mm fell altogether. Monday was dry (0 mm). How much rain fell on Tuesday?",
                        ["0 mm", "4 mm", "10 mm", "8 mm"], 3,
                        "Since 0 mm fell on Monday, all 8 mm must have fallen on Tuesday (8 − 0 = 8 mm).")
                ]),
            new LessonSpec(
                Code: "6.2",
                Title: "Choose instruments for a weather diary",
                SpecRef: "ExaLearn · Year 3 Geography · Weather instruments",
                ConceptSummary: "A mini weather station uses four different instruments because weather has four main parts to measure: temperature, rainfall, wind direction, and wind speed! A thermometer measures how warm or cold the air is in degrees Celsius (°C); a rain gauge measures rain depth in mm; a wind vane turns to point where the wind is coming from (N, E, S, W); and spinning anemometer cups measure wind speed in km/h.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 540 230" class="diagram-svg" role="img" aria-label="Four school weather station instruments: thermometer at 12 degrees Celsius, rain gauge at 6 mm, wind vane pointing West, and anemometer at 10 km per hour">
                    <rect x="8" y="8" width="524" height="214" rx="12" fill="#F8FAFC" stroke="#CBD5E1" stroke-width="1.5"/>
                    <text x="270" y="29" text-anchor="middle" fill="#1E293B" font-size="14" font-weight="700">Four Weather Station Instruments &amp; Their Units</text>
                    <g transform="translate(20,42)">
                      <rect width="118" height="166" rx="10" fill="#FEF2F2" stroke="#FCA5A5" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#991B1B" font-size="11.5" font-weight="800">Thermometer</text>
                      <rect x="52" y="34" width="14" height="58" rx="7" fill="#FFFFFF" stroke="#64748B" stroke-width="1.8"/>
                      <rect x="56" y="56" width="6" height="36" fill="#EF4444"/>
                      <circle cx="59" cy="96" r="11" fill="#EF4444" stroke="#991B1B" stroke-width="1.5"/>
                      <text x="59" y="128" text-anchor="middle" fill="#1E293B" font-size="12" font-weight="700">12 °C</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="10">Air temperature</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">(in shade)</text>
                    </g>
                    <g transform="translate(148,42)">
                      <rect width="118" height="166" rx="10" fill="#F0F9FF" stroke="#7DD3FC" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#0369A1" font-size="11.5" font-weight="800">Rain Gauge</text>
                      <polygon points="38,38 80,38 70,52 48,52" fill="#E0F2FE" stroke="#0369A1" stroke-width="1.6"/>
                      <rect x="44" y="52" width="30" height="54" rx="4" fill="#FFFFFF" stroke="#0369A1" stroke-width="1.6"/>
                      <rect x="46" y="76" width="26" height="28" fill="#38BDF8"/>
                      <text x="59" y="128" text-anchor="middle" fill="#1E293B" font-size="12" font-weight="700">6 mm</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="10">Rainfall depth</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">(open spot)</text>
                    </g>
                    <g transform="translate(276,42)">
                      <rect width="118" height="166" rx="10" fill="#ECFDF5" stroke="#6EE7B7" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#065F46" font-size="11.5" font-weight="800">Wind Vane</text>
                      <line x1="59" y1="42" x2="59" y2="106" stroke="#334155" stroke-width="3"/>
                      <line x1="28" y1="62" x2="90" y2="62" stroke="#059669" stroke-width="3"/>
                      <polygon points="24,62 36,55 36,69" fill="#059669"/>
                      <polygon points="94,62 82,55 82,69" fill="#34D399"/>
                      <text x="26" y="85" fill="#065F46" font-size="10" font-weight="700">W</text>
                      <text x="86" y="85" fill="#065F46" font-size="10" font-weight="700">E</text>
                      <text x="59" y="128" text-anchor="middle" fill="#1E293B" font-size="12" font-weight="700">West</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="10">Wind direction</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">(where from)</text>
                    </g>
                    <g transform="translate(404,42)">
                      <rect width="118" height="166" rx="10" fill="#F5F3FF" stroke="#C4B5FD" stroke-width="1.5"/>
                      <text x="59" y="21" text-anchor="middle" fill="#5B21B6" font-size="11.5" font-weight="800">Anemometer</text>
                      <line x1="59" y1="54" x2="59" y2="106" stroke="#334155" stroke-width="3"/>
                      <line x1="30" y1="60" x2="88" y2="60" stroke="#7C3AED" stroke-width="2.5"/>
                      <circle cx="28" cy="60" r="9" fill="#A78BFA" stroke="#5B21B6" stroke-width="1.5"/>
                      <circle cx="90" cy="60" r="9" fill="#A78BFA" stroke="#5B21B6" stroke-width="1.5"/>
                      <circle cx="59" cy="46" r="8" fill="#C4B5FD" stroke="#5B21B6" stroke-width="1.5"/>
                      <text x="59" y="128" text-anchor="middle" fill="#1E293B" font-size="12" font-weight="700">10 km/h</text>
                      <text x="59" y="145" text-anchor="middle" fill="#64748B" font-size="10">Wind speed</text>
                      <text x="59" y="158" text-anchor="middle" fill="#64748B" font-size="9.5">(spinning cups)</text>
                    </g>
                    </svg>
                    """,
                DiagramCaption: "Match each weather question to the right tool and unit: Thermometer (°C), Rain Gauge (mm), Wind Vane (compass direction), and Anemometer (km/h).",
                KeyRuleLabel: "Matching instrument and unit",
                KeyRuleFormula: "Temperature → °C · Rainfall → mm · Wind direction → N/E/S/W · Wind speed → km/h",
                KeyRuleNote: "Always read a thermometer in the shade so direct sunshine does not heat up the glass bulb.",
                ExamplePrompt: "A class sets up a playground weather station on Monday morning. Which tool and unit should they use to record air temperature, rainfall, wind direction, and wind speed?",
                Steps:
                [
                    new("Temperature and rainfall", "Read air temperature in the shade on a thermometer (12 °C) and rain depth from a rain gauge (6 mm)."),
                    new("Wind direction vs wind speed", "Use a wind vane to see where the wind blows FROM (West), and spinning anemometer cups to see how FAST it blows (10 km/h)."),
                    new("Keep a neat diary", "Write the date, time, measurement, and unit every day — including 0 mm when no rain fell.")
                ],
                CommonPitfall: "Mixing up a wind vane (which shows wind DIRECTION) with an anemometer (which measures wind SPEED).",
                Questions:
                [
                    new("You want to check if the playground air is warmer at lunchtime than at 9 a.m. Which instrument should you use?",
                        ["Thermometer", "Rain gauge", "Wind vane", "Anemometer"], 0,
                        "A thermometer measures air temperature in degrees Celsius (°C) so you can compare morning and lunchtime warmth."),
                    new("Which instrument tells you how many millimetres of rain fell overnight?",
                        ["Anemometer", "Rain gauge", "Thermometer", "Wind vane"], 1,
                        "A rain gauge catches rainfall and shows its depth in millimetres (mm)."),
                    new("Which instrument spins faster when the wind blows harder, measuring wind speed in km/h?",
                        ["Wind vane", "Thermometer", "Anemometer", "Rain gauge"], 2,
                        "An anemometer uses spinning cups to measure how fast the wind is moving (km/h)."),
                    new("From which compass direction is the breeze blowing today? Which instrument answers this question?",
                        ["Rain gauge", "Thermometer", "Anemometer", "Wind vane"], 3,
                        "A wind vane turns with the breeze to point towards the compass direction the wind comes from."),
                    new("Which diary entry shows a temperature measurement?",
                        ["12 °C in the shade", "6 mm in the collector", "Wind from the west", "10 km/h gusts"], 0,
                        "Degrees Celsius (°C) is the standard unit for air temperature."),
                    new("Why should a weather station thermometer be kept in the shade rather than blazing direct sunlight?",
                        ["Because shade makes glass stronger", "Direct sunlight heats the thermometer itself and gives an artificially high reading", "Thermometers only work indoors", "Rain cannot reach shaded areas"], 1,
                        "Air temperature must be measured out of direct sunlight so solar heat on the glass does not skew the reading."),
                    new("After a completely dry, sunny day, the rain gauge is empty. What should you write in the rainfall column of your diary?",
                        ["Leave the box completely blank", "Write 12 °C", "Write 0 mm", "Write West"], 2,
                        "Writing 0 mm confirms you checked the gauge and observed zero rain — a blank cell looks like nobody checked."),
                    new("Which diary entry tells you how FAST the wind was moving?",
                        ["Wind from the south", "5 mm of rain", "18 °C", "14 km/h"], 3,
                        "Kilometres per hour (km/h) measures wind speed recorded by an anemometer."),
                    new("How is a weather DIARY different from a weather FORECAST?",
                        ["A diary records real measurements already taken, while a forecast predicts future weather", "A forecast is always measured with a ruler", "A diary guesses next month's weather", "There is no difference between them"], 0,
                        "Weather diaries record actual observations taken at the time, whereas forecasts predict what may happen next."),
                    new("Why do schools take weather readings at the same time and place each day?",
                        ["Because instruments lock shut at lunchtime", "So daily readings can be compared fairly across the whole week", "To make the temperature rise", "To change which way the wind blows"], 1,
                        "Keeping time and location consistent makes day-by-day weather patterns fair and accurate to compare.")
                ])
        ]);
}
