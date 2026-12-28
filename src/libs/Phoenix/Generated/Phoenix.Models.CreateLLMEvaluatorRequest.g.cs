
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateLLMEvaluatorRequest
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"llm"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "llm";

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
        /// The prompt version to run. Create the prompt and its version through the prompts API first. It must define a function tool named after each output config, with a tool_choice that lets the model call all of them, such as 'one_or_more'; otherwise the create is refused with 422.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.LLMEvaluatorPromptInput Prompt { get; set; }

        /// <summary>
        /// The outputs the evaluator scores. The model answers each one by calling the prompt's function tool of the same name with one of the output's labels.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData> OutputConfigs { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateLLMEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique among evaluators.
        /// </param>
        /// <param name="prompt">
        /// The prompt version to run. Create the prompt and its version through the prompts API first. It must define a function tool named after each output config, with a tool_choice that lets the model call all of them, such as 'one_or_more'; otherwise the create is refused with 422.
        /// </param>
        /// <param name="outputConfigs">
        /// The outputs the evaluator scores. The model answers each one by calling the prompt's function tool of the same name with one of the output's labels.
        /// </param>
        /// <param name="description"></param>
        /// <param name="inputSchema">
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateLLMEvaluatorRequest(
            string name,
            global::Phoenix.LLMEvaluatorPromptInput prompt,
            global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData> outputConfigs,
            string? description,
            object? inputSchema,
            string type = "llm")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
            this.OutputConfigs = outputConfigs ?? throw new global::System.ArgumentNullException(nameof(outputConfigs));
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateLLMEvaluatorRequest" /> class.
        /// </summary>
        public CreateLLMEvaluatorRequest()
        {
        }

    }
}