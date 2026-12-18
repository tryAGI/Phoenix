
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AnnotationConfigEventDataAnnotationConfigDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.AnnotationConfigEventDataAnnotationConfigDiscriminatorTypeJsonConverter))]
        public global::Phoenix.AnnotationConfigEventDataAnnotationConfigDiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationConfigEventDataAnnotationConfigDiscriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AnnotationConfigEventDataAnnotationConfigDiscriminator(
            global::Phoenix.AnnotationConfigEventDataAnnotationConfigDiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AnnotationConfigEventDataAnnotationConfigDiscriminator" /> class.
        /// </summary>
        public AnnotationConfigEventDataAnnotationConfigDiscriminator()
        {
        }

    }
}