
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DecisionEvaluatorDefinitionOutputConfigDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Categorical,
        /// <summary>
        ///
        /// </summary>
        Continuous,
        /// <summary>
        ///
        /// </summary>
        Freeform,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DecisionEvaluatorDefinitionOutputConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DecisionEvaluatorDefinitionOutputConfigDiscriminatorType value)
        {
            return value switch
            {
                DecisionEvaluatorDefinitionOutputConfigDiscriminatorType.Categorical => "CATEGORICAL",
                DecisionEvaluatorDefinitionOutputConfigDiscriminatorType.Continuous => "CONTINUOUS",
                DecisionEvaluatorDefinitionOutputConfigDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DecisionEvaluatorDefinitionOutputConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => DecisionEvaluatorDefinitionOutputConfigDiscriminatorType.Categorical,
                "CONTINUOUS" => DecisionEvaluatorDefinitionOutputConfigDiscriminatorType.Continuous,
                "FREEFORM" => DecisionEvaluatorDefinitionOutputConfigDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}