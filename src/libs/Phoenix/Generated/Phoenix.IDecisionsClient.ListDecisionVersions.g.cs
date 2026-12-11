#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// List decision versions<br/>
        /// Retrieve a paginated list of a decision's versions, newest first.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="cursor">
        /// Cursor for pagination (a DecisionVersion GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of decision versions to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetDecisionVersionsResponseBody> ListDecisionVersionsAsync(
            string decisionIdentifier,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List decision versions<br/>
        /// Retrieve a paginated list of a decision's versions, newest first.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="cursor">
        /// Cursor for pagination (a DecisionVersion GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of decision versions to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetDecisionVersionsResponseBody>> ListDecisionVersionsAsResponseAsync(
            string decisionIdentifier,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}