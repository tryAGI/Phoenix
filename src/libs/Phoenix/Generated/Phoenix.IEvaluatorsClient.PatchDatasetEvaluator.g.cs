#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Patch Dataset Evaluator<br/>
        /// Update only the binding. Dataset and evaluator references are immutable.<br/>
        /// LLM output overrides must be categorical. Decision bindings always inherit their<br/>
        /// output configs. Use /evaluators/{evaluator_id} to modify a shared definition.
        /// </summary>
        /// <param name="datasetEvaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DatasetEvaluatorResponseBody> PatchDatasetEvaluatorAsync(
            string datasetEvaluatorId,

            global::Phoenix.PatchDatasetEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Dataset Evaluator<br/>
        /// Update only the binding. Dataset and evaluator references are immutable.<br/>
        /// LLM output overrides must be categorical. Decision bindings always inherit their<br/>
        /// output configs. Use /evaluators/{evaluator_id} to modify a shared definition.
        /// </summary>
        /// <param name="datasetEvaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.DatasetEvaluatorResponseBody>> PatchDatasetEvaluatorAsResponseAsync(
            string datasetEvaluatorId,

            global::Phoenix.PatchDatasetEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Dataset Evaluator<br/>
        /// Update only the binding. Dataset and evaluator references are immutable.<br/>
        /// LLM output overrides must be categorical. Decision bindings always inherit their<br/>
        /// output configs. Use /evaluators/{evaluator_id} to modify a shared definition.
        /// </summary>
        /// <param name="datasetEvaluatorId"></param>
        /// <param name="name"></param>
        /// <param name="inputMapping"></param>
        /// <param name="description">
        /// Omit to preserve; null restores inheritance.
        /// </param>
        /// <param name="outputConfigs">
        /// Omit to keep the current setting. Null restores inheritance. An override needs at least one config with a unique name for each output. LLM bindings accept only categorical configs. Decision bindings always inherit their configs and reject non-null overrides.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DatasetEvaluatorResponseBody> PatchDatasetEvaluatorAsync(
            string datasetEvaluatorId,
            string? name = default,
            global::Phoenix.InputMapping? inputMapping = default,
            string? description = default,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>? outputConfigs = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}