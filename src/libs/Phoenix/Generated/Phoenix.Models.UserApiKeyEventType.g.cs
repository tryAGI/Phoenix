
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserApiKeyEventType
    {
        /// <summary>
        ///
        /// </summary>
        UserApiKeyCreated,
        /// <summary>
        ///
        /// </summary>
        UserApiKeyDeleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserApiKeyEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserApiKeyEventType value)
        {
            return value switch
            {
                UserApiKeyEventType.UserApiKeyCreated => "user_api_key.created",
                UserApiKeyEventType.UserApiKeyDeleted => "user_api_key.deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserApiKeyEventType? ToEnum(string value)
        {
            return value switch
            {
                "user_api_key.created" => UserApiKeyEventType.UserApiKeyCreated,
                "user_api_key.deleted" => UserApiKeyEventType.UserApiKeyDeleted,
                _ => null,
            };
        }
    }
}