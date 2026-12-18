
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum DatasetEventActorDiscriminatorType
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
    public static class DatasetEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DatasetEventActorDiscriminatorType value)
        {
            return value switch
            {
                DatasetEventActorDiscriminatorType.System => "system",
                DatasetEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                DatasetEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DatasetEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => DatasetEventActorDiscriminatorType.System,
                "system_api_key" => DatasetEventActorDiscriminatorType.SystemApiKey,
                "user" => DatasetEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}