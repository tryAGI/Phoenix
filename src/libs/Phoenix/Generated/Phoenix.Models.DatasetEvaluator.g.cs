
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetEvaluator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DatasetId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EvaluatorId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.DatasetEvaluatorEvaluatorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DatasetEvaluatorEvaluatorType EvaluatorType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trace_project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TraceProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.InputMapping InputMapping { get; set; }

        /// <summary>
        /// This binding's description override; null means it inherits the evaluator's description.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// This binding's output config override; null means it inherits the evaluator's output configs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item>? OutputConfigs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluator" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="datasetId"></param>
        /// <param name="evaluatorId"></param>
        /// <param name="evaluatorType"></param>
        /// <param name="traceProjectId"></param>
        /// <param name="name"></param>
        /// <param name="inputMapping"></param>
        /// <param name="description">
        /// This binding's description override; null means it inherits the evaluator's description.
        /// </param>
        /// <param name="outputConfigs">
        /// This binding's output config override; null means it inherits the evaluator's output configs.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetEvaluator(
            string id,
            string datasetId,
            string evaluatorId,
            global::Phoenix.DatasetEvaluatorEvaluatorType evaluatorType,
            string traceProjectId,
            string name,
            global::Phoenix.InputMapping inputMapping,
            string? description,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item>? outputConfigs)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.DatasetId = datasetId ?? throw new global::System.ArgumentNullException(nameof(datasetId));
            this.EvaluatorId = evaluatorId ?? throw new global::System.ArgumentNullException(nameof(evaluatorId));
            this.EvaluatorType = evaluatorType;
            this.TraceProjectId = traceProjectId ?? throw new global::System.ArgumentNullException(nameof(traceProjectId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.InputMapping = inputMapping ?? throw new global::System.ArgumentNullException(nameof(inputMapping));
            this.Description = description;
            this.OutputConfigs = outputConfigs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluator" /> class.
        /// </summary>
        public DatasetEvaluator()
        {
        }

    }
}