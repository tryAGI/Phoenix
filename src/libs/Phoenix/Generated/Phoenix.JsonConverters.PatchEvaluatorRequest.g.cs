#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class PatchEvaluatorRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.PatchEvaluatorRequest>
    {
        /// <inheritdoc />
        public override global::Phoenix.PatchEvaluatorRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchEvaluatorRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchEvaluatorRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PatchEvaluatorRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.PatchLLMEvaluatorRequest? llm = default;
            if (discriminator?.Type == global::Phoenix.PatchEvaluatorRequestDiscriminatorType.Llm)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchLLMEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchLLMEvaluatorRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PatchLLMEvaluatorRequest)}");
                llm = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.PatchCodeEvaluatorRequest? code = default;
            if (discriminator?.Type == global::Phoenix.PatchEvaluatorRequestDiscriminatorType.Code)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchCodeEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchCodeEvaluatorRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PatchCodeEvaluatorRequest)}");
                code = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.PatchDecisionEvaluatorRequest? decision = default;
            if (discriminator?.Type == global::Phoenix.PatchEvaluatorRequestDiscriminatorType.Decision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchDecisionEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchDecisionEvaluatorRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PatchDecisionEvaluatorRequest)}");
                decision = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.PatchEvaluatorRequest(
                discriminator?.Type,
                llm,

                code,

                decision
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.PatchEvaluatorRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsLlm)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchLLMEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchLLMEvaluatorRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PatchLLMEvaluatorRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLlm(), typeInfo);
            }
            else if (value.IsCode)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchCodeEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchCodeEvaluatorRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PatchCodeEvaluatorRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCode(), typeInfo);
            }
            else if (value.IsDecision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PatchDecisionEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PatchDecisionEvaluatorRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PatchDecisionEvaluatorRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDecision(), typeInfo);
            }
        }
    }
}