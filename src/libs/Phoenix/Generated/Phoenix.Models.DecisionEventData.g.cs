
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionEventData
    {
        /// <summary>
        /// A saved decision: a named, versioned typed function that apps fetch by tag.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("decision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.Decision Decision { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEventData" /> class.
        /// </summary>
        /// <param name="decision">
        /// A saved decision: a named, versioned typed function that apps fetch by tag.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionEventData(
            global::Phoenix.Decision decision)
        {
            this.Decision = decision ?? throw new global::System.ArgumentNullException(nameof(decision));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionEventData" /> class.
        /// </summary>
        public DecisionEventData()
        {
        }

    }
}