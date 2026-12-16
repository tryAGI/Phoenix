
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectCostBreakdown
    {
        /// <summary>
        /// Token count recorded in the cost summary.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tokens")]
        public double? Tokens { get; set; }

        /// <summary>
        /// Cost in USD.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost")]
        public double? Cost { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectCostBreakdown" /> class.
        /// </summary>
        /// <param name="tokens">
        /// Token count recorded in the cost summary.
        /// </param>
        /// <param name="cost">
        /// Cost in USD.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectCostBreakdown(
            double? tokens,
            double? cost)
        {
            this.Tokens = tokens;
            this.Cost = cost;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectCostBreakdown" /> class.
        /// </summary>
        public ProjectCostBreakdown()
        {
        }

    }
}