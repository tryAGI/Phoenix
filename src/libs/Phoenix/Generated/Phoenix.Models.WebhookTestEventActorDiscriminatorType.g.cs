
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum WebhookTestEventActorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        System,
        /// <summary>
        ///
        /// </summary>
        SystemApiKey,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WebhookTestEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WebhookTestEventActorDiscriminatorType value)
        {
            return value switch
            {
                WebhookTestEventActorDiscriminatorType.System => "system",
                WebhookTestEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                WebhookTestEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WebhookTestEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => WebhookTestEventActorDiscriminatorType.System,
                "system_api_key" => WebhookTestEventActorDiscriminatorType.SystemApiKey,
                "user" => WebhookTestEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}