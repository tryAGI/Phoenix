
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptEventActorDiscriminatorType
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
    public static class PromptEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptEventActorDiscriminatorType value)
        {
            return value switch
            {
                PromptEventActorDiscriminatorType.System => "system",
                PromptEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                PromptEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => PromptEventActorDiscriminatorType.System,
                "system_api_key" => PromptEventActorDiscriminatorType.SystemApiKey,
                "user" => PromptEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}