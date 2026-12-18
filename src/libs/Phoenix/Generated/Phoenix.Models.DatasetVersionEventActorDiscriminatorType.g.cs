
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetVersionEventActorDiscriminatorType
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
    public static class DatasetVersionEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetVersionEventActorDiscriminatorType value)
        {
            return value switch
            {
                DatasetVersionEventActorDiscriminatorType.System => "system",
                DatasetVersionEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                DatasetVersionEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetVersionEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => DatasetVersionEventActorDiscriminatorType.System,
                "system_api_key" => DatasetVersionEventActorDiscriminatorType.SystemApiKey,
                "user" => DatasetVersionEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}