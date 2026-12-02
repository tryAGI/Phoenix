
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Sort field. 'id' orders by insertion; every other field breaks ties by id.<br/>
    /// Default Value: id
    /// </summary>
    public enum GetSpansSort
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
    public static class GetSpansSortExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpansSort value)
        {
            return value switch
            {
                GetSpansSort.CumulativeLlmTokenCountTotal => "cumulative_llm_token_count_total",
                GetSpansSort.EndTime => "end_time",
                GetSpansSort.Id => "id",
                GetSpansSort.LatencyMs => "latency_ms",
                GetSpansSort.Name => "name",
                GetSpansSort.StartTime => "start_time",
                GetSpansSort.StatusCode => "status_code",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpansSort? ToEnum(string value)
        {
            return value switch
            {
                "cumulative_llm_token_count_total" => GetSpansSort.CumulativeLlmTokenCountTotal,
                "end_time" => GetSpansSort.EndTime,
                "id" => GetSpansSort.Id,
                "latency_ms" => GetSpansSort.LatencyMs,
                "name" => GetSpansSort.Name,
                "start_time" => GetSpansSort.StartTime,
                "status_code" => GetSpansSort.StatusCode,
                _ => null,
            };
        }
    }
}