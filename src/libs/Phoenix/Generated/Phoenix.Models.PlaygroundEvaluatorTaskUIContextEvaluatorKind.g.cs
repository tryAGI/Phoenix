
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PlaygroundEvaluatorTaskUIContextEvaluatorKind
    {
        /// <summary>
        ///
        /// </summary>
        Code,
        /// <summary>
        ///
        /// </summary>
        Llm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PlaygroundEvaluatorTaskUIContextEvaluatorKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PlaygroundEvaluatorTaskUIContextEvaluatorKind value)
        {
            return value switch
            {
                PlaygroundEvaluatorTaskUIContextEvaluatorKind.Code => "CODE",
                PlaygroundEvaluatorTaskUIContextEvaluatorKind.Llm => "LLM",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PlaygroundEvaluatorTaskUIContextEvaluatorKind? ToEnum(string value)
        {
            return value switch
            {
                "CODE" => PlaygroundEvaluatorTaskUIContextEvaluatorKind.Code,
                "LLM" => PlaygroundEvaluatorTaskUIContextEvaluatorKind.Llm,
                _ => null,
            };
        }
    }
}