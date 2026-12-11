
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateCodeEvaluatorRequestOutputConfigDiscriminatorType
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
    public static class CreateCodeEvaluatorRequestOutputConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateCodeEvaluatorRequestOutputConfigDiscriminatorType value)
        {
            return value switch
            {
                CreateCodeEvaluatorRequestOutputConfigDiscriminatorType.Categorical => "CATEGORICAL",
                CreateCodeEvaluatorRequestOutputConfigDiscriminatorType.Continuous => "CONTINUOUS",
                CreateCodeEvaluatorRequestOutputConfigDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateCodeEvaluatorRequestOutputConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => CreateCodeEvaluatorRequestOutputConfigDiscriminatorType.Categorical,
                "CONTINUOUS" => CreateCodeEvaluatorRequestOutputConfigDiscriminatorType.Continuous,
                "FREEFORM" => CreateCodeEvaluatorRequestOutputConfigDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}