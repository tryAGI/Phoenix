#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Delete a decision<br/>
        /// Delete a decision with all its versions, tags, and labels, by GlobalID or name. A decision run by an evaluator is refused with 409; delete the evaluator first. Experiments that ran a deleted version keep their results.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteDecisionAsync(
            string decisionIdentifier,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a decision<br/>
        /// Delete a decision with all its versions, tags, and labels, by GlobalID or name. A decision run by an evaluator is refused with 409; delete the evaluator first. Experiments that ran a deleted version keep their results.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse> DeleteDecisionAsResponseAsync(
            string decisionIdentifier,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}