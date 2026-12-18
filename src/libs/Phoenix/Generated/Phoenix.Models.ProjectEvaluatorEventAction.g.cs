
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEvaluatorEventAction
    {
        /// <summary>
        ///
        /// </summary>
        Created,
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Updated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectEvaluatorEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEvaluatorEventAction value)
        {
            return value switch
            {
                ProjectEvaluatorEventAction.Created => "created",
                ProjectEvaluatorEventAction.Deleted => "deleted",
                ProjectEvaluatorEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEvaluatorEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => ProjectEvaluatorEventAction.Created,
                "deleted" => ProjectEvaluatorEventAction.Deleted,
                "updated" => ProjectEvaluatorEventAction.Updated,
                _ => null,
            };
        }
    }
}