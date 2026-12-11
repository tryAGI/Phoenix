#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class SelectorJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.Selector>
    {
        /// <inheritdoc />
        public override global::Phoenix.Selector Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.PromptVersionSelector? version = default;
            if (discriminator?.Type == global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType.Version)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PromptVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PromptVersionSelector> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PromptVersionSelector)}");
                version = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.LatestPromptVersionSelector? latest = default;
            if (discriminator?.Type == global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType.Latest)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LatestPromptVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LatestPromptVersionSelector> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.LatestPromptVersionSelector)}");
                latest = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.Selector(
                discriminator?.Type,
                version,

                latest
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.Selector value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsVersion)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PromptVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PromptVersionSelector?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PromptVersionSelector).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVersion(), typeInfo);
            }
            else if (value.IsLatest)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LatestPromptVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LatestPromptVersionSelector?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.LatestPromptVersionSelector).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLatest(), typeInfo);
            }
        }
    }
}