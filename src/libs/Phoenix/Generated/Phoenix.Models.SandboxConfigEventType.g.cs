
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxConfigEventType
    {
        /// <summary>
        ///
        /// </summary>
        SandboxConfigCreated,
        /// <summary>
        ///
        /// </summary>
        SandboxConfigDeleted,
        /// <summary>
        ///
        /// </summary>
        SandboxConfigUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SandboxConfigEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxConfigEventType value)
        {
            return value switch
            {
                SandboxConfigEventType.SandboxConfigCreated => "sandbox_config.created",
                SandboxConfigEventType.SandboxConfigDeleted => "sandbox_config.deleted",
                SandboxConfigEventType.SandboxConfigUpdated => "sandbox_config.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxConfigEventType? ToEnum(string value)
        {
            return value switch
            {
                "sandbox_config.created" => SandboxConfigEventType.SandboxConfigCreated,
                "sandbox_config.deleted" => SandboxConfigEventType.SandboxConfigDeleted,
                "sandbox_config.updated" => SandboxConfigEventType.SandboxConfigUpdated,
                _ => null,
            };
        }
    }
}