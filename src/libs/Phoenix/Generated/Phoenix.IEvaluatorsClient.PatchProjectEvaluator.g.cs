#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Patch Project Evaluator<br/>
        /// Update only binding settings. Evaluation target and evaluator kind are immutable.
        /// </summary>
        /// <param name="projectEvaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ProjectEvaluatorResponseBody> PatchProjectEvaluatorAsync(
            string projectEvaluatorId,

            global::Phoenix.PatchProjectEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Project Evaluator<br/>
        /// Update only binding settings. Evaluation target and evaluator kind are immutable.
        /// </summary>
        /// <param name="projectEvaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.ProjectEvaluatorResponseBody>> PatchProjectEvaluatorAsResponseAsync(
            string projectEvaluatorId,

            global::Phoenix.PatchProjectEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Project Evaluator<br/>
        /// Update only binding settings. Evaluation target and evaluator kind are immutable.
        /// </summary>
        /// <param name="projectEvaluatorId"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ProjectEvaluatorResponseBody> PatchProjectEvaluatorAsync(
            string projectEvaluatorId,
            string? name = default,
            double? samplingRate = default,
            string? filterCondition = default,
            bool? enabled = default,
            bool? tracingEnabled = default,
            global::Phoenix.InputMapping? inputMapping = default,
            int? evaluationDelaySeconds = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}