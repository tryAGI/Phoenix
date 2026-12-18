
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CustomModelProviderEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_model_provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.CustomModelProvider CustomModelProvider { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelProviderEventData" /> class.
        /// </summary>
        /// <param name="customModelProvider"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelProviderEventData(
            global::Phoenix.CustomModelProvider customModelProvider)
        {
            this.CustomModelProvider = customModelProvider ?? throw new global::System.ArgumentNullException(nameof(customModelProvider));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelProviderEventData" /> class.
        /// </summary>
        public CustomModelProviderEventData()
        {
        }

    }
}