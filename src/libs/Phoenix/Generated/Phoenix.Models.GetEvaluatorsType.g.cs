
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum GetEvaluatorsType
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
    public static class GetEvaluatorsTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetEvaluatorsType value)
        {
            return value switch
            {
                GetEvaluatorsType.Builtin => "builtin",
                GetEvaluatorsType.Code => "code",
                GetEvaluatorsType.Decision => "decision",
                GetEvaluatorsType.Llm => "llm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetEvaluatorsType? ToEnum(string value)
        {
            return value switch
            {
                "builtin" => GetEvaluatorsType.Builtin,
                "code" => GetEvaluatorsType.Code,
                "decision" => GetEvaluatorsType.Decision,
                "llm" => GetEvaluatorsType.Llm,
                _ => null,
            };
        }
    }
}