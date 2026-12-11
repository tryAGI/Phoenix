#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Create Project Evaluator<br/>
        /// Bind an existing LLM, code, or decision evaluator definition to a project.<br/>
        /// The project identifier is decoded as a GlobalID first and otherwise treated as a name.<br/>
        /// SPAN evaluators run on matching sampled spans. TRACE and SESSION evaluators run once per<br/>
        /// trace or session, after the first quiet period following the evaluation delay. A name the<br/>
        /// project already uses is refused with 409 `already_exists` and that binding's<br/>
        /// `existing_id`.
        /// </summary>
        /// <param name="projectIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ProjectEvaluatorResponseBody> CreateProjectEvaluatorAsync(
            string projectIdentifier,

            global::Phoenix.CreateProjectEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Project Evaluator<br/>
        /// Bind an existing LLM, code, or decision evaluator definition to a project.<br/>
        /// The project identifier is decoded as a GlobalID first and otherwise treated as a name.<br/>
        /// SPAN evaluators run on matching sampled spans. TRACE and SESSION evaluators run once per<br/>
        /// trace or session, after the first quiet period following the evaluation delay. A name the<br/>
        /// project already uses is refused with 409 `already_exists` and that binding's<br/>
        /// `existing_id`.
        /// </summary>
        /// <param name="projectIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.ProjectEvaluatorResponseBody>> CreateProjectEvaluatorAsResponseAsync(
            string projectIdentifier,

            global::Phoenix.CreateProjectEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Project Evaluator<br/>
        /// Bind an existing LLM, code, or decision evaluator definition to a project.<br/>
        /// The project identifier is decoded as a GlobalID first and otherwise treated as a name.<br/>
        /// SPAN evaluators run on matching sampled spans. TRACE and SESSION evaluators run once per<br/>
        /// trace or session, after the first quiet period following the evaluation delay. A name the<br/>
        /// project already uses is refused with 409 `already_exists` and that binding's<br/>
        /// `existing_id`.
        /// </summary>
        /// <param name="projectIdentifier"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ProjectEvaluatorResponseBody> CreateProjectEvaluatorAsync(
            string projectIdentifier,
            string name,
            string evaluatorId,
            global::Phoenix.EvaluationTarget evaluationTarget,
            double samplingRate,
            string? filterCondition = default,
            bool? enabled = default,
            bool? tracingEnabled = default,
            global::Phoenix.InputMapping? inputMapping = default,
            int? evaluationDelaySeconds = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}