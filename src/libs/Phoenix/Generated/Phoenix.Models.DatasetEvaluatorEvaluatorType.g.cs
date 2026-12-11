
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEvaluatorEvaluatorType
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
    public static class DatasetEvaluatorEvaluatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEvaluatorEvaluatorType value)
        {
            return value switch
            {
                DatasetEvaluatorEvaluatorType.Builtin => "builtin",
                DatasetEvaluatorEvaluatorType.Code => "code",
                DatasetEvaluatorEvaluatorType.Decision => "decision",
                DatasetEvaluatorEvaluatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEvaluatorEvaluatorType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => DatasetEvaluatorEvaluatorType.Builtin,
                "code" => DatasetEvaluatorEvaluatorType.Code,
                "decision" => DatasetEvaluatorEvaluatorType.Decision,
                "llm" => DatasetEvaluatorEvaluatorType.Llm,
                _ => null,
            };
        }
    }
}