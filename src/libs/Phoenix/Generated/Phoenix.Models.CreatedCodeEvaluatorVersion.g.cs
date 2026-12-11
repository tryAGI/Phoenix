
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreatedCodeEvaluatorVersion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string EvaluatorId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SourceCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// False when the source matched the current version, which is returned instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("was_created")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool WasCreated { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatedCodeEvaluatorVersion" /> class.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="evaluatorId"></param>
        /// <param name="sourceCode"></param>
        /// <param name="createdAt"></param>
        /// <param name="wasCreated">
        /// False when the source matched the current version, which is returned instead.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreatedCodeEvaluatorVersion(
            string id,
            string evaluatorId,
            string sourceCode,
            global::System.DateTime createdAt,
            bool wasCreated)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.EvaluatorId = evaluatorId ?? throw new global::System.ArgumentNullException(nameof(evaluatorId));
            this.SourceCode = sourceCode ?? throw new global::System.ArgumentNullException(nameof(sourceCode));
            this.CreatedAt = createdAt;
            this.WasCreated = wasCreated;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreatedCodeEvaluatorVersion" /> class.
        /// </summary>
        public CreatedCodeEvaluatorVersion()
        {
        }

    }
}