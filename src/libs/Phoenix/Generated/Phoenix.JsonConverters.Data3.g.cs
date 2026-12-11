#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class Data3JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.Data3>
    {
        /// <inheritdoc />
        public override global::Phoenix.Data3 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.CodeEvaluatorDefinition? code = default;
            if (discriminator?.Type == global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType.Code)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CodeEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CodeEvaluatorDefinition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.CodeEvaluatorDefinition)}");
                code = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.LLMEvaluatorDefinition? llm = default;
            if (discriminator?.Type == global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType.Llm)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LLMEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LLMEvaluatorDefinition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.LLMEvaluatorDefinition)}");
                llm = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.BuiltInEvaluatorDefinition? builtin = default;
            if (discriminator?.Type == global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType.Builtin)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.BuiltInEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.BuiltInEvaluatorDefinition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.BuiltInEvaluatorDefinition)}");
                builtin = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.DecisionEvaluatorDefinition? decision = default;
            if (discriminator?.Type == global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType.Decision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionEvaluatorDefinition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionEvaluatorDefinition)}");
                decision = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.Data3(
                discriminator?.Type,
                code,

                llm,

                builtin,

                decision
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.Data3 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsCode)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.CodeEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.CodeEvaluatorDefinition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.CodeEvaluatorDefinition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCode(), typeInfo);
            }
            else if (value.IsLlm)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.LLMEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.LLMEvaluatorDefinition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.LLMEvaluatorDefinition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickLlm(), typeInfo);
            }
            else if (value.IsBuiltin)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.BuiltInEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.BuiltInEvaluatorDefinition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.BuiltInEvaluatorDefinition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBuiltin(), typeInfo);
            }
            else if (value.IsDecision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionEvaluatorDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionEvaluatorDefinition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.DecisionEvaluatorDefinition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDecision(), typeInfo);
            }
        }
    }
}