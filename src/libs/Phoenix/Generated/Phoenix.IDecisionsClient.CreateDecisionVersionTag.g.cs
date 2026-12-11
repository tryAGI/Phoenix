#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Tag a decision version<br/>
        /// Point a tag at a decision version. Tag names are unique within a decision: if the version's decision already has a tag of this name, it moves to this version and keeps its description unless a new one is given. Returns 201 with the tag when it was created, or 200 when an existing tag moved.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreateDecisionVersionTagResponseBody> CreateDecisionVersionTagAsync(
            string decisionVersionId,

            global::Phoenix.DecisionVersionTagData request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Tag a decision version<br/>
        /// Point a tag at a decision version. Tag names are unique within a decision: if the version's decision already has a tag of this name, it moves to this version and keeps its description unless a new one is given. Returns 201 with the tag when it was created, or 200 when an existing tag moved.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.CreateDecisionVersionTagResponseBody>> CreateDecisionVersionTagAsResponseAsync(
            string decisionVersionId,

            global::Phoenix.DecisionVersionTagData request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Tag a decision version<br/>
        /// Point a tag at a decision version. Tag names are unique within a decision: if the version's decision already has a tag of this name, it moves to this version and keeps its description unless a new one is given. Returns 201 with the tag when it was created, or 200 when an existing tag moved.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="name"></param>
        /// <param name="description">
        /// The tag's description. When moving an existing tag, null keeps its own.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreateDecisionVersionTagResponseBody> CreateDecisionVersionTagAsync(
            string decisionVersionId,
            string name,
            string? description = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}