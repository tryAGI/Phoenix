
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionQuestionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Choice,
        /// <summary>
        ///
        /// </summary>
        Predicate,
        /// <summary>
        ///
        /// </summary>
        Scale,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionVersionQuestionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionQuestionDiscriminatorType value)
        {
            return value switch
            {
                DecisionVersionQuestionDiscriminatorType.Choice => "choice",
                DecisionVersionQuestionDiscriminatorType.Predicate => "predicate",
                DecisionVersionQuestionDiscriminatorType.Scale => "scale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionQuestionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionVersionQuestionDiscriminatorType.Choice,
                "predicate" => DecisionVersionQuestionDiscriminatorType.Predicate,
                "scale" => DecisionVersionQuestionDiscriminatorType.Scale,
                _ => null,
            };
        }
    }
}