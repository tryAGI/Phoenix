
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// A statement or yes/no question, answered with the probability that it is true.
    /// </summary>
    public sealed partial class DecisionPredicateQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"predicate"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "predicate";

        /// <summary>
        /// The name the answer is returned under.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::Phoenix.DecisionPredicateCriteria? Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionPredicateQuestion" /> class.
        /// </summary>
        /// <param name="name">
        /// The name the answer is returned under.
        /// </param>
        /// <param name="instructions"></param>
        /// <param name="criteria"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionPredicateQuestion(
            string name,
            string instructions,
            global::Phoenix.DecisionPredicateCriteria? criteria,
            string type = "predicate")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionPredicateQuestion" /> class.
        /// </summary>
        public DecisionPredicateQuestion()
        {
        }

    }
}