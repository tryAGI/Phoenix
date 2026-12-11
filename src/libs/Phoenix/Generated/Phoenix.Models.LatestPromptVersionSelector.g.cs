
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LatestPromptVersionSelector
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"latest"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "latest";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LatestPromptVersionSelector" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LatestPromptVersionSelector(
            string type = "latest")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LatestPromptVersionSelector" /> class.
        /// </summary>
        public LatestPromptVersionSelector()
        {
        }

    }
}