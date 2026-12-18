
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxConfigDeletedRequest2
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"sandbox_config.deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "sandbox_config.deleted";

        /// <summary>
        ///
        /// </summary>
        /// <default>"sandbox_config"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "sandbox_config";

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
        /// Initializes a new instance of the <see cref="SandboxConfigDeletedRequest2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxConfigDeletedRequest2(
            string type = "sandbox_config.deleted",
            string resourceType = "sandbox_config",
            string action = "deleted")
        {
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxConfigDeletedRequest2" /> class.
        /// </summary>
        public SandboxConfigDeletedRequest2()
        {
        }

    }
}