
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEvaluatorEvaluatorType
    {
        /// <summary>
        ///
        /// </summary>
        Builtin,
        /// <summary>
        ///
        /// </summary>
        Code,
        /// <summary>
        ///
        /// </summary>
        Decision,
        /// <summary>
        ///
        /// </summary>
        Llm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ProjectEvaluatorEvaluatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEvaluatorEvaluatorType value)
        {
            return value switch
            {
                ProjectEvaluatorEvaluatorType.Builtin => "builtin",
                ProjectEvaluatorEvaluatorType.Code => "code",
                ProjectEvaluatorEvaluatorType.Decision => "decision",
                ProjectEvaluatorEvaluatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEvaluatorEvaluatorType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => ProjectEvaluatorEvaluatorType.Builtin,
                "code" => ProjectEvaluatorEvaluatorType.Code,
                "decision" => ProjectEvaluatorEvaluatorType.Decision,
                "llm" => ProjectEvaluatorEvaluatorType.Llm,
                _ => null,
            };
        }
    }
}