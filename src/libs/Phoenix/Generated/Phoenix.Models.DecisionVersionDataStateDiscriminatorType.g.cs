
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionDataStateDiscriminatorType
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
    public static class DecisionVersionDataStateDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionDataStateDiscriminatorType value)
        {
            return value switch
            {
                DecisionVersionDataStateDiscriminatorType.Json => "json",
                DecisionVersionDataStateDiscriminatorType.Text => "text",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionDataStateDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "json" => DecisionVersionDataStateDiscriminatorType.Json,
                "text" => DecisionVersionDataStateDiscriminatorType.Text,
                _ => null,
            };
        }
    }
}