
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A resource the object belongs to, by ID. Used for versions, which have no name.
    /// </summary>
    public sealed partial class ParentReference
    {
        /// <summary>
        /// The GlobalID of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ParentReference" /> class.
        /// </summary>
        /// <param name="id">
        /// The GlobalID of the resource.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ParentReference(
            string id)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ParentReference" /> class.
        /// </summary>
        public ParentReference()
        {
        }

    }
}