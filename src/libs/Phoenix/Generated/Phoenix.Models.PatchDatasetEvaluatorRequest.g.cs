
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PatchDatasetEvaluatorRequest
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input_mapping")]
        public global::Phoenix.InputMapping? InputMapping { get; set; }

        /// <summary>
        /// Omit to preserve; null restores inheritance.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Omit to keep the current setting. Null restores inheritance. An override needs at least one config with a unique name for each output. LLM bindings accept only categorical configs. Decision bindings always inherit their configs and reject non-null overrides.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_configs")]
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>? OutputConfigs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDatasetEvaluatorRequest" /> class.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="inputMapping"></param>
        /// <param name="description">
        /// Omit to preserve; null restores inheritance.
        /// </param>
        /// <param name="outputConfigs">
        /// Omit to keep the current setting. Null restores inheritance. An override needs at least one config with a unique name for each output. LLM bindings accept only categorical configs. Decision bindings always inherit their configs and reject non-null overrides.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PatchDatasetEvaluatorRequest(
            string? name,
            global::Phoenix.InputMapping? inputMapping,
            string? description,
            global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>? outputConfigs)
        {
            this.Name = name;
            this.InputMapping = inputMapping;
            this.Description = description;
            this.OutputConfigs = outputConfigs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PatchDatasetEvaluatorRequest" /> class.
        /// </summary>
        public PatchDatasetEvaluatorRequest()
        {
        }

    }
}