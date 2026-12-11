
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateDecisionVersionTagResponseBody
    {
        /// <summary>
        /// A movable name for one of a decision's versions, such as ``production``.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DecisionVersionTag Data { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionVersionTagResponseBody" /> class.
        /// </summary>
        /// <param name="data">
        /// A movable name for one of a decision's versions, such as ``production``.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateDecisionVersionTagResponseBody(
            global::Phoenix.DecisionVersionTag data)
        {
            this.Data = data ?? throw new global::System.ArgumentNullException(nameof(data));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateDecisionVersionTagResponseBody" /> class.
        /// </summary>
        public CreateDecisionVersionTagResponseBody()
        {
        }

    }
}