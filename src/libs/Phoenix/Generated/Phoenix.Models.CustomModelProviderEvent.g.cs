
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A custom model provider was created, updated, or deleted.<br/>
    /// The payload never contains the provider's credentials.
    /// </summary>
    public sealed partial class CustomModelProviderEvent
    {
        /// <summary>
        /// The unique ID of the event. Every delivery of the same event has the same ID, so receivers can discard duplicates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.CustomModelProviderEventTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.CustomModelProviderEventType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"custom_model_provider"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "custom_model_provider";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.CustomModelProviderEventActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.CustomModelProviderEventAction Action { get; set; }

        /// <summary>
        /// The time the change occurred.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime Timestamp { get; set; }

        /// <summary>
        /// Who made the change. Omitted when authentication is disabled.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.Actor19JsonConverter))]
        public global::Phoenix.Actor19? Actor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.CustomModelProviderEventData Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelProviderEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique ID of the event. Every delivery of the same event has the same ID, so receivers can discard duplicates.
        /// </param>
        /// <param name="type"></param>
        /// <param name="action"></param>
        /// <param name="timestamp">
        /// The time the change occurred.
        /// </param>
        /// <param name="data"></param>
        /// <param name="actor">
        /// Who made the change. Omitted when authentication is disabled.
        /// </param>
        /// <param name="resourceType"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CustomModelProviderEvent(
            string id,
            global::Phoenix.CustomModelProviderEventType type,
            global::Phoenix.CustomModelProviderEventAction action,
            global::System.DateTime timestamp,
            global::Phoenix.CustomModelProviderEventData data,
            global::Phoenix.Actor19? actor,
            string resourceType = "custom_model_provider")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
            this.Timestamp = timestamp;
            this.Actor = actor;
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomModelProviderEvent" /> class.
        /// </summary>
        public CustomModelProviderEvent()
        {
        }

    }
}