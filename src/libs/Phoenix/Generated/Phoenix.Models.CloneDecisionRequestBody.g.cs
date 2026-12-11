
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// The new decision's name, and optionally its own description and metadata.
    /// </summary>
    public sealed partial class CloneDecisionRequestBody
    {
        /// <summary>
        /// The new decision's name. It must not be taken.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The copy's description. Omit to copy the source's.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The copy's metadata. Omit to copy the source's.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CloneDecisionRequestBody" /> class.
        /// </summary>
        /// <param name="name">
        /// The new decision's name. It must not be taken.
        /// </param>
        /// <param name="description">
        /// The copy's description. Omit to copy the source's.
        /// </param>
        /// <param name="metadata">
        /// The copy's metadata. Omit to copy the source's.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CloneDecisionRequestBody(
            string name,
            string? description,
            object? metadata)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CloneDecisionRequestBody" /> class.
        /// </summary>
        public CloneDecisionRequestBody()
        {
        }

    }
}