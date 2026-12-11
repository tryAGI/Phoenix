#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Delete Evaluator<br/>
        /// Delete a definition that nothing binds; a missing evaluator is ignored.<br/>
        /// A definition still bound by a project or dataset is refused with 409; delete those<br/>
        /// bindings first. Deleting an LLM evaluator removes the tag that pins its version and keeps<br/>
        /// the prompt. Built-in evaluators cannot be deleted.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteEvaluatorAsync(
            string evaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Evaluator<br/>
        /// Delete a definition that nothing binds; a missing evaluator is ignored.<br/>
        /// A definition still bound by a project or dataset is refused with 409; delete those<br/>
        /// bindings first. Deleting an LLM evaluator removes the tag that pins its version and keeps<br/>
        /// the prompt. Built-in evaluators cannot be deleted.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse> DeleteEvaluatorAsResponseAsync(
            string evaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}