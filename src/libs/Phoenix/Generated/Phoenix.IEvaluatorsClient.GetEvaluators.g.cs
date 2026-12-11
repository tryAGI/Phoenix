#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Get Evaluators<br/>
        /// List evaluator definitions, newest first, whether or not anything binds them.<br/>
        /// Items are identified by their own typed ids, and the cursor is a separate value:<br/>
        /// pass `next_cursor` back as is.
        /// </summary>
        /// <param name="type">
        /// Return one kind only.
        /// </param>
        /// <param name="name">
        /// Return the evaluator with this name.
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.EvaluatorDefinitionsResponseBody> GetEvaluatorsAsync(
            global::Phoenix.GetEvaluatorsType? type = default,
            string? name = default,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Evaluators<br/>
        /// List evaluator definitions, newest first, whether or not anything binds them.<br/>
        /// Items are identified by their own typed ids, and the cursor is a separate value:<br/>
        /// pass `next_cursor` back as is.
        /// </summary>
        /// <param name="type">
        /// Return one kind only.
        /// </param>
        /// <param name="name">
        /// Return the evaluator with this name.
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.EvaluatorDefinitionsResponseBody>> GetEvaluatorsAsResponseAsync(
            global::Phoenix.GetEvaluatorsType? type = default,
            string? name = default,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}