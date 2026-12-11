
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum LanguageName
    {
        /// <summary>
        ///
        /// </summary>
        Python,
        /// <summary>
        ///
        /// </summary>
        Typescript,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LanguageNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LanguageName value)
        {
            return value switch
            {
                LanguageName.Python => "PYTHON",
                LanguageName.Typescript => "TYPESCRIPT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LanguageName? ToEnum(string value)
        {
            return value switch
            {
                "PYTHON" => LanguageName.Python,
                "TYPESCRIPT" => LanguageName.Typescript,
                _ => null,
            };
        }
    }
}