
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorDefinitionResponseBodyDataDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Builtin,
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
    public static class EvaluatorDefinitionResponseBodyDataDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorDefinitionResponseBodyDataDiscriminatorType value)
        {
            return value switch
            {
                EvaluatorDefinitionResponseBodyDataDiscriminatorType.Builtin => "builtin",
                EvaluatorDefinitionResponseBodyDataDiscriminatorType.Code => "code",
                EvaluatorDefinitionResponseBodyDataDiscriminatorType.Decision => "decision",
                EvaluatorDefinitionResponseBodyDataDiscriminatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorDefinitionResponseBodyDataDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => EvaluatorDefinitionResponseBodyDataDiscriminatorType.Builtin,
                "code" => EvaluatorDefinitionResponseBodyDataDiscriminatorType.Code,
                "decision" => EvaluatorDefinitionResponseBodyDataDiscriminatorType.Decision,
                "llm" => EvaluatorDefinitionResponseBodyDataDiscriminatorType.Llm,
                _ => null,
            };
        }
    }
}