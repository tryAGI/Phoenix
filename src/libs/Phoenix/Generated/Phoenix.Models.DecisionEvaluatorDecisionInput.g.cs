
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionEvaluatorDecisionInput
    {
        /// <summary>
        /// Which decision version to run.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selector")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionVersionSelector Selector { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEvaluatorDecisionInput" /> class.
        /// </summary>
        /// <param name="selector">
        /// Which decision version to run.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionEvaluatorDecisionInput(
            global::Phoenix.DecisionVersionSelector selector)
        {
            this.Selector = selector ?? throw new global::System.ArgumentNullException(nameof(selector));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEvaluatorDecisionInput" /> class.
        /// </summary>
        public DecisionEvaluatorDecisionInput()
        {
        }

    }
}