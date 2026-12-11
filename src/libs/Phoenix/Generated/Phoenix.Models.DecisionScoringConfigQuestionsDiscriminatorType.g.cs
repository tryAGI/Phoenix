
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionScoringConfigQuestionsDiscriminatorType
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
    public static class DecisionScoringConfigQuestionsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionScoringConfigQuestionsDiscriminatorType value)
        {
            return value switch
            {
                DecisionScoringConfigQuestionsDiscriminatorType.Choice => "choice",
                DecisionScoringConfigQuestionsDiscriminatorType.Predicate => "predicate",
                DecisionScoringConfigQuestionsDiscriminatorType.Scale => "scale",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionScoringConfigQuestionsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "choice" => DecisionScoringConfigQuestionsDiscriminatorType.Choice,
                "predicate" => DecisionScoringConfigQuestionsDiscriminatorType.Predicate,
                "scale" => DecisionScoringConfigQuestionsDiscriminatorType.Scale,
                _ => null,
            };
        }
    }
}