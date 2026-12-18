
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum ProjectEventActorDiscriminatorType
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
    public static class ProjectEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectEventActorDiscriminatorType value)
        {
            return value switch
            {
                ProjectEventActorDiscriminatorType.System => "system",
                ProjectEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                ProjectEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => ProjectEventActorDiscriminatorType.System,
                "system_api_key" => ProjectEventActorDiscriminatorType.SystemApiKey,
                "user" => ProjectEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}