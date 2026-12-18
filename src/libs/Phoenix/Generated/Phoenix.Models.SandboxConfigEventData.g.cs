
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SandboxConfigEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sandbox_config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.SandboxConfig SandboxConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxConfigEventData" /> class.
        /// </summary>
        /// <param name="sandboxConfig"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SandboxConfigEventData(
            global::Phoenix.SandboxConfig sandboxConfig)
        {
            this.SandboxConfig = sandboxConfig ?? throw new global::System.ArgumentNullException(nameof(sandboxConfig));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SandboxConfigEventData" /> class.
        /// </summary>
        public SandboxConfigEventData()
        {
        }

    }
}