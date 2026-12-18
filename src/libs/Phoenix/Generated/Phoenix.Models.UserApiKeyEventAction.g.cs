
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum UserApiKeyEventAction
    {
        /// <summary>
        ///
        /// </summary>
        Created,
        /// <summary>
        ///
        /// </summary>
        Deleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UserApiKeyEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UserApiKeyEventAction value)
        {
            return value switch
            {
                UserApiKeyEventAction.Created => "created",
                UserApiKeyEventAction.Deleted => "deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UserApiKeyEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => UserApiKeyEventAction.Created,
                "deleted" => UserApiKeyEventAction.Deleted,
                _ => null,
            };
        }
    }
}