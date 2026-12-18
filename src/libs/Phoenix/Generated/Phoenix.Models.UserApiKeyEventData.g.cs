
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UserApiKeyEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_api_key")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.UserApiKey UserApiKey { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserApiKeyEventData" /> class.
        /// </summary>
        /// <param name="userApiKey"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UserApiKeyEventData(
            global::Phoenix.UserApiKey userApiKey)
        {
            this.UserApiKey = userApiKey ?? throw new global::System.ArgumentNullException(nameof(userApiKey));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserApiKeyEventData" /> class.
        /// </summary>
        public UserApiKeyEventData()
        {
        }

    }
}