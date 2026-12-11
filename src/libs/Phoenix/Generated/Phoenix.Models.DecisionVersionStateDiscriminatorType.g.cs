
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionStateDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Json,
        /// <summary>
        ///
        /// </summary>
        Text,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionVersionStateDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionStateDiscriminatorType value)
        {
            return value switch
            {
                DecisionVersionStateDiscriminatorType.Json => "json",
                DecisionVersionStateDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionStateDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "json" => DecisionVersionStateDiscriminatorType.Json,
                "text" => DecisionVersionStateDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}