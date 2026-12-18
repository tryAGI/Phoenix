
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PromptVersionTagEventData
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_version_tag")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.PromptVersionTag PromptVersionTag { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID. Used for versions, which have no name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.ParentReference PromptVersion { get; set; }

        /// <summary>
        /// A resource the object belongs to, by ID and name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Phoenix.NamedParentReference Prompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptVersionTagEventData" /> class.
        /// </summary>
        /// <param name="promptVersionTag"></param>
        /// <param name="promptVersion">
        /// A resource the object belongs to, by ID. Used for versions, which have no name.
        /// </param>
        /// <param name="prompt">
        /// A resource the object belongs to, by ID and name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PromptVersionTagEventData(
            global::Phoenix.PromptVersionTag promptVersionTag,
            global::Phoenix.ParentReference promptVersion,
            global::Phoenix.NamedParentReference prompt)
        {
            this.PromptVersionTag = promptVersionTag ?? throw new global::System.ArgumentNullException(nameof(promptVersionTag));
            this.PromptVersion = promptVersion ?? throw new global::System.ArgumentNullException(nameof(promptVersion));
            this.Prompt = prompt ?? throw new global::System.ArgumentNullException(nameof(prompt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PromptVersionTagEventData" /> class.
        /// </summary>
        public PromptVersionTagEventData()
        {
        }

    }
}