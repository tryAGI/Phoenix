
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Fields to update on a decision. Omit a field to leave it unchanged.
    /// </summary>
    public sealed partial class PatchDecisionRequestBody
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDecisionRequestBody" /> class.
        /// </summary>
        /// <param name="description"></param>
        /// <param name="metadata"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchDecisionRequestBody(
            string? description,
            object? metadata)
        {
            this.Description = description;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDecisionRequestBody" /> class.
        /// </summary>
        public PatchDecisionRequestBody()
        {
        }

    }
}