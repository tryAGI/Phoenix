
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PromptVersion
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Arbitrary JSON metadata for the prompt version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.TemplateJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.Template Template { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.PromptTemplateTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.PromptTemplateType TemplateType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("invocation_parameters")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.InvocationParametersJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.InvocationParameters InvocationParameters { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::Phoenix.PromptTools? Tools { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("response_format")]
        public global::Phoenix.ResponseFormatVariant1? ResponseFormat { get; set; }

        /// <summary>
        /// GlobalID of a custom model provider for this version, or null for the built-in provider. The provider's SDK must be compatible with model_provider.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_provider_id")]
        public string? CustomProviderId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The GlobalID of the prompt this version belongs to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_id")]
        public string? PromptId { get; set; }

        /// <summary>
        /// The name of the prompt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_name")]
        public string? PromptName { get; set; }

        /// <summary>
        /// The version's position in its prompt's history, from 1. A version numbered 1 is the prompt's first, so a create-or-append that returns 1 created the prompt.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version_number")]
        public int? VersionNumber { get; set; }

        /// <summary>
        /// The names of the tags pointing at this version.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tag_names")]
        public global::System.Collections.Generic.IList<string>? TagNames { get; set; }

        /// <summary>
        /// The creation timestamp of the prompt version.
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
        /// Initializes a new instance of the <see cref="PromptVersion" /> class.
        /// </summary>
        /// <param name="modelProvider"></param>
        /// <param name="modelName"></param>
        /// <param name="template"></param>
        /// <param name="templateType"></param>
        /// <param name="templateFormat"></param>
        /// <param name="invocationParameters"></param>
        /// <param name="id"></param>
        /// <param name="createdAt">
        /// The creation timestamp of the prompt version.
        /// </param>
        /// <param name="description"></param>
        /// <param name="metadata">
        /// Arbitrary JSON metadata for the prompt version.
        /// </param>
        /// <param name="tools"></param>
        /// <param name="responseFormat"></param>
        /// <param name="customProviderId">
        /// GlobalID of a custom model provider for this version, or null for the built-in provider. The provider's SDK must be compatible with model_provider.
        /// </param>
        /// <param name="promptId">
        /// The GlobalID of the prompt this version belongs to.
        /// </param>
        /// <param name="promptName">
        /// The name of the prompt.
        /// </param>
        /// <param name="versionNumber">
        /// The version's position in its prompt's history, from 1. A version numbered 1 is the prompt's first, so a create-or-append that returns 1 created the prompt.
        /// </param>
        /// <param name="tagNames">
        /// The names of the tags pointing at this version.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptVersion(
            global::Phoenix.ModelProvider modelProvider,
            string modelName,
            global::Phoenix.Template template,
            global::Phoenix.PromptTemplateType templateType,
            global::Phoenix.PromptTemplateFormat templateFormat,
            global::Phoenix.InvocationParameters invocationParameters,
            string id,
            global::System.DateTime createdAt,
            string? description,
            object? metadata,
            global::Phoenix.PromptTools? tools,
            global::Phoenix.ResponseFormatVariant1? responseFormat,
            string? customProviderId,
            string? promptId,
            string? promptName,
            int? versionNumber,
            global::System.Collections.Generic.IList<string>? tagNames)
        {
            this.Description = description;
            this.Metadata = metadata;
            this.ModelProvider = modelProvider;
            this.ModelName = modelName ?? throw new global::System.ArgumentNullException(nameof(modelName));
            this.Template = template;
            this.TemplateType = templateType;
            this.TemplateFormat = templateFormat;
            this.InvocationParameters = invocationParameters;
            this.Tools = tools;
            this.ResponseFormat = responseFormat;
            this.CustomProviderId = customProviderId;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.PromptId = promptId;
            this.PromptName = promptName;
            this.VersionNumber = versionNumber;
            this.TagNames = tagNames;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptVersion" /> class.
        /// </summary>
        public PromptVersion()
        {
        }

    }
}