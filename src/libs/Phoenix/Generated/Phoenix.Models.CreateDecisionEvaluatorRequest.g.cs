
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDecisionEvaluatorRequest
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
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The decision version to run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionEvaluatorDecisionInput Decision { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Question thresholds, choice scores, scale labels, and comparison direction.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scoring_config")]
        public global::Phoenix.DecisionScoringConfig? ScoringConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="decision">
        /// The decision version to run.
        /// </param>
        /// <param name="description"></param>
        /// <param name="scoringConfig">
        /// Question thresholds, choice scores, scale labels, and comparison direction.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDecisionEvaluatorRequest(
            string name,
            global::Phoenix.DecisionEvaluatorDecisionInput decision,
            string? description,
            global::Phoenix.DecisionScoringConfig? scoringConfig,
            string type = "decision")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Decision = decision ?? throw new global::System.ArgumentNullException(nameof(decision));
            this.Description = description;
            this.ScoringConfig = scoringConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionEvaluatorRequest" /> class.
        /// </summary>
        public CreateDecisionEvaluatorRequest()
        {
        }

    }
}