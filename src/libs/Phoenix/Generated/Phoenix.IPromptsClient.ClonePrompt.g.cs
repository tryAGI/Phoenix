#nullable enable

namespace Phoenix
{
    public partial interface IPromptsClient
    {
        /// <summary>
        /// Clone a prompt<br/>
        /// Clone a prompt and all of its versions. Tags are not copied. Returns 409 if a prompt with the given name already exists.
        /// </summary>
        /// <param name="promptIdentifier">
        /// The identifier of the prompt to clone, i.e. name or ID.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ClonePromptResponseBody> ClonePromptAsync(
            string promptIdentifier,

            global::Phoenix.ClonePromptRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a prompt<br/>
        /// Clone a prompt and all of its versions. Tags are not copied. Returns 409 if a prompt with the given name already exists.
        /// </summary>
        /// <param name="promptIdentifier">
        /// The identifier of the prompt to clone, i.e. name or ID.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.ClonePromptResponseBody>> ClonePromptAsResponseAsync(
            string promptIdentifier,

            global::Phoenix.ClonePromptRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Clone a prompt<br/>
        /// Clone a prompt and all of its versions. Tags are not copied. Returns 409 if a prompt with the given name already exists.
        /// </summary>
        /// <param name="promptIdentifier">
        /// The identifier of the prompt to clone, i.e. name or ID.
        /// </param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="metadata"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.ClonePromptResponseBody> ClonePromptAsync(
            string promptIdentifier,
            string name,
            string? description = default,
            object? metadata = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}