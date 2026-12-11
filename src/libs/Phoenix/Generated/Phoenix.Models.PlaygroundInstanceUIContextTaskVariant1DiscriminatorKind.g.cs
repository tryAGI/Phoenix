
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind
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
    public static class PlaygroundInstanceUIContextTaskVariant1DiscriminatorKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind value)
        {
            return value switch
            {
                PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind.Evaluator => "evaluator",
                PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind.Prompt => "prompt",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? ToEnum(string value)
        {
            return value switch
            {
                "evaluator" => PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind.Evaluator,
                "prompt" => PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind.Prompt,
                _ => null,
            };
        }
    }
}