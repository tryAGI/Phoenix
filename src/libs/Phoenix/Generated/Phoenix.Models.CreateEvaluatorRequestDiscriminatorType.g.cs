
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CreateEvaluatorRequestDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Code,
        /// <summary>
        ///
        /// </summary>
        Decision,
        /// <summary>
        ///
        /// </summary>
        Llm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateEvaluatorRequestDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateEvaluatorRequestDiscriminatorType value)
        {
            return value switch
            {
                CreateEvaluatorRequestDiscriminatorType.Code => "code",
                CreateEvaluatorRequestDiscriminatorType.Decision => "decision",
                CreateEvaluatorRequestDiscriminatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateEvaluatorRequestDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "code" => CreateEvaluatorRequestDiscriminatorType.Code,
                "decision" => CreateEvaluatorRequestDiscriminatorType.Decision,
                "llm" => CreateEvaluatorRequestDiscriminatorType.Llm,
                _ => null,
            };
        }
    }
}