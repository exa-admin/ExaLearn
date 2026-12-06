using ExaLearn.Web.Data.Entities;

namespace ExaLearn.Web.Data.Curriculum;

public static class IqBankCurriculum
{
    /// <summary>
    /// The whole IQ bank: every question in the bank files in Data/Curriculum/Iq, one file per key stage and
    /// reasoning type. The handful of original questions that used to live here were retired: each key stage
    /// reused the same two pictures and the right answer was always option A.
    /// </summary>
    public static List<IqQuestion> GetQuestions() => CourseRegistry.GetCourseIqQuestions();
}
