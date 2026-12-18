
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorEventType
    {
        /// <summary>
        ///
        /// </summary>
        EvaluatorCreated,
        /// <summary>
        ///
        /// </summary>
        EvaluatorDeleted,
        /// <summary>
        ///
        /// </summary>
        EvaluatorUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluatorEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorEventType value)
        {
            return value switch
            {
                EvaluatorEventType.EvaluatorCreated => "evaluator.created",
                EvaluatorEventType.EvaluatorDeleted => "evaluator.deleted",
                EvaluatorEventType.EvaluatorUpdated => "evaluator.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorEventType? ToEnum(string value)
        {
            return value switch
            {
                "evaluator.created" => EvaluatorEventType.EvaluatorCreated,
                "evaluator.deleted" => EvaluatorEventType.EvaluatorDeleted,
                "evaluator.updated" => EvaluatorEventType.EvaluatorUpdated,
                _ => null,
            };
        }
    }
}