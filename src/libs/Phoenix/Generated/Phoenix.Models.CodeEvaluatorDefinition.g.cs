
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CodeEvaluatorDefinition
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"code"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "code";

        /// <summary>
        ///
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
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_config_id")]
        public string? SandboxConfigId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        public global::Phoenix.InputMapping? InputMapping { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem> OutputConfigs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_version_id")]
        public string? CurrentVersionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_code")]
        public string? SourceCode { get; set; }

        /// <summary>
        /// The parameters of the current version's evaluate function, with a description on each the author described. Null without a version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeEvaluatorDefinition" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="language"></param>
        /// <param name="outputConfigs"></param>
        /// <param name="description"></param>
        /// <param name="sandboxConfigId"></param>
        /// <param name="inputMapping"></param>
        /// <param name="currentVersionId"></param>
        /// <param name="sourceCode"></param>
        /// <param name="inputSchema">
        /// The parameters of the current version's evaluate function, with a description on each the author described. Null without a version.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CodeEvaluatorDefinition(
            string id,
            string name,
            global::Phoenix.LanguageName language,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem> outputConfigs,
            string? description,
            string? sandboxConfigId,
            global::Phoenix.InputMapping? inputMapping,
            string? currentVersionId,
            string? sourceCode,
            object? inputSchema,
            string type = "code")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Language = language;
            this.SandboxConfigId = sandboxConfigId;
            this.InputMapping = inputMapping;
            this.OutputConfigs = outputConfigs ?? throw new global::System.ArgumentNullException(nameof(outputConfigs));
            this.CurrentVersionId = currentVersionId;
            this.SourceCode = sourceCode;
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeEvaluatorDefinition" /> class.
        /// </summary>
        public CodeEvaluatorDefinition()
        {
        }

    }
}