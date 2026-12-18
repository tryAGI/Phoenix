
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserEventAction
    {
        /// <summary>
        ///
        /// </summary>
        Created,
        /// <summary>
        ///
        /// </summary>
        Deleted,
        /// <summary>
        ///
        /// </summary>
        Updated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserEventAction value)
        {
            return value switch
            {
                UserEventAction.Created => "created",
                UserEventAction.Deleted => "deleted",
                UserEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => UserEventAction.Created,
                "deleted" => UserEventAction.Deleted,
                "updated" => UserEventAction.Updated,
                _ => null,
            };
        }
    }
}