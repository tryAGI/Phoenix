#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Get Project Evaluators<br/>
        /// List evaluator bindings in a project. The identifier is decoded as a GlobalID first and<br/>
        /// otherwise treated as a name.
        /// </summary>
        /// <param name="projectIdentifier"></param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ProjectEvaluatorsResponseBody> GetProjectEvaluatorsAsync(
            string projectIdentifier,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Project Evaluators<br/>
        /// List evaluator bindings in a project. The identifier is decoded as a GlobalID first and<br/>
        /// otherwise treated as a name.
        /// </summary>
        /// <param name="projectIdentifier"></param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.ProjectEvaluatorsResponseBody>> GetProjectEvaluatorsAsResponseAsync(
            string projectIdentifier,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}