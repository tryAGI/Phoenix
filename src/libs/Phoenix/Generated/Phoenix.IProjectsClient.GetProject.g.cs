#nullable enable

namespace Phoenix
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Get project by ID or name<br/>
        /// Retrieve a specific project using its unique identifier: either project ID or project name. Note: When using a project name as the identifier, it cannot contain slash (/), question mark (?), or pound sign (#) characters.
        /// </summary>
        /// <param name="projectIdentifier">
        /// The project identifier: either project ID or project name. If using a project name, it cannot contain slash (/), question mark (?), or pound sign (#) characters.
        /// </param>
        /// <param name="includeCost">
        /// Include prompt, completion, and total costs (USD) and token counts.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeCostDetails">
        /// Include the cost summary and details by token type and prompt or completion.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.GetProjectResponseBody> GetProjectAsync(
            string projectIdentifier,
            bool? includeCost = default,
            bool? includeCostDetails = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get project by ID or name<br/>
        /// Retrieve a specific project using its unique identifier: either project ID or project name. Note: When using a project name as the identifier, it cannot contain slash (/), question mark (?), or pound sign (#) characters.
        /// </summary>
        /// <param name="projectIdentifier">
        /// The project identifier: either project ID or project name. If using a project name, it cannot contain slash (/), question mark (?), or pound sign (#) characters.
        /// </param>
        /// <param name="includeCost">
        /// Include prompt, completion, and total costs (USD) and token counts.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="includeCostDetails">
        /// Include the cost summary and details by token type and prompt or completion.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.GetProjectResponseBody>> GetProjectAsResponseAsync(
            string projectIdentifier,
            bool? includeCost = default,
            bool? includeCostDetails = default,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}