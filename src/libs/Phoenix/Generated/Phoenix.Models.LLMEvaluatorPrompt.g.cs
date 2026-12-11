
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LLMEvaluatorPrompt
    {
        /// <summary>
        /// GlobalID of the prompt whose version the evaluator runs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PromptId { get; set; }

        /// <summary>
        /// How the version is chosen. version: pinned to one version. latest: the prompt's newest version, for evaluators whose pin was removed; writes accept version only. Treat an unrecognized type as not pinned.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("selector")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.SelectorJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.Selector Selector { get; set; }

        /// <summary>
        /// GlobalID of the version the evaluator runs now; null if the prompt has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_prompt_version_id")]
        public string? ResolvedPromptVersionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LLMEvaluatorPrompt" /> class.
        /// </summary>
        /// <param name="promptId">
        /// GlobalID of the prompt whose version the evaluator runs.
        /// </param>
        /// <param name="selector">
        /// How the version is chosen. version: pinned to one version. latest: the prompt's newest version, for evaluators whose pin was removed; writes accept version only. Treat an unrecognized type as not pinned.
        /// </param>
        /// <param name="resolvedPromptVersionId">
        /// GlobalID of the version the evaluator runs now; null if the prompt has none.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LLMEvaluatorPrompt(
            string promptId,
            global::Phoenix.Selector selector,
            string? resolvedPromptVersionId)
        {
            this.PromptId = promptId ?? throw new global::System.ArgumentNullException(nameof(promptId));
            this.Selector = selector;
            this.ResolvedPromptVersionId = resolvedPromptVersionId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LLMEvaluatorPrompt" /> class.
        /// </summary>
        public LLMEvaluatorPrompt()
        {
        }

    }
}