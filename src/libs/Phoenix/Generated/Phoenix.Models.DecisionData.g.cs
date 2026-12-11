
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// The decision to create, or to add a version to when one with this name exists.<br/>
    /// When the decision exists, an omitted description or metadata leaves it unchanged.
    /// </summary>
    public sealed partial class DecisionData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The decision's description. Omit to keep an existing decision's.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The decision's metadata object. Omit to keep an existing decision's.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionData" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description">
        /// The decision's description. Omit to keep an existing decision's.
        /// </param>
        /// <param name="metadata">
        /// The decision's metadata object. Omit to keep an existing decision's.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionData(
            string name,
            string? description,
            object? metadata)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Metadata = metadata;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionData" /> class.
        /// </summary>
        public DecisionData()
        {
        }

    }
}