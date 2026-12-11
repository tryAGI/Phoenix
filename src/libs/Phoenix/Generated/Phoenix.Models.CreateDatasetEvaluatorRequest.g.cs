
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDatasetEvaluatorRequest
    {
        /// <summary>
        /// Unique among this dataset's evaluators.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// GlobalID of the LLM, code, built-in, or decision evaluator definition to run. Create a definition through POST /v1/evaluators first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EvaluatorId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.InputMapping InputMapping { get; set; }

        /// <summary>
        /// Binding override. Null inherits the shared description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Omit or set to null to inherit the evaluator's output configs. An override needs at least one config with a unique name for each output. LLM bindings accept only categorical configs. Decision bindings always inherit their configs and reject non-null overrides.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>? OutputConfigs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDatasetEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique among this dataset's evaluators.
        /// </param>
        /// <param name="evaluatorId">
        /// GlobalID of the LLM, code, built-in, or decision evaluator definition to run. Create a definition through POST /v1/evaluators first.
        /// </param>
        /// <param name="inputMapping"></param>
        /// <param name="description">
        /// Binding override. Null inherits the shared description.
        /// </param>
        /// <param name="outputConfigs">
        /// Omit or set to null to inherit the evaluator's output configs. An override needs at least one config with a unique name for each output. LLM bindings accept only categorical configs. Decision bindings always inherit their configs and reject non-null overrides.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDatasetEvaluatorRequest(
            string name,
            string evaluatorId,
            global::Phoenix.InputMapping inputMapping,
            string? description,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>? outputConfigs)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.EvaluatorId = evaluatorId ?? throw new global::System.ArgumentNullException(nameof(evaluatorId));
            this.InputMapping = inputMapping ?? throw new global::System.ArgumentNullException(nameof(inputMapping));
            this.Description = description;
            this.OutputConfigs = outputConfigs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDatasetEvaluatorRequest" /> class.
        /// </summary>
        public CreateDatasetEvaluatorRequest()
        {
        }

    }
}