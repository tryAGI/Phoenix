
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PredicateScoring
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"predicate"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "predicate";

        /// <summary>
        /// Default Value: 0.5F
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold")]
        public double? Threshold { get; set; }

        /// <summary>
        /// Default Value: NONE
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("optimization_direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.OptimizationDirectionJsonConverter))]
        public global::Phoenix.OptimizationDirection? OptimizationDirection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PredicateScoring" /> class.
        /// </summary>
        /// <param name="threshold">
        /// Default Value: 0.5F
        /// </param>
        /// <param name="optimizationDirection">
        /// Default Value: NONE
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PredicateScoring(
            double? threshold,
            global::Phoenix.OptimizationDirection? optimizationDirection,
            string type = "predicate")
        {
            this.Type = type;
            this.Threshold = threshold;
            this.OptimizationDirection = optimizationDirection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PredicateScoring" /> class.
        /// </summary>
        public PredicateScoring()
        {
        }

    }
}