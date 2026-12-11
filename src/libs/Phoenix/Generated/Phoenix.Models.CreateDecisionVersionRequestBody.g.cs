
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDecisionVersionRequestBody
    {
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
        /// Initializes a new instance of the <see cref="CreateDecisionVersionRequestBody" /> class.
        /// </summary>
        /// <param name="version">
        /// A decision version to save: its template format, state template, questions, and the<br/>
        /// model that answers. Saved versions are immutable; saving again adds a version.
        /// </param>
        /// <param name="tags"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDecisionVersionRequestBody(
            global::Phoenix.DecisionVersionData version,
            global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? tags)
        {
            this.Version = version ?? throw new global::System.ArgumentNullException(nameof(version));
            this.Tags = tags;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionVersionRequestBody" /> class.
        /// </summary>
        public CreateDecisionVersionRequestBody()
        {
        }

    }
}