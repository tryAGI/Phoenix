
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CodeEvaluatorVersionRequestOutputConfigDiscriminatorType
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
    public static class CodeEvaluatorVersionRequestOutputConfigDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CodeEvaluatorVersionRequestOutputConfigDiscriminatorType value)
        {
            return value switch
            {
                CodeEvaluatorVersionRequestOutputConfigDiscriminatorType.Categorical => "CATEGORICAL",
                CodeEvaluatorVersionRequestOutputConfigDiscriminatorType.Continuous => "CONTINUOUS",
                CodeEvaluatorVersionRequestOutputConfigDiscriminatorType.Freeform => "FREEFORM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CodeEvaluatorVersionRequestOutputConfigDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "CATEGORICAL" => CodeEvaluatorVersionRequestOutputConfigDiscriminatorType.Categorical,
                "CONTINUOUS" => CodeEvaluatorVersionRequestOutputConfigDiscriminatorType.Continuous,
                "FREEFORM" => CodeEvaluatorVersionRequestOutputConfigDiscriminatorType.Freeform,
                _ => null,
            };
        }
    }
}