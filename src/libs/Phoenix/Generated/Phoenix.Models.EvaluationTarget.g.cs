
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluationTarget
    {
        /// <summary>
        ///
        /// </summary>
        Session,
        /// <summary>
        ///
        /// </summary>
        Span,
        /// <summary>
        ///
        /// </summary>
        Trace,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationTargetExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationTarget value)
        {
            return value switch
            {
                EvaluationTarget.Session => "SESSION",
                EvaluationTarget.Span => "SPAN",
                EvaluationTarget.Trace => "TRACE",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationTarget? ToEnum(string value)
        {
            return value switch
            {
                "SESSION" => EvaluationTarget.Session,
                "SPAN" => EvaluationTarget.Span,
                "TRACE" => EvaluationTarget.Trace,
                _ => null,
            };
        }
    }
}