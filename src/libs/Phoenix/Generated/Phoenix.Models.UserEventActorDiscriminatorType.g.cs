
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserEventActorDiscriminatorType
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
    public static class UserEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserEventActorDiscriminatorType value)
        {
            return value switch
            {
                UserEventActorDiscriminatorType.System => "system",
                UserEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                UserEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => UserEventActorDiscriminatorType.System,
                "system_api_key" => UserEventActorDiscriminatorType.SystemApiKey,
                "user" => UserEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}