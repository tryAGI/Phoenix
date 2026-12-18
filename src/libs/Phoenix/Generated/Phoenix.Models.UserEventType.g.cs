
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserEventType
    {
        /// <summary>
        ///
        /// </summary>
        UserCreated,
        /// <summary>
        ///
        /// </summary>
        UserDeleted,
        /// <summary>
        ///
        /// </summary>
        UserUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserEventType value)
        {
            return value switch
            {
                UserEventType.UserCreated => "user.created",
                UserEventType.UserDeleted => "user.deleted",
                UserEventType.UserUpdated => "user.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserEventType? ToEnum(string value)
        {
            return value switch
            {
                "user.created" => UserEventType.UserCreated,
                "user.deleted" => UserEventType.UserDeleted,
                "user.updated" => UserEventType.UserUpdated,
                _ => null,
            };
        }
    }
}