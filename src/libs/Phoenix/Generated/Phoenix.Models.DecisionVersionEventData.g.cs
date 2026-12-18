
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionVersionEventData
    {
        /// <summary>
        /// An immutable version of a decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionVersion DecisionVersion { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Decision { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionEventData" /> class.
        /// </summary>
        /// <param name="decisionVersion">
        /// An immutable version of a decision.
        /// </param>
        /// <param name="decision">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionEventData(
            global::Phoenix.DecisionVersion decisionVersion,
            global::Phoenix.NamedParentReference decision)
        {
            this.DecisionVersion = decisionVersion ?? throw new global::System.ArgumentNullException(nameof(decisionVersion));
            this.Decision = decision ?? throw new global::System.ArgumentNullException(nameof(decision));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionEventData" /> class.
        /// </summary>
        public DecisionVersionEventData()
        {
        }

    }
}