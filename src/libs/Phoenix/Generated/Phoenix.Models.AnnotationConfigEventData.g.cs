
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnnotationConfigEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("annotation_config")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.AnnotationConfigJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.AnnotationConfig AnnotationConfig { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationConfigEventData" /> class.
        /// </summary>
        /// <param name="annotationConfig"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnnotationConfigEventData(
            global::Phoenix.AnnotationConfig annotationConfig)
        {
            this.AnnotationConfig = annotationConfig;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationConfigEventData" /> class.
        /// </summary>
        public AnnotationConfigEventData()
        {
        }

    }
}