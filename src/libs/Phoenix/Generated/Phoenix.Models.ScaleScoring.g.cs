
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ScaleScoring
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"scale"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "scale";

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include_label")]
        public bool? IncludeLabel { get; set; }

        /// <summary>
        /// Default Value: NONE
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("optimization_direction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.OptimizationDirectionJsonConverter))]
        public global::Phoenix.OptimizationDirection? OptimizationDirection { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScaleScoring" /> class.
        /// </summary>
        /// <param name="includeLabel">
        /// Default Value: false
        /// </param>
        /// <param name="optimizationDirection">
        /// Default Value: NONE
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScaleScoring(
            bool? includeLabel,
            global::Phoenix.OptimizationDirection? optimizationDirection,
            string type = "scale")
        {
            this.Type = type;
            this.IncludeLabel = includeLabel;
            this.OptimizationDirection = optimizationDirection;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScaleScoring" /> class.
        /// </summary>
        public ScaleScoring()
        {
        }

    }
}