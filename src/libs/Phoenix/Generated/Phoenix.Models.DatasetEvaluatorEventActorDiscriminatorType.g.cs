
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEvaluatorEventActorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        SystemApiKey,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DatasetEvaluatorEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEvaluatorEventActorDiscriminatorType value)
        {
            return value switch
            {
                DatasetEvaluatorEventActorDiscriminatorType.System => "system",
                DatasetEvaluatorEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                DatasetEvaluatorEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEvaluatorEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => DatasetEvaluatorEventActorDiscriminatorType.System,
                "system_api_key" => DatasetEvaluatorEventActorDiscriminatorType.SystemApiKey,
                "user" => DatasetEvaluatorEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}