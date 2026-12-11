
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// The state is JSON: any JSON value whose string leaves are templates.<br/>
    /// A string leaf that is exactly one variable tag is replaced by the variable's value with its<br/>
    /// JSON type kept; any other string leaf renders as text. Object keys are literal.
    /// </summary>
    public sealed partial class DecisionJsonState
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"json"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "json";

        /// <summary>
        /// An object, a list, or a string whose string leaves are templates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("template")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Template { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionJsonState" /> class.
        /// </summary>
        /// <param name="template">
        /// An object, a list, or a string whose string leaves are templates.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionJsonState(
            object template,
            string type = "json")
        {
            this.Type = type;
            this.Template = template ?? throw new global::System.ArgumentNullException(nameof(template));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionJsonState" /> class.
        /// </summary>
        public DecisionJsonState()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DecisionJsonState"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DecisionJsonState FromTemplate(object template)
        {
            return new DecisionJsonState
            {
                Template = template,
            };
        }

    }
}