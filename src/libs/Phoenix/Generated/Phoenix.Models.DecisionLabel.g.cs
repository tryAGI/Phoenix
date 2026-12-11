
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A label for organizing decisions, such as ``support`` or ``billing``.
    /// </summary>
    public sealed partial class DecisionLabel
    {
        /// <summary>
        /// The GlobalID of the decision label.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// A lowercase hex color code used to display the label.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("color")]
        public string? Color { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionLabel" /> class.
        /// </summary>
        /// <param name="id">
        /// The GlobalID of the decision label.
        /// </param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <param name="color">
        /// A lowercase hex color code used to display the label.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionLabel(
            string id,
            string name,
            string? description,
            string? color)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Color = color;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionLabel" /> class.
        /// </summary>
        public DecisionLabel()
        {
        }

    }
}