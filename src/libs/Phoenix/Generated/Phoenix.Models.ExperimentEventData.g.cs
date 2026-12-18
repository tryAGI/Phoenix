
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ExperimentEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("experiment")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.Experiment Experiment { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Dataset { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExperimentEventData" /> class.
        /// </summary>
        /// <param name="experiment"></param>
        /// <param name="dataset">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExperimentEventData(
            global::Phoenix.Experiment experiment,
            global::Phoenix.NamedParentReference dataset)
        {
            this.Experiment = experiment ?? throw new global::System.ArgumentNullException(nameof(experiment));
            this.Dataset = dataset ?? throw new global::System.ArgumentNullException(nameof(dataset));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExperimentEventData" /> class.
        /// </summary>
        public ExperimentEventData()
        {
        }

    }
}