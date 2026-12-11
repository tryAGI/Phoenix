#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Delete Dataset Evaluators<br/>
        /// Delete up to 1000 of a dataset's bindings in one transaction.<br/>
        /// Missing bindings are ignored; a binding of another dataset is refused with 422 before<br/>
        /// any change. Each deleted binding's trace project and recorded traces are removed; evaluator<br/>
        /// definitions and prompts are kept.
        /// </summary>
        /// <param name="datasetIdentifier"></param>
        /// <param name="datasetEvaluatorId">
        /// GlobalIDs of this dataset's bindings to delete; repeat for each.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteDatasetEvaluatorsAsync(
            string datasetIdentifier,
            global::System.Collections.Generic.IList<string> datasetEvaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Dataset Evaluators<br/>
        /// Delete up to 1000 of a dataset's bindings in one transaction.<br/>
        /// Missing bindings are ignored; a binding of another dataset is refused with 422 before<br/>
        /// any change. Each deleted binding's trace project and recorded traces are removed; evaluator<br/>
        /// definitions and prompts are kept.
        /// </summary>
        /// <param name="datasetIdentifier"></param>
        /// <param name="datasetEvaluatorId">
        /// GlobalIDs of this dataset's bindings to delete; repeat for each.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse> DeleteDatasetEvaluatorsAsResponseAsync(
            string datasetIdentifier,
            global::System.Collections.Generic.IList<string> datasetEvaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}