#nullable enable

namespace Phoenix
{
    public partial interface IDecisionsClient
    {
        /// <summary>
        /// Update a decision label<br/>
        /// Update a decision label's name, color, and/or description. An omitted field is left unchanged; at least one is required. A taken name is refused with 409.
        /// </summary>
        /// <param name="decisionLabelId">
        /// The GlobalID of the decision label.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DecisionLabelResponseBody> PatchDecisionLabelAsync(
            string decisionLabelId,

            global::Phoenix.PatchDecisionLabelRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a decision label<br/>
        /// Update a decision label's name, color, and/or description. An omitted field is left unchanged; at least one is required. A taken name is refused with 409.
        /// </summary>
        /// <param name="decisionLabelId">
        /// The GlobalID of the decision label.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.DecisionLabelResponseBody>> PatchDecisionLabelAsResponseAsync(
            string decisionLabelId,

            global::Phoenix.PatchDecisionLabelRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a decision label<br/>
        /// Update a decision label's name, color, and/or description. An omitted field is left unchanged; at least one is required. A taken name is refused with 409.
        /// </summary>
        /// <param name="decisionLabelId">
        /// The GlobalID of the decision label.
        /// </param>
        /// <param name="name">
        /// The label's new name.
        /// </param>
        /// <param name="color">
        /// The label's new color.
        /// </param>
        /// <param name="description">
        /// The label's new description (null clears it).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.DecisionLabelResponseBody> PatchDecisionLabelAsync(
            string decisionLabelId,
            string? name = default,
            string? color = default,
            string? description = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}