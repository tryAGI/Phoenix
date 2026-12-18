
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A request authenticated with a system API key made the change.
    /// </summary>
    public sealed partial class SystemApiKeyActor
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"system_api_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "system_api_key";

        /// <summary>
        /// The GlobalID of the system API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The key's name when the change was made.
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
        /// Initializes a new instance of the <see cref="SystemApiKeyActor" /> class.
        /// </summary>
        /// <param name="id">
        /// The GlobalID of the system API key.
        /// </param>
        /// <param name="name">
        /// The key's name when the change was made.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SystemApiKeyActor(
            string id,
            string name,
            string type = "system_api_key")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemApiKeyActor" /> class.
        /// </summary>
        public SystemApiKeyActor()
        {
        }

    }
}