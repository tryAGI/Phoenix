
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ExperimentDeletedRequest2
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"experiment.deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "experiment.deleted";

        /// <summary>
        ///
        /// </summary>
        /// <default>"experiment"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "experiment";

        /// <summary>
        ///
        /// </summary>
        /// <default>"deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "deleted";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExperimentDeletedRequest2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExperimentDeletedRequest2(
            string type = "experiment.deleted",
            string resourceType = "experiment",
            string action = "deleted")
        {
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExperimentDeletedRequest2" /> class.
        /// </summary>
        public ExperimentDeletedRequest2()
        {
        }

    }
}