
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A decision version to save: its template format, state template, questions, and the<br/>
    /// model that answers. Saved versions are immutable; saving again adds a version.
    /// </summary>
    public sealed partial class DecisionVersionData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Arbitrary JSON metadata for the decision version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// How variable tags are read in the state and the question fields.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.PromptTemplateFormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.PromptTemplateFormat TemplateFormat { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.State2JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.State2 State { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem2> Questions { get; set; }

        /// <summary>
        /// The provider whose decision API answers; it must offer decision models. For a custom provider, the API its SDK speaks (e.g. OPENAI or TYPESAFE).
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
        /// GlobalID of a custom model provider for this version, or null for the built-in provider. The provider must serve decision models and speak model_provider's API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_provider_id")]
        public string? CustomProviderId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionData" /> class.
        /// </summary>
        /// <param name="templateFormat">
        /// How variable tags are read in the state and the question fields.
        /// </param>
        /// <param name="state"></param>
        /// <param name="questions"></param>
        /// <param name="modelProvider">
        /// The provider whose decision API answers; it must offer decision models. For a custom provider, the API its SDK speaks (e.g. OPENAI or TYPESAFE).
        /// </param>
        /// <param name="modelName"></param>
        /// <param name="description"></param>
        /// <param name="metadata">
        /// Arbitrary JSON metadata for the decision version.
        /// </param>
        /// <param name="customProviderId">
        /// GlobalID of a custom model provider for this version, or null for the built-in provider. The provider must serve decision models and speak model_provider's API.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionData(
            global::Phoenix.PromptTemplateFormat templateFormat,
            global::Phoenix.State2 state,
            global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem2> questions,
            global::Phoenix.ModelProvider modelProvider,
            string modelName,
            string? description,
            object? metadata,
            string? customProviderId)
        {
            this.Description = description;
            this.Metadata = metadata;
            this.TemplateFormat = templateFormat;
            this.State = state;
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
            this.ModelProvider = modelProvider;
            this.ModelName = modelName ?? throw new global::System.ArgumentNullException(nameof(modelName));
            this.CustomProviderId = customProviderId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionData" /> class.
        /// </summary>
        public DecisionVersionData()
        {
        }

    }
}