
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CodeEvaluatorVersionRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SourceCode { get; set; }

        /// <summary>
        /// GlobalID of the version the caller believes is current. When another version has been appended since, the request is refused with 409 instead of deploying over it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expected_current_version_id")]
        public string? ExpectedCurrentVersionId { get; set; }

        /// <summary>
        /// Configuration applied together with the new code. Omit to keep.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Sandbox to run the new code in. Omit to keep; null clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_config_id")]
        public string? SandboxConfigId { get; set; }

        /// <summary>
        /// Default input mapping for the new code's arguments. Omit to keep.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        public global::Phoenix.InputMapping? InputMapping { get; set; }

        /// <summary>
        /// Outputs the new code produces. Omit to keep.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>? OutputConfigs { get; set; }

        /// <summary>
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422. Omit to keep the stored descriptions of the parameters the new code still declares; null clears them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_schema")]
        public object? InputSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeEvaluatorVersionRequest" /> class.
        /// </summary>
        /// <param name="sourceCode"></param>
        /// <param name="expectedCurrentVersionId">
        /// GlobalID of the version the caller believes is current. When another version has been appended since, the request is refused with 409 instead of deploying over it.
        /// </param>
        /// <param name="description">
        /// Configuration applied together with the new code. Omit to keep.
        /// </param>
        /// <param name="sandboxConfigId">
        /// Sandbox to run the new code in. Omit to keep; null clears it.
        /// </param>
        /// <param name="inputMapping">
        /// Default input mapping for the new code's arguments. Omit to keep.
        /// </param>
        /// <param name="outputConfigs">
        /// Outputs the new code produces. Omit to keep.
        /// </param>
        /// <param name="inputSchema">
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422. Omit to keep the stored descriptions of the parameters the new code still declares; null clears them.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CodeEvaluatorVersionRequest(
            string sourceCode,
            string? expectedCurrentVersionId,
            string? description,
            string? sandboxConfigId,
            global::Phoenix.InputMapping? inputMapping,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>? outputConfigs,
            object? inputSchema)
        {
            this.SourceCode = sourceCode ?? throw new global::System.ArgumentNullException(nameof(sourceCode));
            this.ExpectedCurrentVersionId = expectedCurrentVersionId;
            this.Description = description;
            this.SandboxConfigId = sandboxConfigId;
            this.InputMapping = inputMapping;
            this.OutputConfigs = outputConfigs;
            this.InputSchema = inputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CodeEvaluatorVersionRequest" /> class.
        /// </summary>
        public CodeEvaluatorVersionRequest()
        {
        }

    }
}