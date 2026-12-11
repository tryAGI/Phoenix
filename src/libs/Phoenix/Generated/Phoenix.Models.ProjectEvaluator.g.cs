
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectEvaluator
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
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ProjectId { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.ProjectEvaluatorEvaluatorTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.ProjectEvaluatorEvaluatorType EvaluatorType { get; set; }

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
        /// Written in the filter language of the target: span, trace, or session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_condition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FilterCondition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Whether each evaluation writes a trace to the project evaluator's trace project. A trace records the evaluator's inputs, outputs, latency, and token cost. With tracing off, evaluations still write their annotations but no trace: that saves storage, but the evaluator's cost and evaluation time are no longer measured. Changing it applies to evaluations that start afterwards and does not re-evaluate anything.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracing_enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool TracingEnabled { get; set; }

        /// <summary>
        /// The binding's own input mapping; null means the evaluator's mapping applies (LLM evaluators have none).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        public global::Phoenix.InputMapping? InputMapping { get; set; }

        /// <summary>
        /// Quiet period for TRACE and SESSION evaluators; 0 for SPAN, which evaluates spans as they arrive.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_delay_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int EvaluationDelaySeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectEvaluator" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="projectId"></param>
        /// <param name="evaluatorId"></param>
        /// <param name="evaluatorType"></param>
        /// <param name="traceProjectId"></param>
        /// <param name="name"></param>
        /// <param name="evaluationTarget"></param>
        /// <param name="samplingRate"></param>
        /// <param name="filterCondition">
        /// Written in the filter language of the target: span, trace, or session.
        /// </param>
        /// <param name="enabled"></param>
        /// <param name="tracingEnabled">
        /// Whether each evaluation writes a trace to the project evaluator's trace project. A trace records the evaluator's inputs, outputs, latency, and token cost. With tracing off, evaluations still write their annotations but no trace: that saves storage, but the evaluator's cost and evaluation time are no longer measured. Changing it applies to evaluations that start afterwards and does not re-evaluate anything.
        /// </param>
        /// <param name="evaluationDelaySeconds">
        /// Quiet period for TRACE and SESSION evaluators; 0 for SPAN, which evaluates spans as they arrive.
        /// </param>
        /// <param name="inputMapping">
        /// The binding's own input mapping; null means the evaluator's mapping applies (LLM evaluators have none).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectEvaluator(
            string id,
            string projectId,
            string evaluatorId,
            global::Phoenix.ProjectEvaluatorEvaluatorType evaluatorType,
            string traceProjectId,
            string name,
            global::Phoenix.EvaluationTarget evaluationTarget,
            double samplingRate,
            string filterCondition,
            bool enabled,
            bool tracingEnabled,
            int evaluationDelaySeconds,
            global::Phoenix.InputMapping? inputMapping)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.ProjectId = projectId ?? throw new global::System.ArgumentNullException(nameof(projectId));
            this.EvaluatorId = evaluatorId ?? throw new global::System.ArgumentNullException(nameof(evaluatorId));
            this.EvaluatorType = evaluatorType;
            this.TraceProjectId = traceProjectId ?? throw new global::System.ArgumentNullException(nameof(traceProjectId));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.EvaluationTarget = evaluationTarget;
            this.SamplingRate = samplingRate;
            this.FilterCondition = filterCondition ?? throw new global::System.ArgumentNullException(nameof(filterCondition));
            this.Enabled = enabled;
            this.TracingEnabled = tracingEnabled;
            this.InputMapping = inputMapping;
            this.EvaluationDelaySeconds = evaluationDelaySeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectEvaluator" /> class.
        /// </summary>
        public ProjectEvaluator()
        {
        }

    }
}