
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptVersionTagEventAction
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
    public static class PromptVersionTagEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptVersionTagEventAction value)
        {
            return value switch
            {
                PromptVersionTagEventAction.Created => "created",
                PromptVersionTagEventAction.Deleted => "deleted",
                PromptVersionTagEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptVersionTagEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => PromptVersionTagEventAction.Created,
                "deleted" => PromptVersionTagEventAction.Deleted,
                "updated" => PromptVersionTagEventAction.Updated,
                _ => null,
            };
        }
    }
}