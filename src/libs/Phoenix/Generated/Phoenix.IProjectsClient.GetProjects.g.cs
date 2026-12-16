#nullable enable

namespace Phoenix
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// List all projects<br/>
        /// Retrieve a paginated list of all projects in the system.
        /// </summary>
        /// <param name="cursor">
        /// Cursor for pagination (project ID)
        /// </param>
        /// <param name="limit">
        /// The max number of projects to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="includeExperimentProjects">
        /// Include experiment projects in the response. Experiment projects are created from running experiments.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeDatasetEvaluatorProjects">
        /// Include dataset evaluator projects in the response. Dataset evaluator projects are created when running experiments with persisted evaluators.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeProjectEvaluatorTraceProjects">
        /// Include project evaluator trace projects in the response. These projects hold the execution traces of online evaluators and are created with each evaluator.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="nameContains">
        /// Return only projects whose name contains this substring (case-insensitive).
        /// </param>
        /// <param name="includeCost">
        /// Include prompt, completion, and total costs (USD) and token counts.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeCostDetails">
        /// Include the cost summary and details by token type and prompt or completion.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetProjectsResponseBody> GetProjectsAsync(
            string? cursor = default,
            int? limit = default,
            bool? includeExperimentProjects = default,
            bool? includeDatasetEvaluatorProjects = default,
            bool? includeProjectEvaluatorTraceProjects = default,
            string? nameContains = default,
            bool? includeCost = default,
            bool? includeCostDetails = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List all projects<br/>
        /// Retrieve a paginated list of all projects in the system.
        /// </summary>
        /// <param name="cursor">
        /// Cursor for pagination (project ID)
        /// </param>
        /// <param name="limit">
        /// The max number of projects to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="includeExperimentProjects">
        /// Include experiment projects in the response. Experiment projects are created from running experiments.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeDatasetEvaluatorProjects">
        /// Include dataset evaluator projects in the response. Dataset evaluator projects are created when running experiments with persisted evaluators.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeProjectEvaluatorTraceProjects">
        /// Include project evaluator trace projects in the response. These projects hold the execution traces of online evaluators and are created with each evaluator.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="nameContains">
        /// Return only projects whose name contains this substring (case-insensitive).
        /// </param>
        /// <param name="includeCost">
        /// Include prompt, completion, and total costs (USD) and token counts.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeCostDetails">
        /// Include the cost summary and details by token type and prompt or completion.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetProjectsResponseBody>> GetProjectsAsResponseAsync(
            string? cursor = default,
            int? limit = default,
            bool? includeExperimentProjects = default,
            bool? includeDatasetEvaluatorProjects = default,
            bool? includeProjectEvaluatorTraceProjects = default,
            string? nameContains = default,
            bool? includeCost = default,
            bool? includeCostDetails = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}