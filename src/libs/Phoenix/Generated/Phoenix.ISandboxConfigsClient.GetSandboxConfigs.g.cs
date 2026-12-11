#nullable enable

namespace Phoenix
{
    public partial interface ISandboxConfigsClient
    {
        /// <summary>
        /// Get Sandbox Configs<br/>
        /// List sandbox configurations, newest first. Provider credentials are not returned.
        /// </summary>
        /// <param name="language">
        /// Return configurations for this language only.
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.SandboxConfigsResponseBody> GetSandboxConfigsAsync(
            global::Phoenix.LanguageName? language = default,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Sandbox Configs<br/>
        /// List sandbox configurations, newest first. Provider credentials are not returned.
        /// </summary>
        /// <param name="language">
        /// Return configurations for this language only.
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 100
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.SandboxConfigsResponseBody>> GetSandboxConfigsAsResponseAsync(
            global::Phoenix.LanguageName? language = default,
            string? cursor = default,
            int? limit = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}