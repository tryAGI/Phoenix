
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// 2–10 ordered levels; a level's position, from zero, is its value.
    /// </summary>
    public sealed partial class DecisionScaleQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"scale"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "scale";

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
        [global::System.Text.Json.Serialization.JsonPropertyName("levels")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Phoenix.DecisionScaleLevel> Levels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScaleQuestion" /> class.
        /// </summary>
        /// <param name="name">
        /// The name the answer is returned under.
        /// </param>
        /// <param name="instructions"></param>
        /// <param name="levels"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionScaleQuestion(
            string name,
            string instructions,
            global::System.Collections.Generic.IList<global::Phoenix.DecisionScaleLevel> levels,
            string type = "scale")
        {
            this.Type = type;
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Levels = levels ?? throw new global::System.ArgumentNullException(nameof(levels));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScaleQuestion" /> class.
        /// </summary>
        public DecisionScaleQuestion()
        {
        }

    }
}