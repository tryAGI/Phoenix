
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserApiKeyEventActorDiscriminatorType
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
    public static class UserApiKeyEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserApiKeyEventActorDiscriminatorType value)
        {
            return value switch
            {
                UserApiKeyEventActorDiscriminatorType.System => "system",
                UserApiKeyEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                UserApiKeyEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserApiKeyEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => UserApiKeyEventActorDiscriminatorType.System,
                "system_api_key" => UserApiKeyEventActorDiscriminatorType.SystemApiKey,
                "user" => UserApiKeyEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}