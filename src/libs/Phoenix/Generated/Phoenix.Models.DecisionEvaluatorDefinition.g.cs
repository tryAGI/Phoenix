
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionEvaluatorDefinition
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"decision"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "decision";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionEvaluatorDecision Decision { get; set; }

        /// <summary>
        /// Question thresholds, choice scores, scale labels, and comparison direction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scoring_config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionScoringConfig ScoringConfig { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem6> OutputConfigs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEvaluatorDefinition" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="decision"></param>
        /// <param name="scoringConfig">
        /// Question thresholds, choice scores, scale labels, and comparison direction.
        /// </param>
        /// <param name="outputConfigs"></param>
        /// <param name="description"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionEvaluatorDefinition(
            string id,
            string name,
            global::Phoenix.DecisionEvaluatorDecision decision,
            global::Phoenix.DecisionScoringConfig scoringConfig,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem6> outputConfigs,
            string? description,
            string type = "decision")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Decision = decision ?? throw new global::System.ArgumentNullException(nameof(decision));
            this.ScoringConfig = scoringConfig ?? throw new global::System.ArgumentNullException(nameof(scoringConfig));
            this.OutputConfigs = outputConfigs ?? throw new global::System.ArgumentNullException(nameof(outputConfigs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEvaluatorDefinition" /> class.
        /// </summary>
        public DecisionEvaluatorDefinition()
        {
        }

    }
}