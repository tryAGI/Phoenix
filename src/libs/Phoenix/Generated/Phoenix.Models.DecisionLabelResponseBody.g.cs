
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionLabelResponseBody
    {
        /// <summary>
        /// A label for organizing decisions, such as ``support`` or ``billing``.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionLabel Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionLabelResponseBody" /> class.
        /// </summary>
        /// <param name="data">
        /// A label for organizing decisions, such as ``support`` or ``billing``.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionLabelResponseBody(
            global::Phoenix.DecisionLabel data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionLabelResponseBody" /> class.
        /// </summary>
        public DecisionLabelResponseBody()
        {
        }

    }
}