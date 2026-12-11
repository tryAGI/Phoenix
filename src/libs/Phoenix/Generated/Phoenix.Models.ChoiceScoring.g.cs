
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ChoiceScoring
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"choice"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "choice";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scores")]
        public global::System.Collections.Generic.Dictionary<string, double>? Scores { get; set; }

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
        /// Initializes a new instance of the <see cref="ChoiceScoring" /> class.
        /// </summary>
        /// <param name="scores"></param>
        /// <param name="optimizationDirection">
        /// Default Value: NONE
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ChoiceScoring(
            global::System.Collections.Generic.Dictionary<string, double>? scores,
            global::Phoenix.OptimizationDirection? optimizationDirection,
            string type = "choice")
        {
            this.Type = type;
            this.Scores = scores;
            this.OptimizationDirection = optimizationDirection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ChoiceScoring" /> class.
        /// </summary>
        public ChoiceScoring()
        {
        }

    }
}