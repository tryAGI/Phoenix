
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionVersionTagCreatedRequest2
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"decision_version_tag.created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "decision_version_tag.created";

        /// <summary>
        ///
        /// </summary>
        /// <default>"decision_version_tag"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "decision_version_tag";

        /// <summary>
        ///
        /// </summary>
        /// <default>"created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "created";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionTagCreatedRequest2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionVersionTagCreatedRequest2(
            string type = "decision_version_tag.created",
            string resourceType = "decision_version_tag",
            string action = "created")
        {
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionVersionTagCreatedRequest2" /> class.
        /// </summary>
        public DecisionVersionTagCreatedRequest2()
        {
        }

    }
}