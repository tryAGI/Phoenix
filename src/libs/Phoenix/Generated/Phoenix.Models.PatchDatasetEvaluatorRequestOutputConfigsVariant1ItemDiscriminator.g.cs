
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorTypeJsonConverter))]
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator(
            global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator" /> class.
        /// </summary>
        public PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator()
        {
        }

    }
}