
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetEvaluatorEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_evaluator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DatasetEvaluator DatasetEvaluator { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Dataset { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("evaluator")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Evaluator { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluatorEventData" /> class.
        /// </summary>
        /// <param name="datasetEvaluator"></param>
        /// <param name="dataset">
        /// A resource the object belongs to, by ID and name.
        /// </param>
        /// <param name="evaluator">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetEvaluatorEventData(
            global::Phoenix.DatasetEvaluator datasetEvaluator,
            global::Phoenix.NamedParentReference dataset,
            global::Phoenix.NamedParentReference evaluator)
        {
            this.DatasetEvaluator = datasetEvaluator ?? throw new global::System.ArgumentNullException(nameof(datasetEvaluator));
            this.Dataset = dataset ?? throw new global::System.ArgumentNullException(nameof(dataset));
            this.Evaluator = evaluator ?? throw new global::System.ArgumentNullException(nameof(evaluator));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluatorEventData" /> class.
        /// </summary>
        public DatasetEvaluatorEventData()
        {
        }

    }
}