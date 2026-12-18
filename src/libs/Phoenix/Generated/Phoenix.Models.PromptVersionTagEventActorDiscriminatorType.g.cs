
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptVersionTagEventActorDiscriminatorType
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
    public static class PromptVersionTagEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptVersionTagEventActorDiscriminatorType value)
        {
            return value switch
            {
                PromptVersionTagEventActorDiscriminatorType.System => "system",
                PromptVersionTagEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                PromptVersionTagEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptVersionTagEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => PromptVersionTagEventActorDiscriminatorType.System,
                "system_api_key" => PromptVersionTagEventActorDiscriminatorType.SystemApiKey,
                "user" => PromptVersionTagEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}