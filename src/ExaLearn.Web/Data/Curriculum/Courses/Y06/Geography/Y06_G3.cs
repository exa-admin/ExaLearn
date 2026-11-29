namespace ExaLearn.Web.Data.Curriculum.Courses;

public static class Y06_G3
{
    public static TopicSpec Topic => new(
        SubjectCode: "GEOG", YearGroup: 6, Code: "Y6-G3",
        Title: "Trade and transport", DisplayOrder: 3,
        Lessons:
        [
            new LessonSpec(
                Code: "3.1",
                Title: "Compare the distances of trade routes",
                SpecRef: "ExaLearn · Year 6 Geography · Route distance",
                ConceptSummary: "A product may travel through several stages between its producer and customer. Adding the stages gives a route distance. Distance can help investigate a supply chain, although it does not alone determine emissions, cost or fairness. A change of transport mode can change environmental impact even at the same distance. The two consecutive stages of 45 km and 300 km make 345 km altogether.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 167" class="diagram-svg" role="img" aria-label="The two consecutive stages of 45 km and 300 km make 345 km altogether.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Method</text>
                    <text x="178" y="47" fill="white" font-size="13">Worked example</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Rule</text>
                    <text x="178" y="81" fill="#182845" font-size="13">whole route = sum of its stages</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Calculation</text>
                    <text x="178" y="115" fill="#182845" font-size="13">The two consecutive stages of 45 km and</text>
                    <text x="178" y="132" fill="#182845" font-size="13">300 km make 345 km altogether.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Answer</text>
                    <text x="178" y="166" fill="#182845" font-size="13">345</text>
                    </svg>
                    """,
                DiagramCaption: "The two consecutive stages of 45 km and 300 km make 345 km altogether.",
                KeyRuleLabel: "Route distance",
                KeyRuleFormula: "whole route = sum of its stages",
                KeyRuleNote: "A change of transport mode can change environmental impact even at the same distance.",
                ExamplePrompt: "A consignment travels 45 km to a port and 300 km onwards. What is its total distance in km?",
                Steps:
                [
                    new("Identify the quantities", "A consignment travels 45 km to a port and 300 km onwards. What is its total distance in km?"),
                    new("Choose a rule", "whole route = sum of its stages. A change of transport mode can change environmental impact even at the same distance."),
                    new("Calculate and interpret", "The two consecutive stages of 45 km and 300 km make 345 km altogether.")
                ],
                CommonPitfall: "The shortest route does not automatically cause the least environmental impact.",
                Questions:
                [
                    new("What is an import from the buyer’s country viewpoint?",
                        ["Any item in a shop", "Goods brought in from another country", "Goods leaving that country", "Only goods made locally"], 1,
                        "Imports enter the country from outside its borders."),
                    new("A consignment travels 80 km to a port and 120 km onwards. What is its total distance in km?",
                        ["200", "40", "9600", "80"], 0,
                        "The two consecutive stages of 80 km and 120 km make 200 km altogether."),
                    new("A consignment travels 15 km to a port and 985 km onwards. What is its total distance in km?",
                        ["970", "14775", "15", "1000"], 3,
                        "The two consecutive stages of 15 km and 985 km make 1000 km altogether."),
                    new("Which helps compare transport emissions more fairly?",
                        ["Number of letters in the port name", "Price label colour", "Mode and load carried", "Route colour on the map"], 2,
                        "Different transport modes and loads can produce different emissions per item."),
                    new("A route totals 500 km. Its sea crossing is 420 km. How many kilometres are on land?",
                        ["500", "80", "920", "210000"], 1,
                        "Subtract the sea stage of 420 km from the whole route of 500 km, leaving 80 km."),
                    new("A consignment travels 220 km to a port and 60 km onwards. What is its total distance in km?",
                        ["280", "160", "13200", "220"], 0,
                        "The two consecutive stages of 220 km and 60 km make 280 km altogether."),
                    new("Which is a stage in a supply chain?",
                        ["Compass north", "Longitude zero", "An elevation contour", "Moving goods from factory to port"], 3,
                        "The transfer is one part of the journey from producer to consumer."),
                    new("A route totals 320 km. Its sea crossing is 280 km. How many kilometres are on land?",
                        ["89600", "320", "40", "600"], 2,
                        "Subtract the sea stage of 280 km from the whole route of 320 km, leaving 40 km."),
                    new("A consignment travels 375 km to a port and 25 km onwards. What is its total distance in km?",
                        ["375", "400", "350", "9375"], 1,
                        "The two consecutive stages of 375 km and 25 km make 400 km altogether."),
                    new("A route totals 960 km. Its sea crossing is 625 km. How many kilometres are on land?",
                        ["335", "1585", "600000", "960"], 0,
                        "Subtract the sea stage of 625 km from the whole route of 960 km, leaving 335 km.")
                ]),
            new LessonSpec(
                Code: "3.2",
                Title: "Follow a product through a trading network",
                SpecRef: "ExaLearn · Year 6 Geography · Evidence and reasoning",
                ConceptSummary: "A product can travel between places several times before it is sold. Trace a single item and identify what happens at each stop. Distance alone does not tell you which stage adds most value or which form of transport is used. Track a fictional batch of oranges from a farm to a local shop. The journey includes growing fruit, making juice, shipping cartons and selling them to customers.",
                DiagramSvg: """
                    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 20 500 201" class="diagram-svg" role="img" aria-label="Evidence and reasoning. Describe each stage using its activity and its location.">
                    <rect x="4" y="28" width="492" height="32" rx="4" fill="#303e84"/>
                    <text x="14" y="47" fill="white" font-size="13">Idea</text>
                    <text x="178" y="47" fill="white" font-size="13">Evidence or action</text>
                    <rect x="4" y="62" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="81" fill="#182845" font-size="13">Production</text>
                    <text x="178" y="81" fill="#182845" font-size="13">A farm grows and picks the oranges.</text>
                    <rect x="4" y="96" width="492" height="49" rx="4" fill="#f7fafc"/>
                    <text x="14" y="115" fill="#182845" font-size="13">Processing</text>
                    <text x="178" y="115" fill="#182845" font-size="13">A factory squeezes the fruit and fills</text>
                    <text x="178" y="132" fill="#182845" font-size="13">cartons.</text>
                    <rect x="4" y="147" width="492" height="32" rx="4" fill="#eef0fc"/>
                    <text x="14" y="166" fill="#182845" font-size="13">Transport</text>
                    <text x="178" y="166" fill="#182845" font-size="13">A ship carries sealed cartons to a port.</text>
                    <rect x="4" y="181" width="492" height="32" rx="4" fill="#f7fafc"/>
                    <text x="14" y="200" fill="#182845" font-size="13">Retail</text>
                    <text x="178" y="200" fill="#182845" font-size="13">The shop sells a carton to a family.</text>
                    </svg>
                    """,
                DiagramCaption: "Evidence and reasoning. Describe each stage using its activity and its location.",
                KeyRuleLabel: "Evidence and reasoning",
                KeyRuleFormula: "Describe each stage using its activity and its location.",
                KeyRuleNote: "Track a fictional batch of oranges from a farm to a local shop. The journey includes growing fruit, making juice, shipping cartons and selling them to customers.",
                ExamplePrompt: "Track a fictional batch of oranges from a farm to a local shop. The journey includes growing fruit, making juice, shipping cartons and selling them to customers.",
                Steps:
                [
                    new("Production", "A farm grows and picks the oranges. Growing and harvesting produce the raw material."),
                    new("Processing", "A factory squeezes the fruit and fills cartons. Processing turns a raw product into another form."),
                    new("Transport", "A ship carries sealed cartons to a port. Transport links the locations in the trading network."),
                    new("Retail", "The shop sells a carton to a family. Retail sells the product directly to the customer.")
                ],
                CommonPitfall: "A place that exports juice may have imported the oranges used to make it.",
                Questions:
                [
                    new("A grower harvests ripe fruit. Which stage fits?",
                        ["Production", "Processing", "Transport", "Retail"], 0,
                        "Growing and harvesting produce the raw material."),
                    new("A plant converts apples into bottled juice. Which stage fits?",
                        ["Processing", "Transport", "Retail", "Production"], 0,
                        "Processing turns a raw product into another form."),
                    new("A rail service moves boxes to a warehouse. Which stage fits?",
                        ["Transport", "Retail", "Production", "Processing"], 0,
                        "Transport links the locations in the trading network."),
                    new("A customer buys a bottle at a supermarket. Which stage fits?",
                        ["Retail", "Production", "Processing", "Transport"], 0,
                        "Retail sells the product directly to the customer."),
                    new("A country buys fruit from overseas. What is this called from its viewpoint?",
                        ["An import", "An export", "A harvest", "A forecast"], 0,
                        "Goods entering from another country are imports."),
                    new("Which case note supplies the raw fruit?",
                        ["A factory squeezes the fruit and fills cartons.", "A ship carries sealed cartons to a port.", "The shop sells a carton to a family.", "A farm grows and picks the oranges."], 3,
                        "Growing and harvesting produce the raw material. A farm grows and picks the oranges."),
                    new("Which case note changes the form of the goods?",
                        ["A ship carries sealed cartons to a port.", "The shop sells a carton to a family.", "A farm grows and picks the oranges.", "A factory squeezes the fruit and fills cartons."], 3,
                        "Processing turns a raw product into another form. A factory squeezes the fruit and fills cartons."),
                    new("Which case note moves goods between places?",
                        ["The shop sells a carton to a family.", "A farm grows and picks the oranges.", "A factory squeezes the fruit and fills cartons.", "A ship carries sealed cartons to a port."], 3,
                        "Transport links the locations in the trading network. A ship carries sealed cartons to a port."),
                    new("Which case note describes the final sale to a consumer?",
                        ["A farm grows and picks the oranges.", "A factory squeezes the fruit and fills cartons.", "A ship carries sealed cartons to a port.", "The shop sells a carton to a family."], 3,
                        "Retail sells the product directly to the customer. The shop sells a carton to a family."),
                    new("Which would best show the route?",
                        ["A list of fruit colours", "A shop receipt alone", "A temperature scale", "A map with arrows and a key"], 3,
                        "A labelled map shows locations, connections and direction of movement.")
                ])
        ]);
}
