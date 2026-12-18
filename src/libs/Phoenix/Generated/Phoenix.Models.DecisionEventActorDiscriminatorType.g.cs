
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionEventActorDiscriminatorType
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
    public static class DecisionEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionEventActorDiscriminatorType value)
        {
            return value switch
            {
                DecisionEventActorDiscriminatorType.System => "system",
                DecisionEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                DecisionEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => DecisionEventActorDiscriminatorType.System,
                "system_api_key" => DecisionEventActorDiscriminatorType.SystemApiKey,
                "user" => DecisionEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}