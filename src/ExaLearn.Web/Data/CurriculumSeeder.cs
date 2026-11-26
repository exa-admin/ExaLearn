using System.Text.Json;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data;

public record WorkedStep(string Label, string Detail);

public static class CurriculumSeeder
{
    public static async Task SeedAsync(ExaLearnDbContext db)
    {
        // 1. Ensure all 6 UK core/foundation subjects exist
        var desiredSubjects = new[]
        {
            new Subject { Code = "MATHS", Name = "Maths", AccentHex = "#2563EB", DisplayOrder = 1 },
            new Subject { Code = "ENGLISH", Name = "English", AccentHex = "#D97706", DisplayOrder = 2 },
            new Subject { Code = "SCIENCE", Name = "Science", AccentHex = "#0D9488", DisplayOrder = 3 },
            new Subject { Code = "GEOG", Name = "Geography", AccentHex = "#059669", DisplayOrder = 4 },
            new Subject { Code = "HIST", Name = "History", AccentHex = "#7C3AED", DisplayOrder = 5 },
            new Subject { Code = "COMP", Name = "Computing", AccentHex = "#475569", DisplayOrder = 6 }
        };

        var existingSubjects = await db.Subjects.ToDictionaryAsync(s => s.Code);
        foreach (var ds in desiredSubjects)
        {
            if (!existingSubjects.ContainsKey(ds.Code))
            {
                db.Subjects.Add(ds);
                existingSubjects[ds.Code] = ds;
            }
        }
        await db.SaveChangesAsync();

        var subjectByCode = await db.Subjects.ToDictionaryAsync(s => s.Code);

        // 2. Gather full UK Years 3-11 curriculum specifications
        var allTopicSpecs = new List<TopicSpec>();
        allTopicSpecs.AddRange(MathsKs2Curriculum.GetTopics());
        allTopicSpecs.AddRange(MathsKs3Ks4Curriculum.GetTopics());
        allTopicSpecs.AddRange(EnglishCurriculum.GetTopics());
        allTopicSpecs.AddRange(ScienceCurriculum.GetTopics());
        allTopicSpecs.AddRange(HumanitiesAndComputingCurriculum.GetTopics());

        // Load existing topics/lessons/questions once for fast batched upsert
        var existingTopics = await db.Topics
            .Include(t => t.Lessons)
                .ThenInclude(l => l.QuizQuestions)
            .ToListAsync();

        var topicLookup = existingTopics.ToDictionary(t => (t.SubjectId, t.YearGroup, t.Code));

        foreach (var ts in allTopicSpecs)
        {
            if (!subjectByCode.TryGetValue(ts.SubjectCode, out var subject)) continue;

            int basePoints = ts.YearGroup <= 6 ? 60 : (ts.YearGroup <= 9 ? 80 : 100);
            var key = (subject.Id, ts.YearGroup, ts.Code);

            if (!topicLookup.TryGetValue(key, out var topic))
            {
                topic = new Topic
                {
                    SubjectId = subject.Id,
                    YearGroup = ts.YearGroup,
                    Code = ts.Code,
                    Title = ts.Title,
                    DisplayOrder = ts.DisplayOrder
                };
                db.Topics.Add(topic);
                topicLookup[key] = topic;
            }
            else
            {
                topic.Title = ts.Title;
                topic.DisplayOrder = ts.DisplayOrder;
            }

            var lessonLookup = topic.Lessons.ToDictionary(l => l.Code);
            int order = 1;

            foreach (var ls in ts.Lessons)
            {
                string stepsJson = JsonSerializer.Serialize(ls.Steps);

                if (!lessonLookup.TryGetValue(ls.Code, out var lesson))
                {
                    lesson = new Lesson
                    {
                        Topic = topic,
                        Code = ls.Code,
                        Title = ls.Title,
                        SpecRef = ls.SpecRef,
                        ConceptSummary = ls.ConceptSummary,
                        DiagramSvg = ls.DiagramSvg,
                        DiagramCaption = ls.DiagramCaption,
                        KeyRuleLabel = ls.KeyRuleLabel,
                        KeyRuleFormula = ls.KeyRuleFormula,
                        KeyRuleNote = ls.KeyRuleNote,
                        ExamplePrompt = ls.ExamplePrompt,
                        ExampleStepsJson = stepsJson,
                        CommonPitfall = ls.CommonPitfall,
                        PointsReward = basePoints,
                        DisplayOrder = order++
                    };

                    int qOrder = 1;
                    foreach (var q in ls.Questions)
                    {
                        lesson.QuizQuestions.Add(new QuizQuestion
                        {
                            Prompt = q.Prompt,
                            OptionsJson = JsonSerializer.Serialize(q.Options),
                            CorrectIndex = q.CorrectIndex,
                            Explanation = q.Explanation,
                            OrderIndex = qOrder++
                        });
                    }

                    topic.Lessons.Add(lesson);
                    lessonLookup[ls.Code] = lesson;
                }
                else
                {
                    // Upgrade existing lesson content in-place so existing user progress & plans remain intact
                    lesson.Title = ls.Title;
                    lesson.SpecRef = ls.SpecRef;
                    lesson.ConceptSummary = ls.ConceptSummary;
                    lesson.DiagramSvg = ls.DiagramSvg;
                    lesson.DiagramCaption = ls.DiagramCaption;
                    lesson.KeyRuleLabel = ls.KeyRuleLabel;
                    lesson.KeyRuleFormula = ls.KeyRuleFormula;
                    lesson.KeyRuleNote = ls.KeyRuleNote;
                    lesson.ExamplePrompt = ls.ExamplePrompt;
                    lesson.ExampleStepsJson = stepsJson;
                    lesson.CommonPitfall = ls.CommonPitfall;
                    lesson.PointsReward = basePoints;
                    lesson.DisplayOrder = order++;

                    // Sync quiz questions if count/content upgraded
                    var existingPrompts = lesson.QuizQuestions.Select(q => q.Prompt).ToHashSet();
                    if (lesson.QuizQuestions.Count != ls.Questions.Length || ls.Questions.Any(q => !existingPrompts.Contains(q.Prompt)))
                    {
                        db.QuizQuestions.RemoveRange(lesson.QuizQuestions);
                        lesson.QuizQuestions.Clear();
                        int qOrder = 1;
                        foreach (var q in ls.Questions)
                        {
                            lesson.QuizQuestions.Add(new QuizQuestion
                            {
                                Lesson = lesson,
                                Prompt = q.Prompt,
                                OptionsJson = JsonSerializer.Serialize(q.Options),
                                CorrectIndex = q.CorrectIndex,
                                Explanation = q.Explanation,
                                OrderIndex = qOrder++
                            });
                        }
                    }
                }
            }
        }

        // 3. Upsert CAT4 IQ question bank cleanly
        var existingIqKeys = await db.IqQuestions
            .Select(q => q.KeyStage + "::" + q.Prompt)
            .ToListAsync();
        var iqKeySet = existingIqKeys.ToHashSet();

        foreach (var iq in IqBankCurriculum.GetQuestions())
        {
            if (iqKeySet.Add(iq.KeyStage + "::" + iq.Prompt))
            {
                db.IqQuestions.Add(iq);
            }
        }

        await db.SaveChangesAsync();
    }
}
