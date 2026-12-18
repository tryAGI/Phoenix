
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorEventDataEvaluatorDiscriminatorType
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
    public static class EvaluatorEventDataEvaluatorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorEventDataEvaluatorDiscriminatorType value)
        {
            return value switch
            {
                EvaluatorEventDataEvaluatorDiscriminatorType.Builtin => "builtin",
                EvaluatorEventDataEvaluatorDiscriminatorType.Code => "code",
                EvaluatorEventDataEvaluatorDiscriminatorType.Decision => "decision",
                EvaluatorEventDataEvaluatorDiscriminatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorEventDataEvaluatorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => EvaluatorEventDataEvaluatorDiscriminatorType.Builtin,
                "code" => EvaluatorEventDataEvaluatorDiscriminatorType.Code,
                "decision" => EvaluatorEventDataEvaluatorDiscriminatorType.Decision,
                "llm" => EvaluatorEventDataEvaluatorDiscriminatorType.Llm,
                _ => null,
            };
        }
    }
}