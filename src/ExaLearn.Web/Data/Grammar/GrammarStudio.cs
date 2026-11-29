using ExaLearn.Web.Data.Curriculum;

namespace ExaLearn.Web.Data.Grammar;

public sealed record PrepTopic(string Key, string Strand, string Title, string[] Labels, string Method, string Task,
    string[] Signals, GrammarItem[][] Levels)
{
    public string Subject => "PREP-" + Strand;
    public string CourseId(int year) => $"prep-{Key}-{year}";
    public GrammarItem[] Bank(int year) => Levels[year - 3];
    public bool Available(string school) => GrammarCatalogue.Track(Subject, school) == school;
    public SubjectProject Course(int year)
    {
        var questions = Bank(year);
        ProjectEvidence Example(int index, string label)
        {
            var q = questions[index];
            return new(label, $"{q.Prompt}\n{q.Figure}\n{q.Answers[0]}\n{q.Explanation}".Replace("\n\n","\n"));
        }
        ProjectLesson Lesson(int index, string label, string task)
        {
            var q = questions[index];
            return new(label, Method, task, q.Prompt + (q.Figure == "" ? "" : "\n" + q.Figure),
                q.Options, q.Answers[0], q.Explanation);
        }
        return new(CourseId(year), year, Subject, Title, Labels[year-3], "Worked examples",
            [Example(20, "Follow the method"), Example(9, "Check a second example")], [],
            [Lesson(21, Labels[year-3], Task), Lesson(10, $"Apply {Title.ToLowerInvariant()}", $"Solve the checkpoint independently. {Task} Explain why one of the other answers fails.")]);
    }
}

public static class GrammarStudio
{
    public static IReadOnlyList<PrepTopic> Topics { get; } = GrammarResources.Read<PrepTopic>("studio");
    public static IEnumerable<PrepTopic> For(string school) => Topics.Where(t => t.Available(school));
    public static string QuizId(string school, int year, string topic, int set) => $"quiz-{school}-{year}-{topic}-{set}-v1";
    public static PrepTopic? Find(string? key) => Topics.FirstOrDefault(t => t.Key == key);
    public static IEnumerable<SubjectProject> Courses() => Topics.SelectMany(t => Enumerable.Range(3,4).Select(t.Course));

    public static IEnumerable<GrammarPaper> Papers()
    {
        foreach (var school in new[] { "reading","salisbury" })
        foreach (var year in Enumerable.Range(3,4))
        {
            var topics = For(school).ToArray();
            foreach (var topic in topics)
            foreach (var set in Enumerable.Range(1,2))
                yield return new(QuizId(school,year,topic.Key,set), school, year, $"{topic.Title} · Quiz {(set == 1 ? "A" : "B")}",
                    10, topic.Method, topic.Bank(year).Skip((set-1)*10).Take(10).ToArray());
            for (var form = 0; form < 4; form++)
            {
                bool words = form % 2 == 0;
                var pool = school == "reading" ? topics : topics.Where(t => words ? t.Strand is "ENG" or "VR" : t.Strand is "MAT" or "NVR").ToArray();
                int size = new[] { 15, 20, 30, 40 }[year-3];
                string name = school == "reading" ? $"Mixed assessment {form+1}" : $"{(words ? "English & verbal reasoning" : "Maths & non-verbal reasoning")} · Test {(form < 2 ? "A" : "B")}";
                var items = new List<GrammarItem>();
                for (var i = 0; i < size; i++)
                {
                    var topic = pool[(i+form)%pool.Length];
                    var q = topic.Bank(year)[(i/pool.Length + form*5 + Array.IndexOf(topics,topic))%24];
                    if (school == "reading" && i%3 == 0 && topic.Strand == "MAT")
                        q = q with { Options = [], Answers = [q.Answers[0], q.Answers[0].Split(' ')[0]] };
                    items.Add(q);
                }
                yield return new($"test-{school}-{year}-{form+1}-v1",school,year,name,
                    year >= 5 && school == "salisbury" ? 45 : size+2,
                    school=="reading" ? "Work across English, mathematics and wider curriculum topics. Include the units requested in short answers." :
                    "Work through both subjects. Record one answer for each question and use spare time to check the questions you found tricky.",items.ToArray());
            }
        }
    }
}
