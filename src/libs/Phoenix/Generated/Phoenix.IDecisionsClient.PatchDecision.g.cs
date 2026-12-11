#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Update a decision<br/>
        /// Update a decision's description and/or metadata by GlobalID or name. An omitted field is left unchanged; a null description clears it, and metadata is replaced as a whole. At least one field is required.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.PatchDecisionResponseBody> PatchDecisionAsync(
            string decisionIdentifier,

            global::Phoenix.PatchDecisionRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a decision<br/>
        /// Update a decision's description and/or metadata by GlobalID or name. An omitted field is left unchanged; a null description clears it, and metadata is replaced as a whole. At least one field is required.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.PatchDecisionResponseBody>> PatchDecisionAsResponseAsync(
            string decisionIdentifier,

            global::Phoenix.PatchDecisionRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a decision<br/>
        /// Update a decision's description and/or metadata by GlobalID or name. An omitted field is left unchanged; a null description clears it, and metadata is replaced as a whole. At least one field is required.
        /// </summary>
        /// <param name="decisionIdentifier">
        /// The identifier of the decision: its GlobalID or name.
        /// </param>
        /// <param name="description"></param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.PatchDecisionResponseBody> PatchDecisionAsync(
            string decisionIdentifier,
            string? description = default,
            object? metadata = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}