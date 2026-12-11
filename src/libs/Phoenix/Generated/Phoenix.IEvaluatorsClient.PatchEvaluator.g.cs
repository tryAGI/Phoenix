#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Patch Evaluator<br/>
        /// Edit a definition; the change applies to every binding that references it.<br/>
        /// Omitted fields keep their values. Code is appended through the versions endpoint and<br/>
        /// prompt content through the prompts API; this route only moves pointers to them.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.EvaluatorDefinitionResponseBody> PatchEvaluatorAsync(
            string evaluatorId,

            global::Phoenix.PatchEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Evaluator<br/>
        /// Edit a definition; the change applies to every binding that references it.<br/>
        /// Omitted fields keep their values. Code is appended through the versions endpoint and<br/>
        /// prompt content through the prompts API; this route only moves pointers to them.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.EvaluatorDefinitionResponseBody>> PatchEvaluatorAsResponseAsync(
            string evaluatorId,

            global::Phoenix.PatchEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Patch Evaluator<br/>
        /// Edit a definition; the change applies to every binding that references it.<br/>
        /// Omitted fields keep their values. Code is appended through the versions endpoint and<br/>
        /// prompt content through the prompts API; this route only moves pointers to them.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.EvaluatorDefinitionResponseBody> PatchEvaluatorAsync(
            string evaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}