
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PlaygroundInstanceUIContext
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instanceId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int InstanceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        public global::Phoenix.ModelVariant1? Model { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experimentId")]
        public string? ExperimentId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("task")]
        public global::Phoenix.TaskVariant1? Task { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaygroundInstanceUIContext" /> class.
        /// </summary>
        /// <param name="instanceId"></param>
        /// <param name="model"></param>
        /// <param name="experimentId"></param>
        /// <param name="task"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlaygroundInstanceUIContext(
            int instanceId,
            global::Phoenix.ModelVariant1? model,
            string? experimentId,
            global::Phoenix.TaskVariant1? task)
        {
            this.InstanceId = instanceId;
            this.Model = model;
            this.ExperimentId = experimentId;
            this.Task = task;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaygroundInstanceUIContext" /> class.
        /// </summary>
        public PlaygroundInstanceUIContext()
        {
        }

    }
}