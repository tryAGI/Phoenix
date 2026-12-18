
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ExperimentEventActorDiscriminatorType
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
    public static class ExperimentEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ExperimentEventActorDiscriminatorType value)
        {
            return value switch
            {
                ExperimentEventActorDiscriminatorType.System => "system",
                ExperimentEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                ExperimentEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ExperimentEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => ExperimentEventActorDiscriminatorType.System,
                "system_api_key" => ExperimentEventActorDiscriminatorType.SystemApiKey,
                "user" => ExperimentEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}