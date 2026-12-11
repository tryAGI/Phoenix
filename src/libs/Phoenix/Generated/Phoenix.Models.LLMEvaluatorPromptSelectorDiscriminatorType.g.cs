
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum LLMEvaluatorPromptSelectorDiscriminatorType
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
    public static class LLMEvaluatorPromptSelectorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LLMEvaluatorPromptSelectorDiscriminatorType value)
        {
            return value switch
            {
                LLMEvaluatorPromptSelectorDiscriminatorType.Latest => "latest",
                LLMEvaluatorPromptSelectorDiscriminatorType.Version => "version",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LLMEvaluatorPromptSelectorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "latest" => LLMEvaluatorPromptSelectorDiscriminatorType.Latest,
                "version" => LLMEvaluatorPromptSelectorDiscriminatorType.Version,
                _ => null,
            };
        }
    }
}