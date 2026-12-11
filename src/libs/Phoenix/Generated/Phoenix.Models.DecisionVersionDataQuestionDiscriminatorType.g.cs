
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionVersionDataQuestionDiscriminatorType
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
    public static class DecisionVersionDataQuestionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionVersionDataQuestionDiscriminatorType value)
        {
            return value switch
            {
                DecisionVersionDataQuestionDiscriminatorType.Choice => "choice",
                DecisionVersionDataQuestionDiscriminatorType.Predicate => "predicate",
                DecisionVersionDataQuestionDiscriminatorType.Scale => "scale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionVersionDataQuestionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionVersionDataQuestionDiscriminatorType.Choice,
                "predicate" => DecisionVersionDataQuestionDiscriminatorType.Predicate,
                "scale" => DecisionVersionDataQuestionDiscriminatorType.Scale,
                _ => null,
            };
        }
    }
}