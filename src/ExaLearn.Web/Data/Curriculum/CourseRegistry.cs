using System.Reflection;
using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum;

/// <summary>
/// Collects every topic and reasoning question the app teaches.
///
/// The original topic lists (MathsKs2Curriculum, EnglishCurriculum and the rest) are the base. On top of
/// them sit the full-year course topics in Data/Curriculum/Courses: each is one static class in the
/// <see cref="CoursesNamespace"/> namespace with a <c>public static TopicSpec Topic</c> property. A course
/// topic with the same subject, year and code as an original topic replaces it (an upgrade that keeps
/// every lesson code, so children's progress still matches); any other course topic is added. Reasoning
/// questions work the same way: static classes in <see cref="IqNamespace"/> with a
/// <c>public static List&lt;IqQuestion&gt; Questions</c> property are added to the IQ bank.
///
/// New files are found by reflection, so adding a topic never means editing a list here.
/// </summary>
public static class CourseRegistry
{
    public const string CoursesNamespace = "ExaLearn.Web.Data.Curriculum.Courses";
    public const string IqNamespace = "ExaLearn.Web.Data.Curriculum.Iq";

    /// <summary>The original topic lists, before any course topic is applied.</summary>
    public static List<TopicSpec> GetLegacyTopics()
    {
        var list = new List<TopicSpec>();
        list.AddRange(MathsKs2Curriculum.GetTopics());
        list.AddRange(MathsKs3Ks4Curriculum.GetTopics());
        list.AddRange(EnglishCurriculum.GetTopics());
        list.AddRange(ScienceCurriculum.GetTopics());
        list.AddRange(HumanitiesAndComputingCurriculum.GetTopics());
        list.AddRange(DeepEnrichmentCurriculum.GetTopics());
        return list;
    }

    /// <summary>Every course topic found in the given assembly (this app's by default).</summary>
    public static List<TopicSpec> GetCourseTopics(Assembly? assembly = null) =>
        StaticClassesIn(assembly, CoursesNamespace)
            .Select(t => t.GetProperty("Topic", BindingFlags.Public | BindingFlags.Static))
            .Where(p => p is not null && p.PropertyType == typeof(TopicSpec))
            .Select(p => (TopicSpec)p!.GetValue(null)!)
            .OrderBy(t => t.YearGroup).ThenBy(t => t.SubjectCode, StringComparer.Ordinal).ThenBy(t => t.DisplayOrder)
            .ToList();

    /// <summary>Every reasoning question found in the given assembly's IQ bank classes.</summary>
    public static List<IqQuestion> GetCourseIqQuestions(Assembly? assembly = null) =>
        StaticClassesIn(assembly, IqNamespace)
            .OrderBy(t => t.FullName, StringComparer.Ordinal)
            .Select(t => t.GetProperty("Questions", BindingFlags.Public | BindingFlags.Static))
            .Where(p => p is not null && typeof(IEnumerable<IqQuestion>).IsAssignableFrom(p.PropertyType))
            .SelectMany(p => (IEnumerable<IqQuestion>)p!.GetValue(null)!)
            .ToList();

    /// <summary>The topics the app seeds: the original lists with every course topic applied.</summary>
    public static List<TopicSpec> GetAllTopics() => Merge(GetLegacyTopics(), GetCourseTopics());

    /// <summary>
    /// Applies course topics over the original ones. A course topic replaces the original topic with the
    /// same subject, year and code, in the same place in the list; other course topics are appended.
    /// </summary>
    public static List<TopicSpec> Merge(IEnumerable<TopicSpec> legacy, IEnumerable<TopicSpec> courses)
    {
        var byKey = new Dictionary<(string Subject, int Year, string Code), TopicSpec>();
        var order = new List<(string Subject, int Year, string Code)>();

        foreach (var t in legacy)
        {
            var key = (t.SubjectCode, t.YearGroup, t.Code);
            if (byKey.TryAdd(key, t)) order.Add(key);
        }

        foreach (var t in courses)
        {
            var key = (t.SubjectCode, t.YearGroup, t.Code);
            if (!byKey.ContainsKey(key)) order.Add(key);
            byKey[key] = t;
        }

        return order.Select(k => byKey[k]).ToList();
    }

    private static IEnumerable<Type> StaticClassesIn(Assembly? assembly, string ns) =>
        (assembly ?? typeof(CourseRegistry).Assembly)
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: true, IsSealed: true, Namespace: not null }
                        && (t.Namespace == ns || t.Namespace.StartsWith(ns + ".", StringComparison.Ordinal)));
}
