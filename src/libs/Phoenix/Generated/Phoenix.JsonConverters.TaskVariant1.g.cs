#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class TaskVariant1JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.TaskVariant1>
    {
        /// <inheritdoc />
        public override global::Phoenix.TaskVariant1 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PlaygroundInstanceUIContextTaskVariant1Discriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PlaygroundInstanceUIContextTaskVariant1Discriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PlaygroundInstanceUIContextTaskVariant1Discriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.PlaygroundPromptTaskUIContext? prompt = default;
            if (discriminator?.Kind == global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind.Prompt)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PlaygroundPromptTaskUIContext), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PlaygroundPromptTaskUIContext> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PlaygroundPromptTaskUIContext)}");
                prompt = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.PlaygroundEvaluatorTaskUIContext? evaluator = default;
            if (discriminator?.Kind == global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind.Evaluator)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PlaygroundEvaluatorTaskUIContext), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PlaygroundEvaluatorTaskUIContext> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PlaygroundEvaluatorTaskUIContext)}");
                evaluator = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.TaskVariant1(
                discriminator?.Kind,
                prompt,

                evaluator
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.TaskVariant1 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsPrompt)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PlaygroundPromptTaskUIContext), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PlaygroundPromptTaskUIContext?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PlaygroundPromptTaskUIContext).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPrompt(), typeInfo);
            }
            else if (value.IsEvaluator)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PlaygroundEvaluatorTaskUIContext), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PlaygroundEvaluatorTaskUIContext?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PlaygroundEvaluatorTaskUIContext).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEvaluator(), typeInfo);
            }
        }
    }
}