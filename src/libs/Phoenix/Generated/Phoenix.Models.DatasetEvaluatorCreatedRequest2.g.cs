
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DatasetEvaluatorCreatedRequest2
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"dataset_evaluator.created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "dataset_evaluator.created";

        /// <summary>
        ///
        /// </summary>
        /// <default>"dataset_evaluator"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_type")]
        public string ResourceType { get; set; } = "dataset_evaluator";

        /// <summary>
        ///
        /// </summary>
        /// <default>"created"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("action")]
        public string Action { get; set; } = "created";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluatorCreatedRequest2" /> class.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="resourceType"></param>
        /// <param name="action"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DatasetEvaluatorCreatedRequest2(
            string type = "dataset_evaluator.created",
            string resourceType = "dataset_evaluator",
            string action = "created")
        {
            this.Type = type;
            this.ResourceType = resourceType;
            this.Action = action;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DatasetEvaluatorCreatedRequest2" /> class.
        /// </summary>
        public DatasetEvaluatorCreatedRequest2()
        {
        }

    }
}