#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class Selector2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.Selector2>
    {
        /// <inheritdoc />
        public override global::Phoenix.Selector2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.DecisionVersionSelector? version = default;
            if (discriminator?.Type == global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType.Version)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionVersionSelector> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionVersionSelector)}");
                version = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.LatestDecisionVersionSelector? latest = default;
            if (discriminator?.Type == global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType.Latest)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LatestDecisionVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LatestDecisionVersionSelector> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.LatestDecisionVersionSelector)}");
                latest = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.Selector2(
                discriminator?.Type,
                version,

                latest
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.Selector2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsVersion)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionVersionSelector?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.DecisionVersionSelector).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickVersion(), typeInfo);
            }
            else if (value.IsLatest)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LatestDecisionVersionSelector), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LatestDecisionVersionSelector?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.LatestDecisionVersionSelector).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLatest(), typeInfo);
            }
        }
    }
}