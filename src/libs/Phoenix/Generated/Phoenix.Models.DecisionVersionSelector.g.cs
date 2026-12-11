
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionVersionSelector
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"version"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "version";

        /// <summary>
        /// GlobalID of the decision version the evaluator runs. An update must name a version of the evaluator's own decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_version_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DecisionVersionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionSelector" /> class.
        /// </summary>
        /// <param name="decisionVersionId">
        /// GlobalID of the decision version the evaluator runs. An update must name a version of the evaluator's own decision.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionSelector(
            string decisionVersionId,
            string type = "version")
        {
            this.Type = type;
            this.DecisionVersionId = decisionVersionId ?? throw new global::System.ArgumentNullException(nameof(decisionVersionId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionSelector" /> class.
        /// </summary>
        public DecisionVersionSelector()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DecisionVersionSelector"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DecisionVersionSelector FromDecisionVersionId(string decisionVersionId)
        {
            return new DecisionVersionSelector
            {
                DecisionVersionId = decisionVersionId,
            };
        }

    }
}