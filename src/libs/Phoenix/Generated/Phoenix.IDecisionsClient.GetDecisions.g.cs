#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// List decisions<br/>
        /// Retrieve a paginated list of saved decisions, newest first, optionally filtered by name or label. A decision can have multiple versions.
        /// </summary>
        /// <param name="cursor">
        /// Cursor for pagination (a Decision GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of decisions to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="name">
        /// Only decisions whose name contains this text, ignoring case.
        /// </param>
        /// <param name="label">
        /// Only decisions with any of these labels, each given by its name or its DecisionLabel GlobalID. Repeat the parameter for more than one.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetDecisionsResponseBody> GetDecisionsAsync(
            string? cursor = default,
            int? limit = default,
            string? name = default,
            global::System.Collections.Generic.IList<string>? label = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List decisions<br/>
        /// Retrieve a paginated list of saved decisions, newest first, optionally filtered by name or label. A decision can have multiple versions.
        /// </summary>
        /// <param name="cursor">
        /// Cursor for pagination (a Decision GlobalID)
        /// </param>
        /// <param name="limit">
        /// The max number of decisions to return at a time.<br/>
        /// Default Value: 100
        /// </param>
        /// <param name="name">
        /// Only decisions whose name contains this text, ignoring case.
        /// </param>
        /// <param name="label">
        /// Only decisions with any of these labels, each given by its name or its DecisionLabel GlobalID. Repeat the parameter for more than one.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetDecisionsResponseBody>> GetDecisionsAsResponseAsync(
            string? cursor = default,
            int? limit = default,
            string? name = default,
            global::System.Collections.Generic.IList<string>? label = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}