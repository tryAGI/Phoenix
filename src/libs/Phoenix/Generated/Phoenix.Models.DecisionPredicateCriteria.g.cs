
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// What counts as true and as false; either may be omitted.
    /// </summary>
    public sealed partial class DecisionPredicateCriteria
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("true")]
        public string? True { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("false")]
        public string? False { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionPredicateCriteria" /> class.
        /// </summary>
        /// <param name="true"></param>
        /// <param name="false"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionPredicateCriteria(
            string? @true,
            string? @false)
        {
            this.True = @true;
            this.False = @false;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionPredicateCriteria" /> class.
        /// </summary>
        public DecisionPredicateCriteria()
        {
        }

    }
}