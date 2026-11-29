using System.Text.Json;
using ExaLearn.Web.Data.Curriculum;
using ExaLearn.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExaLearn.Web.Data;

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

        // 2. Gather full UK Years 3-11 curriculum specifications: the original topic lists, with each
        //    full-year course topic (Data/Curriculum/Courses) added or replacing the topic it upgrades.
        var allTopicSpecs = CourseRegistry.GetAllTopics();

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

            var lessonLookup = topic.Lessons.Where(l => l.OwnerFamilyId == null).ToDictionary(l => l.Code);
            int order = 1;

            foreach (var ls in ts.Lessons)
            {
                string stepsJson = JsonSerializer.Serialize(ls.Steps);
                string? summaryKeysJson = ls.SummaryKeyPoints is { Length: > 0 }
                    ? JsonSerializer.Serialize(ls.SummaryKeyPoints)
                    : null;
                string? experimentJson = ls.Experiment is not null
                    ? JsonSerializer.Serialize(ls.Experiment)
                    : null;

                if (!lessonLookup.TryGetValue(ls.Code, out var lesson))
                {
                    lesson = new Lesson
                    {
                        Topic = topic,
                        Code = ls.Code,
                        Title = ls.Title,
                        SpecRef = ls.SpecRef,
                        ConceptSummary = ls.ConceptSummary,
                        DiagramSvg = ls.RenderDiagram(),
                        DiagramCaption = ls.DiagramCaption,
                        KeyRuleLabel = ls.KeyRuleLabel,
                        KeyRuleFormula = ls.KeyRuleFormula,
                        KeyRuleNote = ls.KeyRuleNote,
                        ExamplePrompt = ls.ExamplePrompt,
                        ExampleStepsJson = stepsJson,
                        CommonPitfall = ls.CommonPitfall,
                        StoryPassage = ls.StoryPassage,
                        SummaryKeyPointsJson = summaryKeysJson,
                        ExperimentJson = experimentJson,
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
                    lesson.DiagramSvg = ls.RenderDiagram();
                    lesson.DiagramCaption = ls.DiagramCaption;
                    lesson.KeyRuleLabel = ls.KeyRuleLabel;
                    lesson.KeyRuleFormula = ls.KeyRuleFormula;
                    lesson.KeyRuleNote = ls.KeyRuleNote;
                    lesson.ExamplePrompt = ls.ExamplePrompt;
                    lesson.ExampleStepsJson = stepsJson;
                    lesson.CommonPitfall = ls.CommonPitfall;
                    lesson.StoryPassage = ls.StoryPassage;
                    lesson.SummaryKeyPointsJson = summaryKeysJson;
                    lesson.ExperimentJson = experimentJson;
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
