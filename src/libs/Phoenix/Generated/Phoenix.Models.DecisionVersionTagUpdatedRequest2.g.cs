
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionVersionTagUpdatedRequest2
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"decision_version_tag.updated"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "decision_version_tag.updated";

        /// <summary>
        ///
        /// </summary>
        /// <default>"decision_version_tag"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "decision_version_tag";

        /// <summary>
        ///
        /// </summary>
        /// <default>"updated"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "updated";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionTagUpdatedRequest2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionTagUpdatedRequest2(
            string type = "decision_version_tag.updated",
            string resourceType = "decision_version_tag",
            string action = "updated")
        {
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionTagUpdatedRequest2" /> class.
        /// </summary>
        public DecisionVersionTagUpdatedRequest2()
        {
        }

    }
}