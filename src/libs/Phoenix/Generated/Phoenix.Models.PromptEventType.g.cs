
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptEventType
    {
        /// <summary>
        ///
        /// </summary>
        PromptCreated,
        /// <summary>
        ///
        /// </summary>
        PromptDeleted,
        /// <summary>
        ///
        /// </summary>
        PromptUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptEventType value)
        {
            return value switch
            {
                PromptEventType.PromptCreated => "prompt.created",
                PromptEventType.PromptDeleted => "prompt.deleted",
                PromptEventType.PromptUpdated => "prompt.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptEventType? ToEnum(string value)
        {
            return value switch
            {
                "prompt.created" => PromptEventType.PromptCreated,
                "prompt.deleted" => PromptEventType.PromptDeleted,
                "prompt.updated" => PromptEventType.PromptUpdated,
                _ => null,
            };
        }
    }
}