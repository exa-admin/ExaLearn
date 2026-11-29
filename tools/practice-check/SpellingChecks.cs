using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Imports;
using ExaLearn.Web.Services;

internal static class SpellingChecks
{
    public static async Task RunAsync(Factory factory, LessonPackage full)
    {
        var english = CourseRegistry.GetAllTopics().Where(t => t.SubjectCode == "ENGLISH" && t.YearGroup is >= 3 and <= 5);
        Check(english.SelectMany(t => t.Lessons).All(l => l.Questions.Any(q => q.Options.Length == 1)), "written practice in each English quiz");
        var workshops = english.Where(t => t.Title == "Spelling workshop").ToList();
        Check(workshops.Count == 3 && workshops.All(t => t.Lessons.Length == 2 &&
            t.Lessons.All(l => l.Questions.Length == 10 && l.Questions.All(q => q.Options.Length == 1))), "six ten-word quizzes");

        var learning = new LearningService(factory);
        var practice = new PracticeService(factory, learning);
        var questions = workshops.First().Lessons[0].Questions.Select(q => new PracticeQuestion(q.Prompt, q.Options, 0, q.Explanation)).ToArray();
        var quiz = LessonPackage.Read(PracticeService.Export(new PracticeSet("quiz", "Spelling", questions)));
        var lesson = await practice.ImportAsync(1, 4, 1, 5, full with { Lesson = full.Lesson! with { Questions = questions } }, []);
        Task<PracticeSession> Open() => practice.OpenAsync(1, lesson, 4, "quiz");
        var first = await Open();
        var words = questions.Select((q, i) => (i, word: q.Options[0])).ToDictionary(x => x.i, x => x.word);
        var draft = words.ToDictionary(p => p.Key, p => p.Key < 4 ? p.Value : "misspelt");
        draft[0] = "  " + draft[0].ToUpperInvariant() + " ";
        var marks = await learning.SubmitQuizAsync(1, first, [], null, draft);
        Check(!marks.Passed && marks.CorrectCount == 4 && marks.PointsAwarded == 12 && marks.Spellings is { Count: 10 } &&
            marks.Spellings[0].Correct && !marks.Spellings[4].Correct && marks.Spellings[4].Answer == "misspelt", "per-word feedback and partial points");
        var replay = await learning.SubmitQuizAsync(1, first, [], null, words);
        Check(replay.CorrectCount == 4 && replay.Spellings![4].Answer == "misspelt", "saved results survive a replay with changed input");
        var noGain = await learning.SubmitQuizAsync(1, await Open(), [], null, draft);
        Check(noGain.PointsAwarded == 0, "same result earns no more points");
        var one = await Open();
        var two = await Open();
        var better = await Task.WhenAll(new[] { one, two }.Select(s => Task.Run(() => learning.SubmitQuizAsync(1, s, [], null, words))));
        Check(better.Sum(r => r.PointsAwarded) == 18 && better.All(r => r.CorrectCount == 10 && r.Passed), "improvement paid once");

        var invalid = await Open();
        var blanks = new Dictionary<int, string>(words) { [0] = " " };
        await Reject(() => learning.SubmitQuizAsync(1, invalid, [], null, blanks));
        await Reject(() => learning.SubmitQuizAsync(1, invalid, words.Keys.ToDictionary(i => i, i => 0), null));
        await Reject(() => learning.SubmitQuizAsync(2, invalid, [], null, words));
        Check(Spelling.Matches("THEY’RE", "they're") && !Spelling.Matches("theyre", "they're"), "apostrophes and case");

        var mixed = questions.ToArray();
        mixed[0] = full.Lesson!.Questions[0];
        var mix = quiz with { Sets = [new("quiz", "Mixed", mixed)] };
        await practice.ImportAsync(2, 4, 1, 1, mix, [new("quiz", "Mixed", PracticeService.Original)]);
        var priorPaid = await practice.OpenAsync(2, 1, 4, "quiz");
        var mixedAnswers = words.Where(p => p.Key != 0).ToDictionary();
        var previous = await learning.SubmitQuizAsync(2, priorPaid, new() { [0] = mixed[0].CorrectIndex }, null, mixedAnswers);
        Check(previous.CorrectCount == 10 && previous.PointsAwarded == 0 && previous.Spellings?.Count == 9, "mixed quiz and previous full reward");
        await Reject(() => Task.Run(() => new PracticeSet("iq", "Spelling", questions).Validate()));
        Console.WriteLine("Passed: typed spelling content, imports, per-word feedback, wallet improvements, concurrent retries and mixed quizzes.");
    }

    private static async Task Reject(Func<Task> action)
    {
        try { await action(); }
        catch (InvalidDataException) { return; }
        throw new Exception("Expected spelling validation to reject the submission.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
