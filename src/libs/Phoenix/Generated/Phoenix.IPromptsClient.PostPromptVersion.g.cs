#nullable enable

namespace Phoenix
{
    public partial interface IPromptsClient
    {
        /// <summary>
        /// Create a prompt or add a version<br/>
        /// Create a prompt with its initial version. If a prompt with `prompt.name` already exists, add the version to it instead. Either way a version is created: the response is 201 with its URL in `Location`, and a `version_number` of 1 means the prompt was created too.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreatePromptResponseBody> PostPromptVersionAsync(

            global::Phoenix.CreatePromptRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a prompt or add a version<br/>
        /// Create a prompt with its initial version. If a prompt with `prompt.name` already exists, add the version to it instead. Either way a version is created: the response is 201 with its URL in `Location`, and a `version_number` of 1 means the prompt was created too.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.CreatePromptResponseBody>> PostPromptVersionAsResponseAsync(

            global::Phoenix.CreatePromptRequestBody request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a prompt or add a version<br/>
        /// Create a prompt with its initial version. If a prompt with `prompt.name` already exists, add the version to it instead. Either way a version is created: the response is 201 with its URL in `Location`, and a `version_number` of 1 means the prompt was created too.
        /// </summary>
        /// <param name="prompt"></param>
        /// <param name="version">
        /// Prompt content shared by prompt and evaluator APIs.
        /// </param>
        /// <param name="tags"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.CreatePromptResponseBody> PostPromptVersionAsync(
            global::Phoenix.PromptData prompt,
            global::Phoenix.PromptVersionData version,
            global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTagData>? tags = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}