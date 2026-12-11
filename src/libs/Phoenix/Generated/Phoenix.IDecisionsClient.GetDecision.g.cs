#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Get a decision<br/>
        /// Retrieve a decision's name, description, and metadata by GlobalID or name. Its versions are listed by `GET /v1/decisions/{decision_identifier}/versions`.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetDecisionResponseBody> GetDecisionAsync(
            string decisionIdentifier,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a decision<br/>
        /// Retrieve a decision's name, description, and metadata by GlobalID or name. Its versions are listed by `GET /v1/decisions/{decision_identifier}/versions`.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetDecisionResponseBody>> GetDecisionAsResponseAsync(
            string decisionIdentifier,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}