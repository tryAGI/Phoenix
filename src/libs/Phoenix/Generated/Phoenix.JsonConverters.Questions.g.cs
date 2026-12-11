#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class QuestionsJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.Questions>
    {
        /// <inheritdoc />
        public override global::Phoenix.Questions Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionScoringConfigQuestionsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionScoringConfigQuestionsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.PredicateScoring? predicate = default;
            if (discriminator?.Type == global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType.Predicate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PredicateScoring), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PredicateScoring> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.PredicateScoring)}");
                predicate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.ChoiceScoring? choice = default;
            if (discriminator?.Type == global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.ChoiceScoring), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.ChoiceScoring> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.ChoiceScoring)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.ScaleScoring? scale = default;
            if (discriminator?.Type == global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType.Scale)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.ScaleScoring), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.ScaleScoring> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.ScaleScoring)}");
                scale = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.Questions(
                discriminator?.Type,
                predicate,

                choice,

                scale
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.Questions value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsPredicate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.PredicateScoring), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.PredicateScoring?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.PredicateScoring).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPredicate(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.ChoiceScoring), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.ChoiceScoring?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.ChoiceScoring).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScale)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.ScaleScoring), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.ScaleScoring?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.ScaleScoring).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScale(), typeInfo);
            }
        }
    }
}