
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptVersionTagEventType
    {
        /// <summary>
        ///
        /// </summary>
        PromptVersionTagCreated,
        /// <summary>
        ///
        /// </summary>
        PromptVersionTagDeleted,
        /// <summary>
        ///
        /// </summary>
        PromptVersionTagUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PromptVersionTagEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptVersionTagEventType value)
        {
            return value switch
            {
                PromptVersionTagEventType.PromptVersionTagCreated => "prompt_version_tag.created",
                PromptVersionTagEventType.PromptVersionTagDeleted => "prompt_version_tag.deleted",
                PromptVersionTagEventType.PromptVersionTagUpdated => "prompt_version_tag.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptVersionTagEventType? ToEnum(string value)
        {
            return value switch
            {
                "prompt_version_tag.created" => PromptVersionTagEventType.PromptVersionTagCreated,
                "prompt_version_tag.deleted" => PromptVersionTagEventType.PromptVersionTagDeleted,
                "prompt_version_tag.updated" => PromptVersionTagEventType.PromptVersionTagUpdated,
                _ => null,
            };
        }
    }
}