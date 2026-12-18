
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A user API key was created or deleted. The payload never contains the key itself.
    /// </summary>
    public sealed partial class UserApiKeyEvent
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.UserApiKeyEventTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.UserApiKeyEventType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"user_api_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "user_api_key";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.UserApiKeyEventActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.UserApiKeyEventAction Action { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.Actor7JsonConverter))]
        public global::Phoenix.Actor7? Actor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.UserApiKeyEventData Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserApiKeyEvent" /> class.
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
        public UserApiKeyEvent(
            string id,
            global::Phoenix.UserApiKeyEventType type,
            global::Phoenix.UserApiKeyEventAction action,
            global::System.DateTime timestamp,
            global::Phoenix.UserApiKeyEventData data,
            global::Phoenix.Actor7? actor,
            string resourceType = "user_api_key")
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
        /// Initializes a new instance of the <see cref="UserApiKeyEvent" /> class.
        /// </summary>
        public UserApiKeyEvent()
        {
        }

    }
}