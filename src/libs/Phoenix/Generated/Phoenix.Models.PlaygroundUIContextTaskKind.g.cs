
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Default Value: prompt
    /// </summary>
    public enum PlaygroundUIContextTaskKind
    {
        /// <summary>
        ///
        /// </summary>
        Evaluator,
        /// <summary>
        ///
        /// </summary>
        Prompt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PlaygroundUIContextTaskKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PlaygroundUIContextTaskKind value)
        {
            return value switch
            {
                PlaygroundUIContextTaskKind.Evaluator => "evaluator",
                PlaygroundUIContextTaskKind.Prompt => "prompt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PlaygroundUIContextTaskKind? ToEnum(string value)
        {
            return value switch
            {
                "evaluator" => PlaygroundUIContextTaskKind.Evaluator,
                "prompt" => PlaygroundUIContextTaskKind.Prompt,
                _ => null,
            };
        }
    }
}