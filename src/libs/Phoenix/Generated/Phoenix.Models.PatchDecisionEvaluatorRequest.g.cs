
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchDecisionEvaluatorRequest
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
        public string? Name { get; set; }

        /// <summary>
        /// Move the evaluator to another version of its decision. Omit to keep it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        public global::Phoenix.DecisionEvaluatorDecisionInput? Decision { get; set; }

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
        /// Initializes a new instance of the <see cref="PatchDecisionEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="decision">
        /// Move the evaluator to another version of its decision. Omit to keep it.
        /// </param>
        /// <param name="description"></param>
        /// <param name="scoringConfig">
        /// Question thresholds, choice scores, scale labels, and comparison direction.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchDecisionEvaluatorRequest(
            string? name,
            global::Phoenix.DecisionEvaluatorDecisionInput? decision,
            string? description,
            global::Phoenix.DecisionScoringConfig? scoringConfig,
            string type = "decision")
        {
            this.Type = type;
            this.Name = name;
            this.Decision = decision;
            this.Description = description;
            this.ScoringConfig = scoringConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDecisionEvaluatorRequest" /> class.
        /// </summary>
        public PatchDecisionEvaluatorRequest()
        {
        }

    }
}