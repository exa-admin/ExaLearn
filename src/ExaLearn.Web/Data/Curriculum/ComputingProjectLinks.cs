namespace ExaLearn.Web.Data.Curriculum;

internal static class ComputingProjectLinks
{
    public static string? PythonLesson(string topicCode, string lessonCode) => (topicCode, lessonCode) switch
    {
        ("Y3-C4", "4.1") => "postcard-strip",
        ("Y3-C4", "4.2") => "postcard-border",
        ("Y3-C4", "4.3") => "postcard-frame",
        ("Y3-C4", "4.4") => "postcard-send",
        ("Y4-C4", "4.1") => "fairground-basket",
        ("Y4-C4", "4.2") => "fairground-offer",
        ("Y4-C4", "4.3") => "fairground-payment",
        ("Y4-C4", "4.4") => "fairground-close",
        ("Y5-C4", "4.1") => "quiz-host-tidy",
        ("Y5-C4", "4.2") => "quiz-host-mark",
        ("Y5-C4", "4.3") => "quiz-host-score",
        ("Y5-C4", "4.4") => "quiz-host-feedback",
        ("Y6-C3", "3.1") => "shelf-find",
        ("Y6-C3", "3.2") => "shelf-fill",
        ("Y6-C3", "3.3") => "shelf-lend",
        ("Y6-C3", "3.4") => "shelf-shift",
        ("Y7-C3", "3.1") => "scoreboard-parse",
        ("Y7-C3", "3.2") => "scoreboard-table",
        ("Y7-C3", "3.3") => "scoreboard-leaders",
        ("Y7-C3", "3.4") => "scoreboard-final",
        ("Y8-C3", "3.1") => "parcels-labels",
        ("Y8-C3", "3.2") => "parcels-lanes",
        ("Y8-C3", "3.3") => "parcels-bins",
        ("Y8-C3", "3.4") => "parcels-dispatch",
        ("Y9-C3", "3.1") => "word-index-tokens",
        ("Y9-C3", "3.2") => "word-index-postings",
        ("Y9-C3", "3.3") => "word-index-combine",
        ("Y9-C3", "3.4") => "word-index-engine",
        ("Y10-C3", "3.1") => "journeys-edges",
        ("Y10-C3", "3.2") => "journeys-itinerary",
        ("Y10-C3", "3.3") => "journeys-transfer",
        ("Y10-C3", "3.4") => "journeys-cheapest",
        ("Y11-C3", "3.1") => "text-diff-prefix",
        ("Y11-C3", "3.2") => "text-diff-substitutions",
        ("Y11-C3", "3.3") => "text-diff-row",
        ("Y11-C3", "3.4") => "text-diff-distance",
        _ => null
    };
}
