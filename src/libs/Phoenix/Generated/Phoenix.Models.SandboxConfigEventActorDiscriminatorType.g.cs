
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public enum SandboxConfigEventActorDiscriminatorType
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
    public static class SandboxConfigEventActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SandboxConfigEventActorDiscriminatorType value)
        {
            return value switch
            {
                SandboxConfigEventActorDiscriminatorType.System => "system",
                SandboxConfigEventActorDiscriminatorType.SystemApiKey => "system_api_key",
                SandboxConfigEventActorDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SandboxConfigEventActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "system" => SandboxConfigEventActorDiscriminatorType.System,
                "system_api_key" => SandboxConfigEventActorDiscriminatorType.SystemApiKey,
                "user" => SandboxConfigEventActorDiscriminatorType.User,
                _ => null,
            };
        }
    }
}