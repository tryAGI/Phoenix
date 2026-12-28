#nullable enable

namespace Phoenix
{
    public partial interface IEvaluatorsClient
    {
        /// <summary>
        /// Create Evaluator<br/>
        /// Create an evaluator definition that nothing binds yet.<br/>
        /// An LLM evaluator runs an existing prompt version; a code evaluator is created with its<br/>
        /// first version. The name must be unique among evaluators: a clash is refused with 409<br/>
        /// `already_exists`, whose `existing_id` names the evaluator holding it.<br/>
        /// An LLM evaluator's prompt version must define a function tool named after each output<br/>
        /// config and let the model call them all. A prompt that breaks this would fail every run,<br/>
        /// so it is refused with 422 `invalid_argument`, whose `detail` says which rule the prompt<br/>
        /// breaks and how to fix it.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.EvaluatorDefinitionResponseBody> CreateEvaluatorAsync(

            global::Phoenix.CreateEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Evaluator<br/>
        /// Create an evaluator definition that nothing binds yet.<br/>
        /// An LLM evaluator runs an existing prompt version; a code evaluator is created with its<br/>
        /// first version. The name must be unique among evaluators: a clash is refused with 409<br/>
        /// `already_exists`, whose `existing_id` names the evaluator holding it.<br/>
        /// An LLM evaluator's prompt version must define a function tool named after each output<br/>
        /// config and let the model call them all. A prompt that breaks this would fail every run,<br/>
        /// so it is refused with 422 `invalid_argument`, whose `detail` says which rule the prompt<br/>
        /// breaks and how to fix it.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Phoenix.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.AutoSDKHttpResponse<global::Phoenix.EvaluatorDefinitionResponseBody>> CreateEvaluatorAsResponseAsync(

            global::Phoenix.CreateEvaluatorRequest request,
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Evaluator<br/>
        /// Create an evaluator definition that nothing binds yet.<br/>
        /// An LLM evaluator runs an existing prompt version; a code evaluator is created with its<br/>
        /// first version. The name must be unique among evaluators: a clash is refused with 409<br/>
        /// `already_exists`, whose `existing_id` names the evaluator holding it.<br/>
        /// An LLM evaluator's prompt version must define a function tool named after each output<br/>
        /// config and let the model call them all. A prompt that breaks this would fail every run,<br/>
        /// so it is refused with 422 `invalid_argument`, whose `detail` says which rule the prompt<br/>
        /// breaks and how to fix it.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Phoenix.EvaluatorDefinitionResponseBody> CreateEvaluatorAsync(
            global::Phoenix.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}