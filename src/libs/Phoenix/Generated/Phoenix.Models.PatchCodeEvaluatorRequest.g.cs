
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchCodeEvaluatorRequest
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
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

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
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem2>? OutputConfigs { get; set; }

        /// <summary>
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422. Omit to keep the stored descriptions of the inputs still declared; null clears them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchCodeEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="sandboxConfigId"></param>
        /// <param name="inputMapping"></param>
        /// <param name="outputConfigs"></param>
        /// <param name="inputSchema">
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422. Omit to keep the stored descriptions of the inputs still declared; null clears them.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchCodeEvaluatorRequest(
            string? name,
            string? description,
            string? sandboxConfigId,
            global::Phoenix.InputMapping? inputMapping,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem2>? outputConfigs,
            object? inputSchema,
            string type = "code")
        {
            this.Type = type;
            this.Name = name;
            this.Description = description;
            this.SandboxConfigId = sandboxConfigId;
            this.InputMapping = inputMapping;
            this.OutputConfigs = outputConfigs;
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchCodeEvaluatorRequest" /> class.
        /// </summary>
        public PatchCodeEvaluatorRequest()
        {
        }

    }
}