
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Sort direction<br/>
    /// Default Value: desc
    /// </summary>
    public enum SpanSearchOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpanSearchOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpanSearchOrder value)
        {
            return value switch
            {
                SpanSearchOrder.Asc => "asc",
                SpanSearchOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpanSearchOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => SpanSearchOrder.Asc,
                "desc" => SpanSearchOrder.Desc,
                _ => null,
            };
        }
    }
}