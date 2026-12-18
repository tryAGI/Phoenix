
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SystemApiKeyEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("system_api_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.ApiKey SystemApiKey { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemApiKeyEventData" /> class.
        /// </summary>
        /// <param name="systemApiKey"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SystemApiKeyEventData(
            global::Phoenix.ApiKey systemApiKey)
        {
            this.SystemApiKey = systemApiKey ?? throw new global::System.ArgumentNullException(nameof(systemApiKey));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SystemApiKeyEventData" /> class.
        /// </summary>
        public SystemApiKeyEventData()
        {
        }

    }
}