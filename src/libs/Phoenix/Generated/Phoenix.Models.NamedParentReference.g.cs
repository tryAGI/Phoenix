
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A resource the object belongs to, by ID and name.
    /// </summary>
    public sealed partial class NamedParentReference
    {
        /// <summary>
        /// The GlobalID of the resource.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The resource's name when the event was built.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedParentReference" /> class.
        /// </summary>
        /// <param name="id">
        /// The GlobalID of the resource.
        /// </param>
        /// <param name="name">
        /// The resource's name when the event was built.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public NamedParentReference(
            string id,
            string name)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NamedParentReference" /> class.
        /// </summary>
        public NamedParentReference()
        {
        }

    }
}