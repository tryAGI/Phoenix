
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Fields to update on a decision label. Omit a field to leave it unchanged.
    /// </summary>
    public sealed partial class PatchDecisionLabelRequestBody
    {
        /// <summary>
        /// The label's new name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The label's new color.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("color")]
        public string? Color { get; set; }

        /// <summary>
        /// The label's new description (null clears it).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDecisionLabelRequestBody" /> class.
        /// </summary>
        /// <param name="name">
        /// The label's new name.
        /// </param>
        /// <param name="color">
        /// The label's new color.
        /// </param>
        /// <param name="description">
        /// The label's new description (null clears it).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchDecisionLabelRequestBody(
            string? name,
            string? color,
            string? description)
        {
            this.Name = name;
            this.Color = color;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDecisionLabelRequestBody" /> class.
        /// </summary>
        public PatchDecisionLabelRequestBody()
        {
        }

    }
}