
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEvaluatorEventType
    {
        /// <summary>
        ///
        /// </summary>
        ProjectEvaluatorCreated,
        /// <summary>
        ///
        /// </summary>
        ProjectEvaluatorDeleted,
        /// <summary>
        ///
        /// </summary>
        ProjectEvaluatorUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectEvaluatorEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEvaluatorEventType value)
        {
            return value switch
            {
                ProjectEvaluatorEventType.ProjectEvaluatorCreated => "project_evaluator.created",
                ProjectEvaluatorEventType.ProjectEvaluatorDeleted => "project_evaluator.deleted",
                ProjectEvaluatorEventType.ProjectEvaluatorUpdated => "project_evaluator.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEvaluatorEventType? ToEnum(string value)
        {
            return value switch
            {
                "project_evaluator.created" => ProjectEvaluatorEventType.ProjectEvaluatorCreated,
                "project_evaluator.deleted" => ProjectEvaluatorEventType.ProjectEvaluatorDeleted,
                "project_evaluator.updated" => ProjectEvaluatorEventType.ProjectEvaluatorUpdated,
                _ => null,
            };
        }
    }
}