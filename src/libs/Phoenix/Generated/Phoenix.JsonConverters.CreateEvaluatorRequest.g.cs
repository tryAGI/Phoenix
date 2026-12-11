#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class CreateEvaluatorRequestJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.CreateEvaluatorRequest>
    {
        /// <inheritdoc />
        public override global::Phoenix.CreateEvaluatorRequest Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateEvaluatorRequestDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateEvaluatorRequestDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.CreateEvaluatorRequestDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.CreateLLMEvaluatorRequest? llm = default;
            if (discriminator?.Type == global::Phoenix.CreateEvaluatorRequestDiscriminatorType.Llm)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateLLMEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateLLMEvaluatorRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.CreateLLMEvaluatorRequest)}");
                llm = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.CreateCodeEvaluatorRequest? code = default;
            if (discriminator?.Type == global::Phoenix.CreateEvaluatorRequestDiscriminatorType.Code)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateCodeEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateCodeEvaluatorRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.CreateCodeEvaluatorRequest)}");
                code = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.CreateDecisionEvaluatorRequest? decision = default;
            if (discriminator?.Type == global::Phoenix.CreateEvaluatorRequestDiscriminatorType.Decision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateDecisionEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateDecisionEvaluatorRequest> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.CreateDecisionEvaluatorRequest)}");
                decision = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.CreateEvaluatorRequest(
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
            global::Phoenix.CreateEvaluatorRequest value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsLlm)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateLLMEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateLLMEvaluatorRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.CreateLLMEvaluatorRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLlm(), typeInfo);
            }
            else if (value.IsCode)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateCodeEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateCodeEvaluatorRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.CreateCodeEvaluatorRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCode(), typeInfo);
            }
            else if (value.IsDecision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CreateDecisionEvaluatorRequest), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CreateDecisionEvaluatorRequest?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.CreateDecisionEvaluatorRequest).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDecision(), typeInfo);
            }
        }
    }
}