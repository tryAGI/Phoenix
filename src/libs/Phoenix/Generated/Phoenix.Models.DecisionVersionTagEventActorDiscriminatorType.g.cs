
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionTagEventActorDiscriminatorType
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
    public static class DecisionVersionTagEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionTagEventActorDiscriminatorType value)
        {
            return value switch
            {
                DecisionVersionTagEventActorDiscriminatorType.System => "system",
                DecisionVersionTagEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                DecisionVersionTagEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionTagEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => DecisionVersionTagEventActorDiscriminatorType.System,
                "system_api_key" => DecisionVersionTagEventActorDiscriminatorType.SystemApiKey,
                "user" => DecisionVersionTagEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}