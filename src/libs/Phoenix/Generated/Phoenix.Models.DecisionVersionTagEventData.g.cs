
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionVersionTagEventData
    {
        /// <summary>
        /// A movable name for one of a decision's versions, such as ``production``.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_version_tag")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionVersionTag DecisionVersionTag { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID. Used for versions, which have no name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.ParentReference DecisionVersion { get; set; }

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
        /// Initializes a new instance of the <see cref="DecisionVersionTagEventData" /> class.
        /// </summary>
        /// <param name="decisionVersionTag">
        /// A movable name for one of a decision's versions, such as ``production``.
        /// </param>
        /// <param name="decisionVersion">
        /// A resource the object belongs to, by ID. Used for versions, which have no name.
        /// </param>
        /// <param name="decision">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionTagEventData(
            global::Phoenix.DecisionVersionTag decisionVersionTag,
            global::Phoenix.ParentReference decisionVersion,
            global::Phoenix.NamedParentReference decision)
        {
            this.DecisionVersionTag = decisionVersionTag ?? throw new global::System.ArgumentNullException(nameof(decisionVersionTag));
            this.DecisionVersion = decisionVersion ?? throw new global::System.ArgumentNullException(nameof(decisionVersion));
            this.Decision = decision ?? throw new global::System.ArgumentNullException(nameof(decision));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionTagEventData" /> class.
        /// </summary>
        public DecisionVersionTagEventData()
        {
        }

    }
}