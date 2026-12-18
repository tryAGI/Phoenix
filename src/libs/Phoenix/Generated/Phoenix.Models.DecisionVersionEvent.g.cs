
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A decision version was created.
    /// </summary>
    public sealed partial class DecisionVersionEvent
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
        /// <default>"decision_version.created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "decision_version.created";

        /// <summary>
        ///
        /// </summary>
        /// <default>"decision_version"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "decision_version";

        /// <summary>
        ///
        /// </summary>
        /// <default>"created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "created";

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.Actor13JsonConverter))]
        public global::Phoenix.Actor13? Actor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionVersionEventData Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique ID of the event. Every delivery of the same event has the same ID, so receivers can discard duplicates.
        /// </param>
        /// <param name="timestamp">
        /// The time the change occurred.
        /// </param>
        /// <param name="data"></param>
        /// <param name="actor">
        /// Who made the change. Omitted when authentication is disabled.
        /// </param>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionEvent(
            string id,
            global::System.DateTime timestamp,
            global::Phoenix.DecisionVersionEventData data,
            global::Phoenix.Actor13? actor,
            string type = "decision_version.created",
            string resourceType = "decision_version",
            string action = "created")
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
        /// Initializes a new instance of the <see cref="DecisionVersionEvent" /> class.
        /// </summary>
        public DecisionVersionEvent()
        {
        }

    }
}