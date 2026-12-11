
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateCodeEvaluatorRequest
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"code"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "code";

        /// <summary>
        /// Unique among evaluators.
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
        [global::System.Text.Json.Serialization.JsonPropertyName("source_code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SourceCode { get; set; }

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
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SandboxConfigId { get; set; }

        /// <summary>
        /// Default mapping from record fields to the function's arguments.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.InputMapping InputMapping { get; set; }

        /// <summary>
        /// Outputs the code produces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem4> OutputConfigs { get; set; }

        /// <summary>
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCodeEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique among evaluators.
        /// </param>
        /// <param name="sourceCode"></param>
        /// <param name="language"></param>
        /// <param name="sandboxConfigId"></param>
        /// <param name="inputMapping">
        /// Default mapping from record fields to the function's arguments.
        /// </param>
        /// <param name="outputConfigs">
        /// Outputs the code produces.
        /// </param>
        /// <param name="description"></param>
        /// <param name="inputSchema">
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateCodeEvaluatorRequest(
            string name,
            string sourceCode,
            global::Phoenix.LanguageName language,
            string sandboxConfigId,
            global::Phoenix.InputMapping inputMapping,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem4> outputConfigs,
            string? description,
            object? inputSchema,
            string type = "code")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.SourceCode = sourceCode ?? throw new global::System.ArgumentNullException(nameof(sourceCode));
            this.Language = language;
            this.SandboxConfigId = sandboxConfigId ?? throw new global::System.ArgumentNullException(nameof(sandboxConfigId));
            this.InputMapping = inputMapping ?? throw new global::System.ArgumentNullException(nameof(inputMapping));
            this.OutputConfigs = outputConfigs ?? throw new global::System.ArgumentNullException(nameof(outputConfigs));
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateCodeEvaluatorRequest" /> class.
        /// </summary>
        public CreateCodeEvaluatorRequest()
        {
        }

    }
}