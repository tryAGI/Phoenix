
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchProjectEvaluatorRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sampling_rate")]
        public double? SamplingRate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filter_condition")]
        public string? FilterCondition { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Whether each evaluation writes a trace to the project evaluator's trace project. A trace records the evaluator's inputs, outputs, latency, and token cost. With tracing off, evaluations still write their annotations but no trace: that saves storage, but the evaluator's cost and evaluation time are no longer measured. Changing it applies to evaluations that start afterwards and does not re-evaluate anything.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tracing_enabled")]
        public bool? TracingEnabled { get; set; }

        /// <summary>
        /// Omit to preserve. Null clears the binding's mapping, so the evaluator's applies.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        public global::Phoenix.InputMapping? InputMapping { get; set; }

        /// <summary>
        /// Omit to preserve. Null resets a TRACE or SESSION delay to the server default. SPAN evaluators reject a non-null delay.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluation_delay_seconds")]
        public int? EvaluationDelaySeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProjectEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="samplingRate"></param>
        /// <param name="filterCondition"></param>
        /// <param name="enabled"></param>
        /// <param name="tracingEnabled">
        /// Whether each evaluation writes a trace to the project evaluator's trace project. A trace records the evaluator's inputs, outputs, latency, and token cost. With tracing off, evaluations still write their annotations but no trace: that saves storage, but the evaluator's cost and evaluation time are no longer measured. Changing it applies to evaluations that start afterwards and does not re-evaluate anything.
        /// </param>
        /// <param name="inputMapping">
        /// Omit to preserve. Null clears the binding's mapping, so the evaluator's applies.
        /// </param>
        /// <param name="evaluationDelaySeconds">
        /// Omit to preserve. Null resets a TRACE or SESSION delay to the server default. SPAN evaluators reject a non-null delay.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchProjectEvaluatorRequest(
            string? name,
            double? samplingRate,
            string? filterCondition,
            bool? enabled,
            bool? tracingEnabled,
            global::Phoenix.InputMapping? inputMapping,
            int? evaluationDelaySeconds)
        {
            this.Name = name;
            this.SamplingRate = samplingRate;
            this.FilterCondition = filterCondition;
            this.Enabled = enabled;
            this.TracingEnabled = tracingEnabled;
            this.InputMapping = inputMapping;
            this.EvaluationDelaySeconds = evaluationDelaySeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchProjectEvaluatorRequest" /> class.
        /// </summary>
        public PatchProjectEvaluatorRequest()
        {
        }

    }
}