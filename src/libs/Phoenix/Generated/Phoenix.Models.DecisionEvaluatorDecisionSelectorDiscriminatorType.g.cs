
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionEvaluatorDecisionSelectorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Latest,
        /// <summary>
        ///
        /// </summary>
        Version,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionEvaluatorDecisionSelectorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionEvaluatorDecisionSelectorDiscriminatorType value)
        {
            return value switch
            {
                DecisionEvaluatorDecisionSelectorDiscriminatorType.Latest => "latest",
                DecisionEvaluatorDecisionSelectorDiscriminatorType.Version => "version",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionEvaluatorDecisionSelectorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "latest" => DecisionEvaluatorDecisionSelectorDiscriminatorType.Latest,
                "version" => DecisionEvaluatorDecisionSelectorDiscriminatorType.Version,
                _ => null,
            };
        }
    }
}