
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionTagEventType
    {
        /// <summary>
        ///
        /// </summary>
        DecisionVersionTagCreated,
        /// <summary>
        ///
        /// </summary>
        DecisionVersionTagDeleted,
        /// <summary>
        ///
        /// </summary>
        DecisionVersionTagUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionVersionTagEventTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionTagEventType value)
        {
            return value switch
            {
                DecisionVersionTagEventType.DecisionVersionTagCreated => "decision_version_tag.created",
                DecisionVersionTagEventType.DecisionVersionTagDeleted => "decision_version_tag.deleted",
                DecisionVersionTagEventType.DecisionVersionTagUpdated => "decision_version_tag.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionTagEventType? ToEnum(string value)
        {
            return value switch
            {
                "decision_version_tag.created" => DecisionVersionTagEventType.DecisionVersionTagCreated,
                "decision_version_tag.deleted" => DecisionVersionTagEventType.DecisionVersionTagDeleted,
                "decision_version_tag.updated" => DecisionVersionTagEventType.DecisionVersionTagUpdated,
                _ => null,
            };
        }
    }
}