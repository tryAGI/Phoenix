
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum CustomModelProviderEventActorDiscriminatorType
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
    public static class CustomModelProviderEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CustomModelProviderEventActorDiscriminatorType value)
        {
            return value switch
            {
                CustomModelProviderEventActorDiscriminatorType.System => "system",
                CustomModelProviderEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                CustomModelProviderEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CustomModelProviderEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => CustomModelProviderEventActorDiscriminatorType.System,
                "system_api_key" => CustomModelProviderEventActorDiscriminatorType.SystemApiKey,
                "user" => CustomModelProviderEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}