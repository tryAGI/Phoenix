
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserCreatedRequest2
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"user.created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user.created";

        /// <summary>
        ///
        /// </summary>
        /// <default>"user"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "user";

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
        /// Initializes a new instance of the <see cref="UserCreatedRequest2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserCreatedRequest2(
            string type = "user.created",
            string resourceType = "user",
            string action = "created")
        {
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserCreatedRequest2" /> class.
        /// </summary>
        public UserCreatedRequest2()
        {
        }

    }
}