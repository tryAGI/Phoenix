
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ModelProvider), TypeInfoPropertyName = "ModelProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CloneDecisionRequestBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CloneDecisionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.Decision))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDecisionRequestBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionTagData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDecisionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDecisionVersionRequestBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDecisionVersionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.CreateDecisionVersionTagResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionTag))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionChoiceOption))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionChoiceQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DecisionChoiceOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionJsonState))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionLabel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionLabelData))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionLabelResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionLabelsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DecisionLabel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionPredicateCriteria))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionPredicateQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionScaleLevel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionScaleQuestion))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DecisionScaleLevel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionTextState))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PromptTemplateFormat), TypeInfoPropertyName = "PromptTemplateFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.State), TypeInfoPropertyName = "State2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionStateDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionStateDiscriminatorType), TypeInfoPropertyName = "DecisionVersionStateDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.QuestionsItem), TypeInfoPropertyName = "QuestionsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionQuestionDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionQuestionDiscriminatorType), TypeInfoPropertyName = "DecisionVersionQuestionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.State2), TypeInfoPropertyName = "State22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionDataStateDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionDataStateDiscriminatorType), TypeInfoPropertyName = "DecisionVersionDataStateDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.QuestionsItem2), TypeInfoPropertyName = "QuestionsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminatorType), TypeInfoPropertyName = "DecisionVersionDataQuestionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetDecisionLabelsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetDecisionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetDecisionVersionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetDecisionVersionTagsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTag>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetDecisionVersionsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.DecisionVersion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.GetDecisionsResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.Decision>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDecisionLabelRequestBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDecisionRequestBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PatchDecisionResponseBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.SetDecisionLabelsRequestBody))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.BindingCounts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProblemDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ProblemFieldError))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.ModelProvider?), TypeInfoPropertyName = "NullableModelProvider2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.PromptTemplateFormat?), TypeInfoPropertyName = "NullablePromptTemplateFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.State?), TypeInfoPropertyName = "NullableState2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionStateDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionVersionStateDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.QuestionsItem?), TypeInfoPropertyName = "NullableQuestionsItem2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionQuestionDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionVersionQuestionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.State2?), TypeInfoPropertyName = "NullableState22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionDataStateDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionVersionDataStateDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.QuestionsItem2?), TypeInfoPropertyName = "NullableQuestionsItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminatorType?), TypeInfoPropertyName = "NullableDecisionVersionDataQuestionDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DecisionVersionTagData>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DecisionChoiceOption>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DecisionLabel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DecisionScaleLevel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.QuestionsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.QuestionsItem2>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DecisionVersionTag>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.DecisionVersion>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.Decision>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Phoenix.ProblemFieldError>))]
    internal sealed partial class DecisionsSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionsSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static DecisionsSourceGenerationContext Default { get; } = new(DefaultOptions);

        private DecisionsSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Phoenix.JsonConverters.StateJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.QuestionsItemJsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.State2JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.QuestionsItem2JsonConverter());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<int?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<long?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<long?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<long?, string>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<bool?, int?, double?, string, object, global::System.Collections.Generic.IList<object>>());
            options.Converters.Add(new global::Phoenix.JsonConverters.AnyOfJsonConverter<string, int?>());
            options.Converters.Add(new global::Phoenix.JsonConverters.OneOfJsonConverter<string, global::System.Collections.Generic.IList<string>>());
            options.Converters.Add(new global::Phoenix.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Phoenix.DecisionVersionStateDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionStateDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionQuestionDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionQuestionDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionDataStateDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionDataStateDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminatorType)

                    || typeToConvert == typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminatorType?)

                    || typeToConvert == typeof(global::Phoenix.ModelProvider)

                    || typeToConvert == typeof(global::Phoenix.ModelProvider?)

                    || typeToConvert == typeof(global::Phoenix.PromptTemplateFormat)

                    || typeToConvert == typeof(global::Phoenix.PromptTemplateFormat?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Phoenix.DecisionVersionStateDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionStateDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionStateDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionStateDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionQuestionDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionQuestionDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionQuestionDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionQuestionDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionDataStateDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionDataStateDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionDataStateDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionDataStateDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminatorType))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionDataQuestionDiscriminatorTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.DecisionVersionDataQuestionDiscriminatorType?))
                {
                    return new global::Phoenix.JsonConverters.DecisionVersionDataQuestionDiscriminatorTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.ModelProvider))
                {
                    return new global::Phoenix.JsonConverters.ModelProviderJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.ModelProvider?))
                {
                    return new global::Phoenix.JsonConverters.ModelProviderNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PromptTemplateFormat))
                {
                    return new global::Phoenix.JsonConverters.PromptTemplateFormatJsonConverter();
                }

                if (typeToConvert == typeof(global::Phoenix.PromptTemplateFormat?))
                {
                    return new global::Phoenix.JsonConverters.PromptTemplateFormatNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new DecisionsSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}