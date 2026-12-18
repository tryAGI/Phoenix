
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PromptEventAction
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
    public static class PromptEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PromptEventAction value)
        {
            return value switch
            {
                PromptEventAction.Created => "created",
                PromptEventAction.Deleted => "deleted",
                PromptEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PromptEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => PromptEventAction.Created,
                "deleted" => PromptEventAction.Deleted,
                "updated" => PromptEventAction.Updated,
                _ => null,
            };
        }
    }
}