#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Get a decision version by ID<br/>
        /// Retrieve a specific decision version by its GlobalID.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetDecisionVersionResponseBody> GetDecisionVersionByDecisionVersionIdAsync(
            string decisionVersionId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a decision version by ID<br/>
        /// Retrieve a specific decision version by its GlobalID.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetDecisionVersionResponseBody>> GetDecisionVersionByDecisionVersionIdAsResponseAsync(
            string decisionVersionId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}