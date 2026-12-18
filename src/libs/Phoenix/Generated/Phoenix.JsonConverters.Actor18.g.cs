#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public class Actor18JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.Actor18>
    {
        /// <inheritdoc />
        public override global::Phoenix.Actor18 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.DecisionVersionTagEventActorDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.DecisionVersionTagEventActorDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.DecisionVersionTagEventActorDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Phoenix.UserActor? user = default;
            if (discriminator?.Type == global::Phoenix.DecisionVersionTagEventActorDiscriminatorType.User)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.UserActor), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.UserActor> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.UserActor)}");
                user = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.SystemApiKeyActor? systemApiKey = default;
            if (discriminator?.Type == global::Phoenix.DecisionVersionTagEventActorDiscriminatorType.SystemApiKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.SystemApiKeyActor), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.SystemApiKeyActor> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.SystemApiKeyActor)}");
                systemApiKey = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Phoenix.SystemActor? system = default;
            if (discriminator?.Type == global::Phoenix.DecisionVersionTagEventActorDiscriminatorType.System)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.SystemActor), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.SystemActor> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Phoenix.SystemActor)}");
                system = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Phoenix.Actor18(
                discriminator?.Type,
                user,

                systemApiKey,

                system
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.Actor18 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsUser)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.UserActor), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.UserActor?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.UserActor).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUser(), typeInfo);
            }
            else if (value.IsSystemApiKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.SystemApiKeyActor), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.SystemApiKeyActor?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.SystemApiKeyActor).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSystemApiKey(), typeInfo);
            }
            else if (value.IsSystem)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Phoenix.SystemActor), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Phoenix.SystemActor?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Phoenix.SystemActor).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSystem(), typeInfo);
            }
        }
    }
}