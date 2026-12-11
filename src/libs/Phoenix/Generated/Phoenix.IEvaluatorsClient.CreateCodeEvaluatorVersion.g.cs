#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Create Code Evaluator Version<br/>
        /// Append immutable code, returning 200 when it matches the current version.<br/>
        /// Configuration sent alongside (sandbox, input mapping, outputs, description) is applied in<br/>
        /// the same transaction, so bindings never see new code with the old configuration. Pass<br/>
        /// `expected_current_version_id` to be refused with 409 if another deployment landed first.<br/>
        /// Deduplication compares against the current version only, so restoring older source<br/>
        /// creates another version.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreatedCodeEvaluatorVersionResponseBody> CreateCodeEvaluatorVersionAsync(
            string evaluatorId,

            global::Phoenix.CodeEvaluatorVersionRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Code Evaluator Version<br/>
        /// Append immutable code, returning 200 when it matches the current version.<br/>
        /// Configuration sent alongside (sandbox, input mapping, outputs, description) is applied in<br/>
        /// the same transaction, so bindings never see new code with the old configuration. Pass<br/>
        /// `expected_current_version_id` to be refused with 409 if another deployment landed first.<br/>
        /// Deduplication compares against the current version only, so restoring older source<br/>
        /// creates another version.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.CreatedCodeEvaluatorVersionResponseBody>> CreateCodeEvaluatorVersionAsResponseAsync(
            string evaluatorId,

            global::Phoenix.CodeEvaluatorVersionRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Code Evaluator Version<br/>
        /// Append immutable code, returning 200 when it matches the current version.<br/>
        /// Configuration sent alongside (sandbox, input mapping, outputs, description) is applied in<br/>
        /// the same transaction, so bindings never see new code with the old configuration. Pass<br/>
        /// `expected_current_version_id` to be refused with 409 if another deployment landed first.<br/>
        /// Deduplication compares against the current version only, so restoring older source<br/>
        /// creates another version.
        /// </summary>
        /// <param name="evaluatorId"></param>
        /// <param name="sourceCode"></param>
        /// <param name="expectedCurrentVersionId">
        /// GlobalID of the version the caller believes is current. When another version has been appended since, the request is refused with 409 instead of deploying over it.
        /// </param>
        /// <param name="description">
        /// Configuration applied together with the new code. Omit to keep.
        /// </param>
        /// <param name="sandboxConfigId">
        /// Sandbox to run the new code in. Omit to keep; null clears it.
        /// </param>
        /// <param name="inputMapping">
        /// Default input mapping for the new code's arguments. Omit to keep.
        /// </param>
        /// <param name="outputConfigs">
        /// Outputs the new code produces. Omit to keep.
        /// </param>
        /// <param name="inputSchema">
        /// Describes the evaluator's inputs, in the shape input_schema is returned. Only each property's description is stored; the inputs themselves come from the prompt's variables or the code's parameters, and describing one they do not declare is refused with 422. Omit to keep the stored descriptions of the parameters the new code still declares; null clears them.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreatedCodeEvaluatorVersionResponseBody> CreateCodeEvaluatorVersionAsync(
            string evaluatorId,
            string sourceCode,
            string? expectedCurrentVersionId = default,
            string? description = default,
            string? sandboxConfigId = default,
            global::Phoenix.InputMapping? inputMapping = default,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>? outputConfigs = default,
            object? inputSchema = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}