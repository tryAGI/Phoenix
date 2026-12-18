
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEvaluatorEventAction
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
    public static class DatasetEvaluatorEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEvaluatorEventAction value)
        {
            return value switch
            {
                DatasetEvaluatorEventAction.Created => "created",
                DatasetEvaluatorEventAction.Deleted => "deleted",
                DatasetEvaluatorEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEvaluatorEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => DatasetEvaluatorEventAction.Created,
                "deleted" => DatasetEvaluatorEventAction.Deleted,
                "updated" => DatasetEvaluatorEventAction.Updated,
                _ => null,
            };
        }
    }
}