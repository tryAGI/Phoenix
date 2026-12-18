
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProjectEvaluatorEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_evaluator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.ProjectEvaluator ProjectEvaluator { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("project")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Project { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Evaluator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectEvaluatorEventData" /> class.
        /// </summary>
        /// <param name="projectEvaluator"></param>
        /// <param name="project">
        /// A resource the object belongs to, by ID and name.
        /// </param>
        /// <param name="evaluator">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectEvaluatorEventData(
            global::Phoenix.ProjectEvaluator projectEvaluator,
            global::Phoenix.NamedParentReference project,
            global::Phoenix.NamedParentReference evaluator)
        {
            this.ProjectEvaluator = projectEvaluator ?? throw new global::System.ArgumentNullException(nameof(projectEvaluator));
            this.Project = project ?? throw new global::System.ArgumentNullException(nameof(project));
            this.Evaluator = evaluator ?? throw new global::System.ArgumentNullException(nameof(evaluator));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectEvaluatorEventData" /> class.
        /// </summary>
        public ProjectEvaluatorEventData()
        {
        }

    }
}