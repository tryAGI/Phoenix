
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// An evaluator draft judged over the dataset; its judge prompt is the instance's prompt.
    /// </summary>
    public sealed partial class PlaygroundEvaluatorTaskUIContext
    {
        /// <summary>
        /// Default Value: evaluator
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        public string? Kind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluatorKind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.PlaygroundEvaluatorTaskUIContextEvaluatorKindJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind EvaluatorKind { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("isDirty")]
        public bool? IsDirty { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaygroundEvaluatorTaskUIContext" /> class.
        /// </summary>
        /// <param name="evaluatorKind"></param>
        /// <param name="name"></param>
        /// <param name="kind">
        /// Default Value: evaluator
        /// </param>
        /// <param name="isDirty">
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlaygroundEvaluatorTaskUIContext(
            global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind evaluatorKind,
            string name,
            string? kind,
            bool? isDirty)
        {
            this.Kind = kind;
            this.EvaluatorKind = evaluatorKind;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.IsDirty = isDirty;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaygroundEvaluatorTaskUIContext" /> class.
        /// </summary>
        public PlaygroundEvaluatorTaskUIContext()
        {
        }

    }
}