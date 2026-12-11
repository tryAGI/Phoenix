#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Clone a decision<br/>
        /// Create a new decision that copies a decision's version history, by GlobalID or name. Each copied version keeps its author; tags are not copied. The copy's `source_decision_id` names the source. A name that is taken is refused with 409.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CloneDecisionResponseBody> CloneDecisionAsync(
            string decisionIdentifier,

            global::Phoenix.CloneDecisionRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a decision<br/>
        /// Create a new decision that copies a decision's version history, by GlobalID or name. Each copied version keeps its author; tags are not copied. The copy's `source_decision_id` names the source. A name that is taken is refused with 409.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.CloneDecisionResponseBody>> CloneDecisionAsResponseAsync(
            string decisionIdentifier,

            global::Phoenix.CloneDecisionRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a decision<br/>
        /// Create a new decision that copies a decision's version history, by GlobalID or name. Each copied version keeps its author; tags are not copied. The copy's `source_decision_id` names the source. A name that is taken is refused with 409.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="name">
        /// The new decision's name. It must not be taken.
        /// </param>
        /// <param name="description">
        /// The copy's description. Omit to copy the source's.
        /// </param>
        /// <param name="metadata">
        /// The copy's metadata. Omit to copy the source's.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CloneDecisionResponseBody> CloneDecisionAsync(
            string decisionIdentifier,
            string name,
            string? description = default,
            object? metadata = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}