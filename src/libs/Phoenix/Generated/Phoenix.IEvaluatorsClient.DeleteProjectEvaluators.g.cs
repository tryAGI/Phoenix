#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Delete Project Evaluators<br/>
        /// Delete up to 1000 of a project's bindings in one transaction.<br/>
        /// Missing bindings are ignored; a binding of another project is refused with 422 before<br/>
        /// any change. Each deleted binding's trace project and recorded traces are removed; evaluator<br/>
        /// definitions and prompts are kept.
        /// </summary>
        /// <param name="projectIdentifier"></param>
        /// <param name="projectEvaluatorId">
        /// GlobalIDs of this project's bindings to delete; repeat for each.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteProjectEvaluatorsAsync(
            string projectIdentifier,
            global::System.Collections.Generic.IList<string> projectEvaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Project Evaluators<br/>
        /// Delete up to 1000 of a project's bindings in one transaction.<br/>
        /// Missing bindings are ignored; a binding of another project is refused with 422 before<br/>
        /// any change. Each deleted binding's trace project and recorded traces are removed; evaluator<br/>
        /// definitions and prompts are kept.
        /// </summary>
        /// <param name="projectIdentifier"></param>
        /// <param name="projectEvaluatorId">
        /// GlobalIDs of this project's bindings to delete; repeat for each.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse> DeleteProjectEvaluatorsAsResponseAsync(
            string projectIdentifier,
            global::System.Collections.Generic.IList<string> projectEvaluatorId,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}