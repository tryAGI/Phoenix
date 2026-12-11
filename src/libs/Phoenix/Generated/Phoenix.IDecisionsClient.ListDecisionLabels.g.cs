#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// List decision labels<br/>
        /// Retrieve a paginated list of decision labels, newest first.
        /// </summary>
        /// <param name="cursor">
        /// Cursor for pagination (a DecisionLabel GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of labels to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetDecisionLabelsResponseBody> ListDecisionLabelsAsync(
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List decision labels<br/>
        /// Retrieve a paginated list of decision labels, newest first.
        /// </summary>
        /// <param name="cursor">
        /// Cursor for pagination (a DecisionLabel GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of labels to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetDecisionLabelsResponseBody>> ListDecisionLabelsAsResponseAsync(
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}