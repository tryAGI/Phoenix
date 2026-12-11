#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Delete Dataset Evaluator<br/>
        /// Delete a binding; a missing binding is ignored.<br/>
        /// The binding's trace project and recorded traces are deleted. Its evaluator definition and<br/>
        /// prompt are kept. Delete a definition that nothing binds with<br/>
        /// DELETE /v1/evaluators/{evaluator_id}.
        /// </summary>
        /// <param name="datasetEvaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteDatasetEvaluatorAsync(
            string datasetEvaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Dataset Evaluator<br/>
        /// Delete a binding; a missing binding is ignored.<br/>
        /// The binding's trace project and recorded traces are deleted. Its evaluator definition and<br/>
        /// prompt are kept. Delete a definition that nothing binds with<br/>
        /// DELETE /v1/evaluators/{evaluator_id}.
        /// </summary>
        /// <param name="datasetEvaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse> DeleteDatasetEvaluatorAsResponseAsync(
            string datasetEvaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}