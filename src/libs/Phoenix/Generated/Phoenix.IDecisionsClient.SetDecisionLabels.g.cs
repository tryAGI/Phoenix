#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Replace a decision's labels<br/>
        /// Replace the set of labels applied to a decision: listed labels not yet applied are added, and applied labels not listed are removed. An empty list removes all labels.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DecisionLabelsResponseBody> SetDecisionLabelsAsync(
            string decisionIdentifier,

            global::Phoenix.SetDecisionLabelsRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace a decision's labels<br/>
        /// Replace the set of labels applied to a decision: listed labels not yet applied are added, and applied labels not listed are removed. An empty list removes all labels.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.DecisionLabelsResponseBody>> SetDecisionLabelsAsResponseAsync(
            string decisionIdentifier,

            global::Phoenix.SetDecisionLabelsRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Replace a decision's labels<br/>
        /// Replace the set of labels applied to a decision: listed labels not yet applied are added, and applied labels not listed are removed. An empty list removes all labels.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="decisionLabelIds">
        /// The complete set of decision label GlobalIDs to apply. Labels not in this list are removed from the decision; an empty list removes all labels.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DecisionLabelsResponseBody> SetDecisionLabelsAsync(
            string decisionIdentifier,
            global::System.Collections.Generic.IList<string> decisionLabelIds,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}