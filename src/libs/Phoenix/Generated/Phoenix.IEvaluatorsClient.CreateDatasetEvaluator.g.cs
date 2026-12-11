#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Create Dataset Evaluator<br/>
        /// Bind an existing evaluator definition to a dataset.<br/>
        /// The dataset identifier is decoded as a GlobalID first and otherwise treated as a name.<br/>
        /// Binding descriptions and output configurations override the shared definition; null<br/>
        /// inherits it. Decision bindings always inherit their output configurations.<br/>
        /// Input mappings are always dataset-specific. A name the dataset already uses<br/>
        /// is refused with 409 `already_exists` and that binding's `existing_id`. This registers an<br/>
        /// evaluator and does not run an experiment.
        /// </summary>
        /// <param name="datasetIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DatasetEvaluatorResponseBody> CreateDatasetEvaluatorAsync(
            string datasetIdentifier,

            global::Phoenix.CreateDatasetEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Dataset Evaluator<br/>
        /// Bind an existing evaluator definition to a dataset.<br/>
        /// The dataset identifier is decoded as a GlobalID first and otherwise treated as a name.<br/>
        /// Binding descriptions and output configurations override the shared definition; null<br/>
        /// inherits it. Decision bindings always inherit their output configurations.<br/>
        /// Input mappings are always dataset-specific. A name the dataset already uses<br/>
        /// is refused with 409 `already_exists` and that binding's `existing_id`. This registers an<br/>
        /// evaluator and does not run an experiment.
        /// </summary>
        /// <param name="datasetIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.DatasetEvaluatorResponseBody>> CreateDatasetEvaluatorAsResponseAsync(
            string datasetIdentifier,

            global::Phoenix.CreateDatasetEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Dataset Evaluator<br/>
        /// Bind an existing evaluator definition to a dataset.<br/>
        /// The dataset identifier is decoded as a GlobalID first and otherwise treated as a name.<br/>
        /// Binding descriptions and output configurations override the shared definition; null<br/>
        /// inherits it. Decision bindings always inherit their output configurations.<br/>
        /// Input mappings are always dataset-specific. A name the dataset already uses<br/>
        /// is refused with 409 `already_exists` and that binding's `existing_id`. This registers an<br/>
        /// evaluator and does not run an experiment.
        /// </summary>
        /// <param name="datasetIdentifier"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DatasetEvaluatorResponseBody> CreateDatasetEvaluatorAsync(
            string datasetIdentifier,
            string name,
            string evaluatorId,
            global::Phoenix.InputMapping inputMapping,
            string? description = default,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>? outputConfigs = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}