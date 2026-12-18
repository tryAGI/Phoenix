
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorEventAction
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
    public static class EvaluatorEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorEventAction value)
        {
            return value switch
            {
                EvaluatorEventAction.Created => "created",
                EvaluatorEventAction.Deleted => "deleted",
                EvaluatorEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => EvaluatorEventAction.Created,
                "deleted" => EvaluatorEventAction.Deleted,
                "updated" => EvaluatorEventAction.Updated,
                _ => null,
            };
        }
    }
}