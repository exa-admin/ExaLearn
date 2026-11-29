namespace ExaLearn.Web.Data;

/// <summary>One step of a lesson's worked example: a short label and the working for that step.</summary>
public record WorkedStep(string Label, string Detail);
