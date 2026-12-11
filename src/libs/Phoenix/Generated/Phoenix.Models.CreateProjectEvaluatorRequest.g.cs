
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateProjectEvaluatorRequest
    {
        /// <summary>
        /// Unique among this project's evaluators.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// GlobalID of the LLM, code, or decision evaluator definition to run. Create a definition through POST /v1/evaluators first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EvaluatorId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_target")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.EvaluationTargetJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.EvaluationTarget EvaluationTarget { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampling_rate")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double SamplingRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_condition")]
        public string? FilterCondition { get; set; }

        /// <summary>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Whether each evaluation writes a trace to the project evaluator's trace project. A trace records the evaluator's inputs, outputs, latency, and token cost. With tracing off, evaluations still write their annotations but no trace: that saves storage, but the evaluator's cost and evaluation time are no longer measured. Changing it applies to evaluations that start afterwards and does not re-evaluate anything.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracing_enabled")]
        public bool? TracingEnabled { get; set; }

        /// <summary>
        /// Null uses the evaluator's mapping. LLM evaluators have none, so only variables rooted at input, output, or metadata bind (for example {{metadata.turns}}); anything else needs input_mapping.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        public global::Phoenix.InputMapping? InputMapping { get; set; }

        /// <summary>
        /// Quiet period in seconds before a TRACE or SESSION evaluator runs. Null stores the server default. SPAN evaluators reject a non-null delay and store 0.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_delay_seconds")]
        public int? EvaluationDelaySeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProjectEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Unique among this project's evaluators.
        /// </param>
        /// <param name="evaluatorId">
        /// GlobalID of the LLM, code, or decision evaluator definition to run. Create a definition through POST /v1/evaluators first.
        /// </param>
        /// <param name="evaluationTarget"></param>
        /// <param name="samplingRate"></param>
        /// <param name="filterCondition"></param>
        /// <param name="enabled">
        /// Default Value: true
        /// </param>
        /// <param name="tracingEnabled">
        /// Whether each evaluation writes a trace to the project evaluator's trace project. A trace records the evaluator's inputs, outputs, latency, and token cost. With tracing off, evaluations still write their annotations but no trace: that saves storage, but the evaluator's cost and evaluation time are no longer measured. Changing it applies to evaluations that start afterwards and does not re-evaluate anything.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="inputMapping">
        /// Null uses the evaluator's mapping. LLM evaluators have none, so only variables rooted at input, output, or metadata bind (for example {{metadata.turns}}); anything else needs input_mapping.
        /// </param>
        /// <param name="evaluationDelaySeconds">
        /// Quiet period in seconds before a TRACE or SESSION evaluator runs. Null stores the server default. SPAN evaluators reject a non-null delay and store 0.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateProjectEvaluatorRequest(
            string name,
            string evaluatorId,
            global::Phoenix.EvaluationTarget evaluationTarget,
            double samplingRate,
            string? filterCondition,
            bool? enabled,
            bool? tracingEnabled,
            global::Phoenix.InputMapping? inputMapping,
            int? evaluationDelaySeconds)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.EvaluatorId = evaluatorId ?? throw new global::System.ArgumentNullException(nameof(evaluatorId));
            this.EvaluationTarget = evaluationTarget;
            this.SamplingRate = samplingRate;
            this.FilterCondition = filterCondition;
            this.Enabled = enabled;
            this.TracingEnabled = tracingEnabled;
            this.InputMapping = inputMapping;
            this.EvaluationDelaySeconds = evaluationDelaySeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateProjectEvaluatorRequest" /> class.
        /// </summary>
        public CreateProjectEvaluatorRequest()
        {
        }

    }
}