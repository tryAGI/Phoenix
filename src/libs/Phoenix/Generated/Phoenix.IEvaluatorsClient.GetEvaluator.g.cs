#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Get Evaluator<br/>
        /// Read a definition, including its current code or the prompt version it runs.<br/>
        /// Built-in definitions are read-only.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.EvaluatorDefinitionResponseBody> GetEvaluatorAsync(
            string evaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Evaluator<br/>
        /// Read a definition, including its current code or the prompt version it runs.<br/>
        /// Built-in definitions are read-only.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.EvaluatorDefinitionResponseBody>> GetEvaluatorAsResponseAsync(
            string evaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}