#nullable enable

namespace Phoenix
{
    public partial interface IPromptsClient
    {
        /// <summary>
        /// Add tag to prompt version<br/>
        /// Point a tag at a prompt version. Tag names are unique within a prompt: if the version's prompt already has a tag of this name, it moves to this version. Returns 201 with the tag when it was created, or 200 when an existing tag moved.
        /// </summary>
        /// <param name="promptVersionId">
        /// The ID of the prompt version.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreatePromptVersionTagResponseBody> CreatePromptVersionTagAsync(
            string promptVersionId,

            global::Phoenix.PromptVersionTagData request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add tag to prompt version<br/>
        /// Point a tag at a prompt version. Tag names are unique within a prompt: if the version's prompt already has a tag of this name, it moves to this version. Returns 201 with the tag when it was created, or 200 when an existing tag moved.
        /// </summary>
        /// <param name="promptVersionId">
        /// The ID of the prompt version.
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.CreatePromptVersionTagResponseBody>> CreatePromptVersionTagAsResponseAsync(
            string promptVersionId,

            global::Phoenix.PromptVersionTagData request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Add tag to prompt version<br/>
        /// Point a tag at a prompt version. Tag names are unique within a prompt: if the version's prompt already has a tag of this name, it moves to this version. Returns 201 with the tag when it was created, or 200 when an existing tag moved.
        /// </summary>
        /// <param name="promptVersionId">
        /// The ID of the prompt version.
        /// </param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreatePromptVersionTagResponseBody> CreatePromptVersionTagAsync(
            string promptVersionId,
            string name,
            string? description = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}