
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class InputMapping
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("literal_mapping")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object LiteralMapping { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path_mapping")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> PathMapping { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="InputMapping" /> class.
        /// </summary>
        /// <param name="literalMapping"></param>
        /// <param name="pathMapping"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public InputMapping(
            object literalMapping,
            global::System.Collections.Generic.Dictionary<string, string> pathMapping)
        {
            this.LiteralMapping = literalMapping ?? throw new global::System.ArgumentNullException(nameof(literalMapping));
            this.PathMapping = pathMapping ?? throw new global::System.ArgumentNullException(nameof(pathMapping));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="InputMapping" /> class.
        /// </summary>
        public InputMapping()
        {
        }

    }
}