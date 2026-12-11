
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType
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
    public static class BuiltInEvaluatorDefinitionOutputConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType value)
        {
            return value switch
            {
                BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType.Categorical => "CATEGORICAL",
                BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType.Continuous => "CONTINUOUS",
                BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType.Categorical,
                "CONTINUOUS" => BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType.Continuous,
                "FREEFORM" => BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}