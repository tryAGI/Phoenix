
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Sort field. 'id' orders by insertion; every other field breaks ties by id.<br/>
    /// Default Value: id
    /// </summary>
    public enum SpanSearchSort
    {
        /// <summary>
        ///
        /// </summary>
        CumulativeLlmTokenCountTotal,
        /// <summary>
        ///
        /// </summary>
        EndTime,
        /// <summary>
        ///
        /// </summary>
        Id,
        /// <summary>
        ///
        /// </summary>
        LatencyMs,
        /// <summary>
        ///
        /// </summary>
        Name,
        /// <summary>
        ///
        /// </summary>
        StartTime,
        /// <summary>
        ///
        /// </summary>
        StatusCode,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpanSearchSortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpanSearchSort value)
        {
            return value switch
            {
                SpanSearchSort.CumulativeLlmTokenCountTotal => "cumulative_llm_token_count_total",
                SpanSearchSort.EndTime => "end_time",
                SpanSearchSort.Id => "id",
                SpanSearchSort.LatencyMs => "latency_ms",
                SpanSearchSort.Name => "name",
                SpanSearchSort.StartTime => "start_time",
                SpanSearchSort.StatusCode => "status_code",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpanSearchSort? ToEnum(string value)
        {
            return value switch
            {
                "cumulative_llm_token_count_total" => SpanSearchSort.CumulativeLlmTokenCountTotal,
                "end_time" => SpanSearchSort.EndTime,
                "id" => SpanSearchSort.Id,
                "latency_ms" => SpanSearchSort.LatencyMs,
                "name" => SpanSearchSort.Name,
                "start_time" => SpanSearchSort.StartTime,
                "status_code" => SpanSearchSort.StatusCode,
                _ => null,
            };
        }
    }
}