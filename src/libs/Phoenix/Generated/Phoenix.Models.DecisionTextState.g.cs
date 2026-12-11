
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// The state is text: a template rendered with the version's template format.
    /// </summary>
    public sealed partial class DecisionTextState
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"text"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "text";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Template { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionTextState" /> class.
        /// </summary>
        /// <param name="template"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionTextState(
            string template,
            string type = "text")
        {
            this.Type = type;
            this.Template = template ?? throw new global::System.ArgumentNullException(nameof(template));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionTextState" /> class.
        /// </summary>
        public DecisionTextState()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DecisionTextState"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DecisionTextState FromTemplate(string template)
        {
            return new DecisionTextState
            {
                Template = template,
            };
        }

    }
}