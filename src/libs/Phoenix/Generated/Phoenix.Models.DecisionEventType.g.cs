
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionEventType
    {
        /// <summary>
        ///
        /// </summary>
        DecisionCreated,
        /// <summary>
        ///
        /// </summary>
        DecisionDeleted,
        /// <summary>
        ///
        /// </summary>
        DecisionUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionEventType value)
        {
            return value switch
            {
                DecisionEventType.DecisionCreated => "decision.created",
                DecisionEventType.DecisionDeleted => "decision.deleted",
                DecisionEventType.DecisionUpdated => "decision.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionEventType? ToEnum(string value)
        {
            return value switch
            {
                "decision.created" => DecisionEventType.DecisionCreated,
                "decision.deleted" => DecisionEventType.DecisionDeleted,
                "decision.updated" => DecisionEventType.DecisionUpdated,
                _ => null,
            };
        }
    }
}