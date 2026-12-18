
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxConfigEventAction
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
    public static class SandboxConfigEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxConfigEventAction value)
        {
            return value switch
            {
                SandboxConfigEventAction.Created => "created",
                SandboxConfigEventAction.Deleted => "deleted",
                SandboxConfigEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxConfigEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => SandboxConfigEventAction.Created,
                "deleted" => SandboxConfigEventAction.Deleted,
                "updated" => SandboxConfigEventAction.Updated,
                _ => null,
            };
        }
    }
}