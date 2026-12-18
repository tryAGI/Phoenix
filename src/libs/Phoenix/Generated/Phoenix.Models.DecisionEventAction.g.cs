
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionEventAction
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
    public static class DecisionEventActionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionEventAction value)
        {
            return value switch
            {
                DecisionEventAction.Created => "created",
                DecisionEventAction.Deleted => "deleted",
                DecisionEventAction.Updated => "updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionEventAction? ToEnum(string value)
        {
            return value switch
            {
                "created" => DecisionEventAction.Created,
                "deleted" => DecisionEventAction.Deleted,
                "updated" => DecisionEventAction.Updated,
                _ => null,
            };
        }
    }
}