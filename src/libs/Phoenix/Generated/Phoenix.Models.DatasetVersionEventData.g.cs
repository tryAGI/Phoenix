
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetVersionEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dataset_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.DatasetVersion DatasetVersion { get; set; }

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
        /// Initializes a new instance of the <see cref="DatasetVersionEventData" /> class.
        /// </summary>
        /// <param name="datasetVersion"></param>
        /// <param name="dataset">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetVersionEventData(
            global::Phoenix.DatasetVersion datasetVersion,
            global::Phoenix.NamedParentReference dataset)
        {
            this.DatasetVersion = datasetVersion ?? throw new global::System.ArgumentNullException(nameof(datasetVersion));
            this.Dataset = dataset ?? throw new global::System.ArgumentNullException(nameof(dataset));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetVersionEventData" /> class.
        /// </summary>
        public DatasetVersionEventData()
        {
        }

    }
}