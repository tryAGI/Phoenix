
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDecisionRequestBody
    {
        /// <summary>
        /// The decision to create, or to add a version to when one with this name exists.<br/>
        /// When the decision exists, an omitted description or metadata leaves it unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionData Decision { get; set; }

        /// <summary>
        /// A decision version to save: its template format, state template, questions, and the<br/>
        /// model that answers. Saved versions are immutable; saving again adds a version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionVersionData Version { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? Tags { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionRequestBody" /> class.
        /// </summary>
        /// <param name="decision">
        /// The decision to create, or to add a version to when one with this name exists.<br/>
        /// When the decision exists, an omitted description or metadata leaves it unchanged.
        /// </param>
        /// <param name="version">
        /// A decision version to save: its template format, state template, questions, and the<br/>
        /// model that answers. Saved versions are immutable; saving again adds a version.
        /// </param>
        /// <param name="tags"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDecisionRequestBody(
            global::Phoenix.DecisionData decision,
            global::Phoenix.DecisionVersionData version,
            global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? tags)
        {
            this.Decision = decision ?? throw new global::System.ArgumentNullException(nameof(decision));
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.Tags = tags;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionRequestBody" /> class.
        /// </summary>
        public CreateDecisionRequestBody()
        {
        }

    }
}