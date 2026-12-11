#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// List decision version tags<br/>
        /// Retrieve a paginated list of the tags that point to a decision version.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="cursor">
        /// Cursor for pagination (a DecisionVersionTag GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of tags to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetDecisionVersionTagsResponseBody> GetDecisionVersionTagsAsync(
            string decisionVersionId,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List decision version tags<br/>
        /// Retrieve a paginated list of the tags that point to a decision version.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="cursor">
        /// Cursor for pagination (a DecisionVersionTag GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of tags to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetDecisionVersionTagsResponseBody>> GetDecisionVersionTagsAsResponseAsync(
            string decisionVersionId,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}