
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorEventActorDiscriminatorType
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
    public static class EvaluatorEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorEventActorDiscriminatorType value)
        {
            return value switch
            {
                EvaluatorEventActorDiscriminatorType.System => "system",
                EvaluatorEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                EvaluatorEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => EvaluatorEventActorDiscriminatorType.System,
                "system_api_key" => EvaluatorEventActorDiscriminatorType.SystemApiKey,
                "user" => EvaluatorEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}