
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum SystemApiKeyEventType
    {
        /// <summary>
        ///
        /// </summary>
        SystemApiKeyCreated,
        /// <summary>
        ///
        /// </summary>
        SystemApiKeyDeleted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SystemApiKeyEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SystemApiKeyEventType value)
        {
            return value switch
            {
                SystemApiKeyEventType.SystemApiKeyCreated => "system_api_key.created",
                SystemApiKeyEventType.SystemApiKeyDeleted => "system_api_key.deleted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SystemApiKeyEventType? ToEnum(string value)
        {
            return value switch
            {
                "system_api_key.created" => SystemApiKeyEventType.SystemApiKeyCreated,
                "system_api_key.deleted" => SystemApiKeyEventType.SystemApiKeyDeleted,
                _ => null,
            };
        }
    }
}