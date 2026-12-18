
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum SystemApiKeyEventActorDiscriminatorType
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
    public static class SystemApiKeyEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SystemApiKeyEventActorDiscriminatorType value)
        {
            return value switch
            {
                SystemApiKeyEventActorDiscriminatorType.System => "system",
                SystemApiKeyEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                SystemApiKeyEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SystemApiKeyEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => SystemApiKeyEventActorDiscriminatorType.System,
                "system_api_key" => SystemApiKeyEventActorDiscriminatorType.SystemApiKey,
                "user" => SystemApiKeyEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}