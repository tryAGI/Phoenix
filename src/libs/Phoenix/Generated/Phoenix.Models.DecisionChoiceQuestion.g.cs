
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// One option from a fixed set of 2–255.
    /// </summary>
    public sealed partial class DecisionChoiceQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"choice"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "choice";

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
        [global::System.Text.Json.Serialization.JsonPropertyName("choices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.DecisionChoiceOption> Choices { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionChoiceQuestion" /> class.
        /// </summary>
        /// <param name="name">
        /// The name the answer is returned under.
        /// </param>
        /// <param name="instructions"></param>
        /// <param name="choices"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionChoiceQuestion(
            string name,
            string instructions,
            global::System.Collections.Generic.IList<global::Phoenix.DecisionChoiceOption> choices,
            string type = "choice")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Choices = choices ?? throw new global::System.ArgumentNullException(nameof(choices));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionChoiceQuestion" /> class.
        /// </summary>
        public DecisionChoiceQuestion()
        {
        }

    }
}