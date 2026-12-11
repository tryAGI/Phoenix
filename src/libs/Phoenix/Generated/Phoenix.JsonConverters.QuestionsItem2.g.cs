#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class QuestionsItem2JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.QuestionsItem2>
    {
        /// <inheritdoc />
        public override global::Phoenix.QuestionsItem2 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionVersionDataQuestionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionVersionDataQuestionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.DecisionPredicateQuestion? predicate = default;
            if (discriminator?.Type == global::Phoenix.DecisionVersionDataQuestionDiscriminatorType.Predicate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionPredicateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionPredicateQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionPredicateQuestion)}");
                predicate = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.DecisionChoiceQuestion? choice = default;
            if (discriminator?.Type == global::Phoenix.DecisionVersionDataQuestionDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionChoiceQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionChoiceQuestion)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.DecisionScaleQuestion? scale = default;
            if (discriminator?.Type == global::Phoenix.DecisionVersionDataQuestionDiscriminatorType.Scale)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionScaleQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionScaleQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionScaleQuestion)}");
                scale = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.QuestionsItem2(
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
            global::Phoenix.QuestionsItem2 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsPredicate)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionPredicateQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionPredicateQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.DecisionPredicateQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPredicate(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionChoiceQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.DecisionChoiceQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScale)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionScaleQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionScaleQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.DecisionScaleQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScale(), typeInfo);
            }
        }
    }
}