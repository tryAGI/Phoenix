
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchLLMEvaluatorRequest
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"llm"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "llm";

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
        /// Move the evaluator to another prompt version. Omit to keep it. The version must define a function tool for each output config, as on create, or the patch is refused with 422.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        public global::Phoenix.LLMEvaluatorPromptInput? Prompt { get; set; }

        /// <summary>
        /// Replace the outputs. Each needs a function tool of the same name in the prompt version the evaluator runs after this patch, or the patch is refused with 422.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData>? OutputConfigs { get; set; }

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
        /// Initializes a new instance of the <see cref="PatchLLMEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="prompt">
        /// Move the evaluator to another prompt version. Omit to keep it. The version must define a function tool for each output config, as on create, or the patch is refused with 422.
        /// </param>
        /// <param name="outputConfigs">
        /// Replace the outputs. Each needs a function tool of the same name in the prompt version the evaluator runs after this patch, or the patch is refused with 422.
        /// </param>
        /// <param name="inputSchema">
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422. Omit to keep the stored descriptions of the inputs still declared; null clears them.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchLLMEvaluatorRequest(
            string? name,
            string? description,
            global::Phoenix.LLMEvaluatorPromptInput? prompt,
            global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData>? outputConfigs,
            object? inputSchema,
            string type = "llm")
        {
            this.Type = type;
            this.Name = name;
            this.Description = description;
            this.Prompt = prompt;
            this.OutputConfigs = outputConfigs;
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchLLMEvaluatorRequest" /> class.
        /// </summary>
        public PatchLLMEvaluatorRequest()
        {
        }

    }
}