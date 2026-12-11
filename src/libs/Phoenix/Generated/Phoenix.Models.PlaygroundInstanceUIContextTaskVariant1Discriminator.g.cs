
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PlaygroundInstanceUIContextTaskVariant1Discriminator
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Phoenix.JsonConverters.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKindJsonConverter))]
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? Kind { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaygroundInstanceUIContextTaskVariant1Discriminator" /> class.
        /// </summary>
        /// <param name="kind"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlaygroundInstanceUIContextTaskVariant1Discriminator(
            global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? kind)
        {
            this.Kind = kind;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaygroundInstanceUIContextTaskVariant1Discriminator" /> class.
        /// </summary>
        public PlaygroundInstanceUIContextTaskVariant1Discriminator()
        {
        }

    }
}