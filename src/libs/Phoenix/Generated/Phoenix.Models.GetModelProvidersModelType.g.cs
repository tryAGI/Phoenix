
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum GetModelProvidersModelType
    {
        /// <summary>
        ///
        /// </summary>
        Chat,
        /// <summary>
        ///
        /// </summary>
        Decision,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetModelProvidersModelTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetModelProvidersModelType value)
        {
            return value switch
            {
                GetModelProvidersModelType.Chat => "CHAT",
                GetModelProvidersModelType.Decision => "DECISION",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetModelProvidersModelType? ToEnum(string value)
        {
            return value switch
            {
                "CHAT" => GetModelProvidersModelType.Chat,
                "DECISION" => GetModelProvidersModelType.Decision,
                _ => null,
            };
        }
    }
}