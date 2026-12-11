
#nullable enable

namespace Phoenix
{
    /// <summary>
    /// The decision's metadata object. Omit to keep an existing decision's.
    /// </summary>
    public sealed partial class DecisionDataMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}