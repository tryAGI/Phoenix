
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionTagEventAction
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
    public static class DecisionVersionTagEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionTagEventAction value)
        {
            return value switch
            {
                DecisionVersionTagEventAction.Created => "created",
                DecisionVersionTagEventAction.Deleted => "deleted",
                DecisionVersionTagEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionTagEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => DecisionVersionTagEventAction.Created,
                "deleted" => DecisionVersionTagEventAction.Deleted,
                "updated" => DecisionVersionTagEventAction.Updated,
                _ => null,
            };
        }
    }
}