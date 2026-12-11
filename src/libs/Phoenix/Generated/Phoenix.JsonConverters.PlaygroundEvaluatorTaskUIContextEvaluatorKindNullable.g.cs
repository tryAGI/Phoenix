#nullable enable

namespace Phoenix.JsonConverters
{
    /// <inheritdoc />
    public sealed class PlaygroundEvaluatorTaskUIContextEvaluatorKindNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind?>
    {
        /// <inheritdoc />
        public override global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKindExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKindExtensions.ToValueString(value.Value));
            }
        }
    }
}
