
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A dataset evaluator was created, updated, or deleted.
    /// </summary>
    public sealed partial class DatasetEvaluatorEvent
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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.DatasetEvaluatorEventTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DatasetEvaluatorEventType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"dataset_evaluator"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "dataset_evaluator";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.DatasetEvaluatorEventActionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DatasetEvaluatorEventAction Action { get; set; }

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.Actor15JsonConverter))]
        public global::Phoenix.Actor15? Actor { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DatasetEvaluatorEventData Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluatorEvent" /> class.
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
        public DatasetEvaluatorEvent(
            string id,
            global::Phoenix.DatasetEvaluatorEventType type,
            global::Phoenix.DatasetEvaluatorEventAction action,
            global::System.DateTime timestamp,
            global::Phoenix.DatasetEvaluatorEventData data,
            global::Phoenix.Actor15? actor,
            string resourceType = "dataset_evaluator")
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
        /// Initializes a new instance of the <see cref="DatasetEvaluatorEvent" /> class.
        /// </summary>
        public DatasetEvaluatorEvent()
        {
        }

    }
}