
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionEvaluatorDecision
    {
        /// <summary>
        /// GlobalID of the decision whose version the evaluator runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DecisionId { get; set; }

        /// <summary>
        /// How the version is chosen. version: pinned to one version. latest: the decision's newest version, for evaluators whose pin was removed; writes accept version only. Treat an unrecognized type as not pinned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selector")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.Selector2JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.Selector2 Selector { get; set; }

        /// <summary>
        /// GlobalID of the version the evaluator runs now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_decision_version_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ResolvedDecisionVersionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEvaluatorDecision" /> class.
        /// </summary>
        /// <param name="decisionId">
        /// GlobalID of the decision whose version the evaluator runs.
        /// </param>
        /// <param name="selector">
        /// How the version is chosen. version: pinned to one version. latest: the decision's newest version, for evaluators whose pin was removed; writes accept version only. Treat an unrecognized type as not pinned.
        /// </param>
        /// <param name="resolvedDecisionVersionId">
        /// GlobalID of the version the evaluator runs now.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionEvaluatorDecision(
            string decisionId,
            global::Phoenix.Selector2 selector,
            string resolvedDecisionVersionId)
        {
            this.DecisionId = decisionId ?? throw new global::System.ArgumentNullException(nameof(decisionId));
            this.Selector = selector;
            this.ResolvedDecisionVersionId = resolvedDecisionVersionId ?? throw new global::System.ArgumentNullException(nameof(resolvedDecisionVersionId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEvaluatorDecision" /> class.
        /// </summary>
        public DecisionEvaluatorDecision()
        {
        }

    }
}