
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEvaluatorEventType
    {
        /// <summary>
        ///
        /// </summary>
        DatasetEvaluatorCreated,
        /// <summary>
        ///
        /// </summary>
        DatasetEvaluatorDeleted,
        /// <summary>
        ///
        /// </summary>
        DatasetEvaluatorUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DatasetEvaluatorEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEvaluatorEventType value)
        {
            return value switch
            {
                DatasetEvaluatorEventType.DatasetEvaluatorCreated => "dataset_evaluator.created",
                DatasetEvaluatorEventType.DatasetEvaluatorDeleted => "dataset_evaluator.deleted",
                DatasetEvaluatorEventType.DatasetEvaluatorUpdated => "dataset_evaluator.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEvaluatorEventType? ToEnum(string value)
        {
            return value switch
            {
                "dataset_evaluator.created" => DatasetEvaluatorEventType.DatasetEvaluatorCreated,
                "dataset_evaluator.deleted" => DatasetEvaluatorEventType.DatasetEvaluatorDeleted,
                "dataset_evaluator.updated" => DatasetEvaluatorEventType.DatasetEvaluatorUpdated,
                _ => null,
            };
        }
    }
}