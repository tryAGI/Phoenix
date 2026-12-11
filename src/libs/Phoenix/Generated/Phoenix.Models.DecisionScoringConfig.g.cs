
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// Question thresholds, choice scores, scale labels, and comparison direction.
    /// </summary>
    public sealed partial class DecisionScoringConfig
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        public object? Questions { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScoringConfig" /> class.
        /// </summary>
        /// <param name="questions"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionScoringConfig(
            object? questions)
        {
            this.Questions = questions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScoringConfig" /> class.
        /// </summary>
        public DecisionScoringConfig()
        {
        }

    }
}