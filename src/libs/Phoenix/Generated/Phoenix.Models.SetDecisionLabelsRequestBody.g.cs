
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SetDecisionLabelsRequestBody
    {
        /// <summary>
        /// The complete set of decision label GlobalIDs to apply. Labels not in this list are removed from the decision; an empty list removes all labels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_label_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> DecisionLabelIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SetDecisionLabelsRequestBody" /> class.
        /// </summary>
        /// <param name="decisionLabelIds">
        /// The complete set of decision label GlobalIDs to apply. Labels not in this list are removed from the decision; an empty list removes all labels.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SetDecisionLabelsRequestBody(
            global::System.Collections.Generic.IList<string> decisionLabelIds)
        {
            this.DecisionLabelIds = decisionLabelIds ?? throw new global::System.ArgumentNullException(nameof(decisionLabelIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SetDecisionLabelsRequestBody" /> class.
        /// </summary>
        public SetDecisionLabelsRequestBody()
        {
        }

    }
}