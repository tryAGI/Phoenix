
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType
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
    public static class EvaluatorDefinitionsResponseBodyDataItemDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType value)
        {
            return value switch
            {
                EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Builtin => "builtin",
                EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Code => "code",
                EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Decision => "decision",
                EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Builtin,
                "code" => EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Code,
                "decision" => EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Decision,
                "llm" => EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType.Llm,
                _ => null,
            };
        }
    }
}