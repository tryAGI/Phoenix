
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PatchEvaluatorRequestDiscriminatorType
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
    public static class PatchEvaluatorRequestDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PatchEvaluatorRequestDiscriminatorType value)
        {
            return value switch
            {
                PatchEvaluatorRequestDiscriminatorType.Code => "code",
                PatchEvaluatorRequestDiscriminatorType.Decision => "decision",
                PatchEvaluatorRequestDiscriminatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PatchEvaluatorRequestDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "code" => PatchEvaluatorRequestDiscriminatorType.Code,
                "decision" => PatchEvaluatorRequestDiscriminatorType.Decision,
                "llm" => PatchEvaluatorRequestDiscriminatorType.Llm,
                _ => null,
            };
        }
    }
}