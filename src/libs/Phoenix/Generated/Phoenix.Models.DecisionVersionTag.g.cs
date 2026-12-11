
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A movable name for one of a decision's versions, such as ``production``.
    /// </summary>
    public sealed partial class DecisionVersionTag
    {
        /// <summary>
        /// The GlobalID of the tag.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The GlobalID of the version the tag points to.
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
        /// Initializes a new instance of the <see cref="DecisionVersionTag" /> class.
        /// </summary>
        /// <param name="id">
        /// The GlobalID of the tag.
        /// </param>
        /// <param name="name"></param>
        /// <param name="decisionVersionId">
        /// The GlobalID of the version the tag points to.
        /// </param>
        /// <param name="description"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionTag(
            string id,
            string name,
            string decisionVersionId,
            string? description)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.DecisionVersionId = decisionVersionId ?? throw new global::System.ArgumentNullException(nameof(decisionVersionId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionTag" /> class.
        /// </summary>
        public DecisionVersionTag()
        {
        }

    }
}