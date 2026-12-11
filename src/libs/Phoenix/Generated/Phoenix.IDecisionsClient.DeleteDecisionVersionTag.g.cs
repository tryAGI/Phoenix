#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Delete a decision version tag<br/>
        /// Delete a tag by name. The tag is resolved within the decision of the given version.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="tagName">
        /// The name of the tag to delete.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteDecisionVersionTagAsync(
            string decisionVersionId,
            string tagName,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete a decision version tag<br/>
        /// Delete a tag by name. The tag is resolved within the decision of the given version.
        /// </summary>
        /// <param name="decisionVersionId">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="tagName">
        /// The name of the tag to delete.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse> DeleteDecisionVersionTagAsResponseAsync(
            string decisionVersionId,
            string tagName,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}