
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxConfig
    {
        /// <summary>
        /// GlobalID to pass as a code evaluator's sandbox_config_id.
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.LanguageNameJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.LanguageName Language { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backend_type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BackendType { get; set; }

        /// <summary>
        /// Whether code evaluators can be created or deployed in it now: the configuration and its provider are both enabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_usable")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsUsable { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxConfig" /> class.
        /// </summary>
        /// <param name="id">
        /// GlobalID to pass as a code evaluator's sandbox_config_id.
        /// </param>
        /// <param name="name"></param>
        /// <param name="language"></param>
        /// <param name="backendType"></param>
        /// <param name="isUsable">
        /// Whether code evaluators can be created or deployed in it now: the configuration and its provider are both enabled.
        /// </param>
        /// <param name="description"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxConfig(
            string id,
            string name,
            global::Phoenix.LanguageName language,
            string backendType,
            bool isUsable,
            string? description)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Language = language;
            this.BackendType = backendType ?? throw new global::System.ArgumentNullException(nameof(backendType));
            this.IsUsable = isUsable;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxConfig" /> class.
        /// </summary>
        public SandboxConfig()
        {
        }

    }
}