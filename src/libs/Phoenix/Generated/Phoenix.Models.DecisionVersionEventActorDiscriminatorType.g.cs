
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionEventActorDiscriminatorType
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
    public static class DecisionVersionEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionEventActorDiscriminatorType value)
        {
            return value switch
            {
                DecisionVersionEventActorDiscriminatorType.System => "system",
                DecisionVersionEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                DecisionVersionEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => DecisionVersionEventActorDiscriminatorType.System,
                "system_api_key" => DecisionVersionEventActorDiscriminatorType.SystemApiKey,
                "user" => DecisionVersionEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}