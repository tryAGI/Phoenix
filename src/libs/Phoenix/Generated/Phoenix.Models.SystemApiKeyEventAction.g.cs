
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum SystemApiKeyEventAction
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
    public static class SystemApiKeyEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SystemApiKeyEventAction value)
        {
            return value switch
            {
                SystemApiKeyEventAction.Created => "created",
                SystemApiKeyEventAction.Deleted => "deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SystemApiKeyEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => SystemApiKeyEventAction.Created,
                "deleted" => SystemApiKeyEventAction.Deleted,
                _ => null,
            };
        }
    }
}