
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptVersionEventActorDiscriminatorType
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
    public static class PromptVersionEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptVersionEventActorDiscriminatorType value)
        {
            return value switch
            {
                PromptVersionEventActorDiscriminatorType.System => "system",
                PromptVersionEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                PromptVersionEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptVersionEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => PromptVersionEventActorDiscriminatorType.System,
                "system_api_key" => PromptVersionEventActorDiscriminatorType.SystemApiKey,
                "user" => PromptVersionEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}