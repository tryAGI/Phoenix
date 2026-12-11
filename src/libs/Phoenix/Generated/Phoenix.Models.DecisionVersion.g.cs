
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// An immutable version of a decision.
    /// </summary>
    public sealed partial class DecisionVersion
    {
        /// <summary>
        /// The GlobalID of the decision version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The GlobalID of the decision this version belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DecisionId { get; set; }

        /// <summary>
        /// The name of the decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DecisionName { get; set; }

        /// <summary>
        /// The version's position in its decision's history, from 1. A version numbered 1 is the decision's first, so a create-or-append that returns 1 created the decision.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_number")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int VersionNumber { get; set; }

        /// <summary>
        /// The names of the tags pointing at this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_names")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> TagNames { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.PromptTemplateFormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.PromptTemplateFormat TemplateFormat { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.StateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.State State { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem> Questions { get; set; }

        /// <summary>
        /// The variables the state and questions use, by root name, in first-appearance order. A call must supply each of them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("variables")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Variables { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_provider")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.ModelProviderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.ModelProvider ModelProvider { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_provider_id")]
        public string? CustomProviderId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersion" /> class.
        /// </summary>
        /// <param name="id">
        /// The GlobalID of the decision version.
        /// </param>
        /// <param name="decisionId">
        /// The GlobalID of the decision this version belongs to.
        /// </param>
        /// <param name="decisionName">
        /// The name of the decision.
        /// </param>
        /// <param name="versionNumber">
        /// The version's position in its decision's history, from 1. A version numbered 1 is the decision's first, so a create-or-append that returns 1 created the decision.
        /// </param>
        /// <param name="tagNames">
        /// The names of the tags pointing at this version.
        /// </param>
        /// <param name="templateFormat"></param>
        /// <param name="state"></param>
        /// <param name="questions"></param>
        /// <param name="variables">
        /// The variables the state and questions use, by root name, in first-appearance order. A call must supply each of them.
        /// </param>
        /// <param name="modelProvider"></param>
        /// <param name="modelName"></param>
        /// <param name="createdAt"></param>
        /// <param name="description"></param>
        /// <param name="metadata"></param>
        /// <param name="customProviderId"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersion(
            string id,
            string decisionId,
            string decisionName,
            int versionNumber,
            global::System.Collections.Generic.IList<string> tagNames,
            global::Phoenix.PromptTemplateFormat templateFormat,
            global::Phoenix.State state,
            global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem> questions,
            global::System.Collections.Generic.IList<string> variables,
            global::Phoenix.ModelProvider modelProvider,
            string modelName,
            global::System.DateTime createdAt,
            string? description,
            object? metadata,
            string? customProviderId)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.DecisionId = decisionId ?? throw new global::System.ArgumentNullException(nameof(decisionId));
            this.DecisionName = decisionName ?? throw new global::System.ArgumentNullException(nameof(decisionName));
            this.VersionNumber = versionNumber;
            this.TagNames = tagNames ?? throw new global::System.ArgumentNullException(nameof(tagNames));
            this.Description = description;
            this.Metadata = metadata;
            this.TemplateFormat = templateFormat;
            this.State = state;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
            this.Variables = variables ?? throw new global::System.ArgumentNullException(nameof(variables));
            this.ModelProvider = modelProvider;
            this.ModelName = modelName ?? throw new global::System.ArgumentNullException(nameof(modelName));
            this.CustomProviderId = customProviderId;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersion" /> class.
        /// </summary>
        public DecisionVersion()
        {
        }

    }
}