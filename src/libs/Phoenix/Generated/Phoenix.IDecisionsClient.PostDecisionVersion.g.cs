#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Create a decision or add a version<br/>
        /// Create a decision with its initial version. If a decision with `decision.name` already exists, add the version to it instead; that decision's description and metadata change only when given. Optional `tags` are set on the new version, moving any tag of that name from another version of the decision.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreateDecisionResponseBody> PostDecisionVersionAsync(

            global::Phoenix.CreateDecisionRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a decision or add a version<br/>
        /// Create a decision with its initial version. If a decision with `decision.name` already exists, add the version to it instead; that decision's description and metadata change only when given. Optional `tags` are set on the new version, moving any tag of that name from another version of the decision.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.CreateDecisionResponseBody>> PostDecisionVersionAsResponseAsync(

            global::Phoenix.CreateDecisionRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a decision or add a version<br/>
        /// Create a decision with its initial version. If a decision with `decision.name` already exists, add the version to it instead; that decision's description and metadata change only when given. Optional `tags` are set on the new version, moving any tag of that name from another version of the decision.
        /// </summary>
        /// <param name="decision">
        /// The decision to create, or to add a version to when one with this name exists.<br/>
        /// When the decision exists, an omitted description or metadata leaves it unchanged.
        /// </param>
        /// <param name="version">
        /// A decision version to save: its template format, state template, questions, and the<br/>
        /// model that answers. Saved versions are immutable; saving again adds a version.
        /// </param>
        /// <param name="tags"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreateDecisionResponseBody> PostDecisionVersionAsync(
            global::Phoenix.DecisionData decision,
            global::Phoenix.DecisionVersionData version,
            global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? tags = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}